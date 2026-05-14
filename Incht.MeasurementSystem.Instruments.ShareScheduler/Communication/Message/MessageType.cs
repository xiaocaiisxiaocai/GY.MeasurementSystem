using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Message
{
    /// <summary>
    /// 消息类型
    /// </summary>
    public enum MessageType
    {
        /// <summary>
        /// 发送状态
        /// </summary>
        Status = 0,
        /// <summary>
        /// 命令
        /// </summary>
        Command = 1,
        /// <summary>
        /// 消息
        /// </summary>
        Message = 2,
        /// <summary>
        /// 命令反馈
        /// </summary>
        Result = 11
    }

}
