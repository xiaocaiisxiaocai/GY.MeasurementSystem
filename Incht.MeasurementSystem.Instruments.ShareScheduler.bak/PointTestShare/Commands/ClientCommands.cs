using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication;
using Incht.MeasurementSystem.Instruments.ShareScheduler.PointTestShare.Commands.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.PointTestShare.Commands
{
    class ClientCommands : ICommands
    {
        private ClientController _controller;
        public ClientCommands(ClientController controller)
        {
            _controller = controller;
        }

        public CommandResult ClientResultQueue(Guid queueID, double wavelength, QueueStatus status, string message)
        {
            var newStatus = _controller.GetQueueStatus(queueID);
            _controller.SetQueueStatus(queueID, status, message);

            return new CommandResult().SetSuccess("", ((int)newStatus).ToString());
        }
    }
}
