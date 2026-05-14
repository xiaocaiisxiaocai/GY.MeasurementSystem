using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.PointTest.Commands.Data
{
    /// <summary>
    /// 队列状态
    /// </summary>
   public enum QueueStatus
    {
        /// <summary>
        /// 错误
        /// </summary>
        Error = -1,
        /// <summary>
        /// 队列中
        /// </summary>
        InQueue = 0,
        /// <summary>
        /// 运行中
        /// </summary>
        Running = 1,
        /// <summary>
        /// 关闭
        /// </summary>
        Closed = 2
    }
}
