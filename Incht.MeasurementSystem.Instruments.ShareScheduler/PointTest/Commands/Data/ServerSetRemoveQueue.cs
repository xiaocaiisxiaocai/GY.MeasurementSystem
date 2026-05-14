using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.PointTest.Commands.Data
{
    [CommandRequest("ServerCommands.ServerSetRemoveQueue")]
    class ServerSetRemoveQueue
    {
        /// <summary>
        /// 队列ID
        /// </summary>
        public Guid QueueID { set; get; }
    }
}
