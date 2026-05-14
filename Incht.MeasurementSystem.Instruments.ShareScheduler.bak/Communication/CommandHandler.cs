using Incht.Common.Extensions;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication
{

    /// <summary>
    /// 命令处理器
    /// </summary>
    public class CommandHandler
    {
        private readonly IDictionary<string, Func<IMessageClient, Dictionary<string, object>, CommandResult>> commands;
        private readonly IDictionary<int, IDictionary<string, CommandResult>> commandResults;
        public CommandHandler()
        {
            commandResults = new ConcurrentDictionary<int, IDictionary<string, CommandResult>>();
            commands = new ConcurrentDictionary<string, Func<IMessageClient, Dictionary<string, object>, CommandResult>>(StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 将ICommands对象注册为命令
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        public void Register<T>(T obj) where T : ICommands
        {
            var type = typeof(T);
            var methods = type.GetMethods();
            RegisterMethods(obj, methods);
        }

        /// <summary>
        /// 将ICommands 泛型注册为命令
        /// </summary>
        /// <typeparam name="T"></typeparam>
        public void Register<T>(params object[] args) where T : ICommands
        {
            var type = typeof(T);
            var obj = Activator.CreateInstance(type, args);
            var methods = type.GetMethods();
            RegisterMethods(obj, methods);
        }

        /// <summary>
        /// 将ICommands类型注册为命令(每次调用实例化)
        /// </summary>
        /// <param name="type"></param>
        public void Register(Type type)
        {
            if (!type.IsBaseOn<ICommands>())
                return;

            var obj = Activator.CreateInstance(type);
            var methods = type.GetType().GetMethods();
            RegisterMethods(obj, methods);
        }

        private void RegisterMethods(object obj, MethodInfo[] methods)
        {
            foreach (var method in methods)
            {
                if (!method.IsPublic || method.ReturnType != typeof(CommandResult))
                    continue;

                RegisterMethod(method.IsStatic ? null : obj, method);
            }
        }

        private void RegisterMethod(object obj, MethodInfo method)
        {
            var parameters = method.GetParameters();
            Func<IMessageClient, Dictionary<string, object>, CommandResult> callback = (client, param) =>
            {
                var paramObjs = new List<object>();
                if (parameters.Length == 2 &&
                    parameters[0].ParameterType == typeof(IMessageClient) &&
                    parameters[1].ParameterType == typeof(Dictionary<string, object>))
                {
                    paramObjs.Add(client);
                    paramObjs.Add(param);
                }
                else
                {
                    var query = param == null ? new Dictionary<string, object>() : param.ToDictionary(q => q.Key.ToLower(), q => q.Value);
                    foreach (var parameter in parameters)
                    {
                        if (parameter.ParameterType == typeof(IMessageClient))
                        {
                            paramObjs.Add(client);
                            continue;
                        }
                        var paramName = parameter.Name.ToLower();
                        object paramValue;
                        if (!query.TryGetValue(paramName, out paramValue))
                        {
                            if (parameter.DefaultValue == null)
                                return new CommandResult().SetError($"{paramName}参数不存在");
                            paramValue = parameter.DefaultValue;
                        }
                        var conversionType = parameter.ParameterType;

                        object value = null;
                        try
                        {
                            if (paramValue == null)
                            {
                                value = conversionType.IsValueType ? Activator.CreateInstance(conversionType) : null;
                            }
                            else if (conversionType == paramValue.GetType())
                            {
                                value = paramValue;
                            }
                            else if (conversionType == typeof(string))
                            {
                                value = paramValue.ToString();
                            }
                            else if (conversionType.IsEnum)
                            {
                                value = Enum.Parse(conversionType, paramValue.ToString());
                            }
                            else if (conversionType == typeof(Guid))
                            {
#if NET20 || NET35
                                value = new Guid(paramValue.ToString());
#else
                                value = Guid.Parse(paramValue.ToString());
#endif
                            }
                            else if (conversionType.IsClass)
                            {
                                value = paramValue.ToJsonString().FromJsonString(conversionType);
                            }
                            else
                            {
                                value = Convert.ChangeType(paramValue, conversionType);
                            }
                        }
                        catch (Exception ex)
                        {
                            Incht.Common.Log.LogHelper.WriteLog("Incht.MeasurementSystem.Instruments.ShareScheduler.Communication", ex);
                            return new CommandResult().SetException(ex);
                        }
                        paramObjs.Add(value);
                    }
                }
                var result = default(CommandResult);
                try
                {
                    result = method.Invoke(
                           obj,
                           paramObjs.ToArray()) as CommandResult;
                }
                catch (Exception ex)
                {
                    Incht.Common.Log.LogHelper.WriteLog("Incht.MeasurementSystem.Instruments.ShareScheduler.Communication", ex);
                    return new CommandResult().SetException(ex);
                }

                return result;
            };
            RegisterCommand($"{method.ReflectedType.Name}.{method.Name}", callback);
        }

        /// <summary>
        /// 注册命令
        /// </summary>
        /// <param name="command">命令</param>
        /// <param name="callback">回调</param>
        public void RegisterCommand(string command, Func<IMessageClient, Dictionary<string, object>, CommandResult> callback)
        {
            command = command.ToLower();
            commands[command] = callback;
        }

        /// <summary>
        /// 反注册命令
        /// </summary>
        /// <param name="command">命令</param>
        public void UnRegisterCommand(string command)
        {
            command = command.ToLower();
            commands.Remove(command);
        }

        /// <summary>
        /// 执行命令
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="command"></param>
        /// <param name="param"></param>
        /// <param name="callBack"></param>
        public void ExecuteCommand(IMessageClient sender, string msgID, string command, Dictionary<string, object> param, Action<IMessageClient, string, string, string, string> callBack, string errorMessage = "")
        {
            var task = new System.Threading.Tasks.Task(() =>
            {
                var result = default(CommandResult);
                if (!CreateCommandResult(msgID, out result))
                {
                    if (result != null)
                        sender.CommandReturn(msgID, result);
                    return;
                }
                
                if (!string.IsNullOrEmpty(errorMessage))
                {
                    result = new CommandResult().SetUnauthorized(errorMessage);
                }
                else
                {
                    var callback = default(Func<IMessageClient, Dictionary<string, object>, CommandResult>);

                    if (commands.TryGetValue(command, out callback))
                    {
                        result = callback(sender, param);
                    }
                    if (result == null)
                    {
                        switch (command.ToLower())
                        {
                            case "connect":
                            case "disconnect":
                            case "isconnect?":
                                result = new CommandResult().SetSuccess("OK");
                                break;
                            default:
                                result = new CommandResult() { Result = CommandResultType.NotFound, Message = "命令未定义" };
                                break;
                        }
                    }

                    if (commands.TryGetValue("*", out callback))
                    {
                        callback(sender, param);
                    }
                }

                var isSend = sender.CommandReturn(msgID, result);
                if (!isSend)
                    SetCommandResult(msgID, result);
                
                callBack?.Invoke(sender, command, param.ToJsonString(), result.ToJsonString(), isSend ? "回传成功" : "回传失败");
            });
            task.Start();
        }

        private bool CreateCommandResult(string msgID, out CommandResult result)
        {
            result = null;
            var time = int.Parse(DateTime.Now.ToString("yyMMddHHMM"));
            if (!commandResults.ContainsKey(time))
            {
                //创建时间
                commandResults[time] = new ConcurrentDictionary<string, CommandResult>();
            }
            var removeKey = new List<int>();
            var time2 = time - 5;
            foreach (var results in commandResults)
            {
                if (results.Key <= time2)
                {
                    removeKey.Add(results.Key);
                    continue;
                }
                if (results.Value.TryGetValue(msgID, out result))
                    return false;
            }
            if (removeKey.Count > 0)
            {
                //删除5分钟前数据
                foreach (var item in removeKey)
                {
                    commandResults.Remove(item);
                }
            }

            commandResults[time][msgID] = result;
            return true;
        }

        private void SetCommandResult(string msgID, CommandResult result)
        {
            foreach (var results in commandResults.Values)
            {
                if (results.ContainsKey(msgID))
                {
                    results[msgID] = result;
                    return;
                }
            }
        }
    }
}
