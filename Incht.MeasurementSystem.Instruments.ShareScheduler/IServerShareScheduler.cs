using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler
{
    public interface IServerShareScheduler<IServerController> : ICommandServer
    {
        IServerController Controller { get; }
    }
}
