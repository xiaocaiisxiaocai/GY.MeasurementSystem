using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.PointTestShare.Commands.Data
{
    public enum QueueStatus
    {
        Error = -1,
        InQueue = 0,
        Running = 1,
        Closed = 2
    }
}
