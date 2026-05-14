using System;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Message
{
    /// <summary>
    /// 消息异常
    /// </summary>
    public class MessageException : Exception
    {
        /// <summary>
        /// 构造函数.
        /// </summary>
        /// <param name="message">异常消息</param>
        public MessageException(string message) 
            :base(message)
        {
        }
    }
}
