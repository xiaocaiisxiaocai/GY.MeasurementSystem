using Incht.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Command
{
    public enum CommandResultType
    {
        /// <summary>
        /// 成功
        /// </summary>
        Ok = 200,
        /// <summary>
        /// 失败
        /// </summary>
        Failed = 400,
        /// <summary>
        /// 未连接
        /// </summary>
        Unauthorized = 401,
        /// <summary>
        /// 未找到方法
        /// </summary>
        NotFound = 404,
        /// <summary>
        /// 超时
        /// </summary>
        Timeout = 408,
        /// <summary>
        /// 服务器异常
        /// </summary>
        ServerError = 500
    }

    /// <summary>
    /// 命令反馈
    /// </summary>
    public class CommandResult
    {
        public CommandResultType Result { set; get; }
        public string Message { set; get; }
        public string Data { set; get; }

        public T GetData<T>()
        {
            var data = default(T);
            try
            {
                if (!string.IsNullOrEmpty(Data))
                    data = Data.FromJsonString<T>();
            }
            catch
            {
            }
            return data;
        }

        /// <summary>
        /// 解析命令反馈
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        public static CommandResult Deserialize(string result)
        {
            var data = default(CommandResult);
            try
            {
                data = result.FromJsonString<CommandResult>();
            }
            catch
            {
            }
            return data;
        }
    }

    public static class CommandReturnExtensions
    {
        public static CommandResult SetSuccess(this CommandResult info, string message)
        {
            return Set(info, CommandResultType.Ok, message, null);
        }

        public static CommandResult SetSuccess(this CommandResult info, string message, string data)
        {
            return Set(info, CommandResultType.Ok, message, data);
        }

        public static CommandResult SetError(this CommandResult info, string message)
        {
            return Set(info, CommandResultType.Failed, message, null);
        }

        public static CommandResult SetError(this CommandResult info, string message, string data)
        {
            return Set(info, CommandResultType.Failed, message, data);
        }

        public static CommandResult SetUnauthorized(this CommandResult info, string message)
        {
            return Set(info, CommandResultType.Unauthorized, message, null);
        }

        public static CommandResult SetTimeout(this CommandResult info, string message)
        {
            return Set(info, CommandResultType.Timeout, message, null);
        }

        public static CommandResult SetException(this CommandResult info, Exception ex)
        {
            return Set(info, CommandResultType.ServerError, ex.Message, ex.ToString());
        }

        public static CommandResult Set(this CommandResult info, CommandResultType result, string message, string data)
        {
            info.Result = result;
            info.Message = message;
            info.Data = data;
            return info;
        }
    }
}
