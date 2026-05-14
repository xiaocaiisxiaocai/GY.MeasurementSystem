using Incht.Common.Extensions;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.NetworkTCP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler
{
    /// <summary>
    /// 消息客户端拓展
    /// </summary>
    public static class MessageClientExtensions
    {
        public static void ExecuteCommand<T>(this AppClient client, T data, Action<CommandResult> callback) where T : class, new()
        {
            var command = GetCommandName<T>();
            if (string.IsNullOrEmpty(command))
            {
                callback(new CommandResult() { Result = CommandResultType.NotFound, Message = "命令必须先设定名称", Data = null });
                return;
            }
            var json = data.ToJsonString();
            client.AsyncQueryCommand(command, data, (result) =>
            {
                callback?.Invoke(result);
            }, 1, 10000);
        }

        public static CommandResult ExecuteCommand<T>(this AppClient client, T data) where T : class, new()
        {
            var command = GetCommandName<T>();
            if (string.IsNullOrEmpty(command))
            {
                return new CommandResult() { Result = CommandResultType.NotFound, Message = "命令必须先设定名称", Data = null };
            }
            var json = data.ToJsonString();
            var result = client.QueryCommand(command, data, 1, 10000);
            return result;
        }

        /// <summary>
        /// 异步执行命令
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="client"></param>
        /// <param name="data"></param>
        /// <param name="callback"></param>
        public static void ExecuteCommand<T>(this IMessageClient client, T data, Action<CommandResult> callback) where T : class, new()
        {
            var command = GetCommandName<T>();
            if (string.IsNullOrEmpty(command))
            {
                callback(new CommandResult() { Result = CommandResultType.NotFound, Message = "命令必须先设定名称", Data = null });
                return;
            }
            var json = data.ToJsonString();
            client.QueryCommand(command, data, (result) =>
            {
                callback?.Invoke(result);
            }, 1, 10000);
        }

        /// <summary>
        /// 执行命令
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="client"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static CommandResult ExecuteCommand<T>(this IMessageClient client, T data) where T : class, new()
        {
            var command = GetCommandName<T>();
            if (string.IsNullOrEmpty(command))
            {
                return new CommandResult() { Result = CommandResultType.NotFound, Message = "命令必须先设定名称", Data = null };
            }
            var json = data.ToJsonString();
            var result = client.SendCommand(command, data, 1, 10000);
            return result;
        }
        

        /// <summary>
        /// 获取命令名称
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        private static string GetCommandName<T>() where T : class, new()
        {
            var type = typeof(T);
            var attr = type.GetAttribute<CommandRequestAttribute>();
            if (attr == null)
            {
                return "";
            }
            var command = attr.Command;
            return command;
        }
    }
}
