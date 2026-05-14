using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Command;
using Incht.MeasurementSystem.Instruments.ShareScheduler.PointTest.Commands.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.PointTest.Commands
{
    /// <summary>
    /// 客户端指令处理
    /// </summary>
    class ClientCommands : ICommands
    {
        /// <summary>
        /// 客户端
        /// </summary>
        private readonly PointTestClientController controller;

        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="c"></param>
        public ClientCommands(PointTestClientController c)
        {
            controller = c;
        }

        /// <summary>
        /// 客户端状态
        /// </summary>
        /// <param name="queueID"></param>
        /// <param name="wavelength"></param>
        /// <param name="status"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        public CommandResult ClientResultQueue(Guid queueID, double wavelength, QueueStatus status, string message)
        {
            var newStatus = controller.GetQueueStatus(queueID);
            controller.SetQueueStatus(queueID, status, message);

            return new CommandResult().SetSuccess("", ((int)newStatus).ToString());
        }
    }
}
