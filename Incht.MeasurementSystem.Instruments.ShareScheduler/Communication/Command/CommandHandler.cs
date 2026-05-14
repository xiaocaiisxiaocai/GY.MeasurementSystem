using Incht.Common.Extensions;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Message;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Server;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.SocketHandler;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Command
{

    /// <summary>
    /// 命令处理器
    /// </summary>
    public class CommandHandler
    {
        /// <summary>
        /// 消息控制器
        /// </summary>
        private readonly CommandController controller;
        /// <summary>
        /// 命令
        /// </summary>
        private readonly IDictionary<string, Func<ClientInfo, Dictionary<string, object>, CommandResult>> commands;
        /// <summary>
        /// 执行命令结果集
        /// </summary>
        private readonly IDictionary<double, IDictionary<Guid, CommandResult>> commandResults;
        /// <summary>
        /// 响应时间
        /// </summary>
        private int respondTime = 5000;
        /// <summary>
        /// 创建时间
        /// </summary>
        private readonly DateTime handlerCreateTime = DateTime.Now;

        public CommandHandler()
        {
            controller = new CommandController();
            commandResults = new ConcurrentDictionary<double, IDictionary<Guid, CommandResult>>();
            commands = new ConcurrentDictionary<string, Func<ClientInfo, Dictionary<string, object>, CommandResult>>(StringComparer.OrdinalIgnoreCase);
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

        /// <summary>
        /// 注册方法
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="methods"></param>
        private void RegisterMethods(object obj, MethodInfo[] methods)
        {
            foreach (var method in methods)
            {
                if (!method.IsPublic || method.ReturnType != typeof(CommandResult))
                    continue;

                RegisterMethod(method.IsStatic ? null : obj, method);
            }
        }

        /// <summary>
        /// 注册方法
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="method"></param>
        private void RegisterMethod(object obj, MethodInfo method)
        {
            var parameters = method.GetParameters();
            Func<ClientInfo, Dictionary<string, object>, CommandResult> callback = (client, param) =>
            {
                var paramObjs = new List<object>();
                if (parameters.Length == 2 &&
                    parameters[0].ParameterType == typeof(ClientInfo) &&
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
                        if (parameter.ParameterType == typeof(ClientInfo))
                        {
                            paramObjs.Add(client);
                            continue;
                        }
                        var paramName = parameter.Name.ToLower();
                        object paramValue;
                        if (!query.TryGetValue(paramName, out paramValue))
                        {
                            if (parameter.DefaultValue == null || parameter.DefaultValue == DBNull.Value)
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
                            Incht.Common.Log.LogHelper.WriteLog("Incht.MeasurementSystem.Instruments.ShareScheduler.CommandHandler", ex);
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
                    Incht.Common.Log.LogHelper.WriteLog("Incht.MeasurementSystem.Instruments.ShareScheduler.CommandHandler", ex);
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
        public void RegisterCommand(string command, Func<ClientInfo, Dictionary<string, object>, CommandResult> callback)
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
        /// 发送命令
        /// </summary>
        /// <param name="command"></param>
        /// <param name="param"></param>
        /// <param name="tryCount"></param>
        /// <param name="waitResult"></param>
        /// <returns></returns>
        public CommandResult QueryCommand<T>(ClientInfo client, string command, T param, int tryCount = 1, int waitResult = 0) where T : class, new()
        {
            command = new CommandData<T>()
            {
                CommandName = command,
                CommandParam = param
            }.ToJsonString();

            var msgID = Guid.NewGuid();
            //创建响应序列
            using (var respond = controller.CreateQueue(msgID, MessageType.Command))
            {
                var commandResult =
                    respond.WaitRespond(
                        tryCount,
                        () =>
                        {
                            return SendCommand(client.TcpSocketClientHandler, msgID, MessageType.Command, command);
                        },
                        respondTime,
                        waitResult);

                if (commandResult.Result != CommandResultType.Ok && commandResult.Result != CommandResultType.Failed)
                    Common.Log.LogHelper.WriteWarnLog($"{client.ClientIP}\r\n{commandResult.Result}\r\n{command}发送失败{msgID}\r\n{commandResult.Message}");
              
                return commandResult;
            }
        }

        /// <summary>
        /// 异步查询信息
        /// </summary>
        /// <param name="command"></param>
        /// <param name="param"></param>
        /// <param name="callback"></param>
        /// <param name="tryCount"></param>
        /// <param name="waitResult"></param>
        public void QueryCommand<T>(ClientInfo client, string command, T param, Action<CommandResult> callback, int tryCount, int waitResult) where T : class, new()
        {
            System.Threading.ThreadPool.QueueUserWorkItem((o) =>
            {
                var result = QueryCommand(client, command, param, tryCount, waitResult);
                callback(result);
            });
        }

        /// <summary>
        /// 执行处理命令
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="msg"></param>
        public void ProcessingCommand(ClientInfo sender, CommandMessageData msg, Action<ClientInfo, CommandData<Dictionary<string, object>>, CommandResult, bool, string> callBack)
        {
            var errorMessage = "";
            var command = default(CommandData<Dictionary<string, object>>);
            switch (msg.MessageType)
            {
                case MessageType.Status: //接收回复
                    controller.SetResponded(msg.MessageID);
                    return;
                case MessageType.Result: //反馈信息
                    controller.RefreshCommand(msg.MessageID, msg.MessageText);
                    break;
                case MessageType.Message:
                    break;
                case MessageType.Command:
                    command = CommandData<Dictionary<string, object>>.Deserialize(msg.MessageText);
                    break;
            }
            if (command == null)
                return;

            var msgID = msg.MessageID;
            var result = default(CommandResult);
            if (!CreateCommandResult(msgID, out result))
            {
                if (result != null)
                    CommandReturn(sender.TcpSocketClientHandler, msgID, result);
                return;
            }

            if (!string.IsNullOrEmpty(errorMessage))
            {
                result = new CommandResult().SetUnauthorized(errorMessage);
            }
            else
            {
                var processingCallback = default(Func<ClientInfo, Dictionary<string, object>, CommandResult>);

                if (commands.TryGetValue(command.CommandName, out processingCallback))
                {
                    result = processingCallback(sender, command.CommandParam);
                }
                if (result == null)
                {
                    result = new CommandResult() { Result = CommandResultType.NotFound, Message = "命令未定义" };
                }

                if (commands.TryGetValue("*", out processingCallback))
                {
                    processingCallback(sender, command.CommandParam);
                }
            }

            var isSend = CommandReturn(sender.TcpSocketClientHandler, msgID, result);
            if (!isSend)
                SetCommandResult(msgID, result);

            callBack?.Invoke(sender, command, result, isSend, isSend ? "回传成功" : "回传失败");
        }


        /// <summary>
        /// 获取创建时间
        /// </summary>
        /// <returns></returns>
        private double GetDateTimeTotalMinutes()
        {
            return (DateTime.Now - handlerCreateTime).TotalMinutes;
        }

        /// <summary>
        /// 创建命令
        /// </summary>
        /// <param name="msgID"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        private bool CreateCommandResult(Guid msgID, out CommandResult result)
        {
            result = null;
            var time = GetDateTimeTotalMinutes();
            if (!commandResults.ContainsKey(time))
            {
                //创建时间
                commandResults[time] = new ConcurrentDictionary<Guid, CommandResult>();
            }
            var removeKey = new List<double>();
            var time2 = time - 3D;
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
                //删除3分钟前数据
                foreach (var item in removeKey)
                {
                    commandResults.Remove(item);
                }
            }

            commandResults[time][msgID] = result;
            return true;
        }

        /// <summary>
        /// 设置指令反馈
        /// </summary>
        /// <param name="msgID"></param>
        /// <param name="result"></param>
        private void SetCommandResult(Guid msgID, CommandResult result)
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

        /// <summary>
        /// 响应反馈
        /// </summary>
        /// <param name="msgID"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        private bool CommandReturn(AbstractTcpSocketClientHandler hander, Guid msgID, CommandResult result)
        {
            var text = result.ToJsonString();
            using (var respond = controller.CreateQueue(msgID, MessageType.Result))
            {
                var command = respond.WaitRespond(1, () =>
                {
                    return SendCommand(hander, msgID, MessageType.Result, text);
                }, respondTime, 0);
                if (command.Result != CommandResultType.Ok && command.Result != CommandResultType.Failed)
                    Common.Log.LogHelper.WriteWarnLog($"CommandReturn\r\n{command.Result}\r\n{command.Message}");
                return command.Result == CommandResultType.Ok;
            }
        }

        /// <summary>
        /// 发送命令
        /// </summary>
        /// <param name="hander"></param>
        /// <param name="msgID"></param>
        /// <param name="type"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        private bool SendCommand(AbstractTcpSocketClientHandler hander, Guid msgID, MessageType type, string text)
        {
            var message = new CommandMessageData()
            {
                ClientID = hander.UUID,
                MessageID = msgID,
                MessageType = type,
                MessageText = text
            };
            var data = new CommandMessage(message);

            try
            {
                hander.SendAsync(data);
            }
            catch (Exception ex)
            {
                controller.RefreshCommand(msgID, new CommandResult().SetException(ex).ToJsonString());
                controller.SetTimeouted(msgID);

                Incht.Common.Log.LogHelper.WriteLog($"Incht.MeasurementSystem.Instruments.ShareScheduler.Communication\r\n{text}", ex);
            }

            return true;
        }
    }
}
