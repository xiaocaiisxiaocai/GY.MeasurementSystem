using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.PointTestShare.Commands.Data
{
    [CommandRequest("ClientCommands.ClientResultQueue")]
    public class ClientResultQueue
    {
        /// <summary>
        /// 队列ID
        /// </summary>
        public Guid QueueID { set; get; }

        /// <summary>
        /// 路由ID
        /// </summary>
        public int RountID { set; get; }
        /// <summary>
        /// 波长
        /// </summary>
        public double Wavelength { set; get; }

        /// <summary>
        /// 状态
        /// </summary>
        public QueueStatus Status { set; get; }

        /// <summary>
        /// 消息
        /// </summary>
        public string Message { set; get; }
    }
}
