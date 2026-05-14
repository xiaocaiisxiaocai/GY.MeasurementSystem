using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler
{
    public interface IServer
    {
        bool Start(int port);
        bool Stop();
        string ErrorString { get; }
    }
}
