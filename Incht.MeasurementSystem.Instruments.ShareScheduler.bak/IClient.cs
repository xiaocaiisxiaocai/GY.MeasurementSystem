using Incht.MeasurementSystem.Instruments;
using Incht.MeasurementSystem.Instruments.Communicator.TCPIP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler
{
    public interface IClient 
    {
        bool Initialize(LANConfigure setting);
        bool Connect();
        bool Disconnect();
        bool IsConnected { get; }
        string ErrorString { get; }
    }
}
