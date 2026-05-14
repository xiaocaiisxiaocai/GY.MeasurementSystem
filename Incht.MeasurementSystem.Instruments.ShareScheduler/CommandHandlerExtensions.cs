using Incht.Common.Extensions;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Command;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler
{
    /// <summary>
    /// 消息客户端拓展
    /// </summary>
    public static class CommandHandlerExtensions
    {
        /// <summary>
        /// 客户执行指令
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="client"></param>
        /// <param name="data"></param>
        /// <param name="callback"></param>
        public static void ExecuteCommand<T>(this CommandHandler handler, ClientInfo client, T data, Action<CommandResult> callback) where T : class, new()
        {
            var command = GetCommandName<T>();
            if (string.IsNullOrEmpty(command))
            {
                callback(new CommandResult() { Result = CommandResultType.NotFound, Message = "命令必须先设定名称", Data = null });
                return;
            }
            var json = data.ToJsonString();
            handler.QueryCommand(client, command, data, (result) =>
               {
                   callback?.Invoke(result);
               }, 1, 100000);

        }

        /// <summary>
        /// 客户端执行指令
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="client"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static CommandResult ExecuteCommand<T>(this CommandHandler handler, ClientInfo client, T data) where T : class, new()
        {
            var command = GetCommandName<T>();
            if (string.IsNullOrEmpty(command))
            {
                return new CommandResult() { Result = CommandResultType.NotFound, Message = "命令必须先设定名称", Data = null };
            }
            var json = data.ToJsonString();
            var result = handler.QueryCommand(client, command, data, 1, 100000);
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
                return type.Name;
            }
            var command = attr.Command;
            return command;
        }
    }
}
