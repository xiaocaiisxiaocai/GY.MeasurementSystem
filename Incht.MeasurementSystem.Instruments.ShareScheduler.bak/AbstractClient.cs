using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Incht.MeasurementSystem.Instruments.Communicator.TCPIP;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler
{
    public class AbstractClient : IClient
    {
        public string ErrorString
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        public bool IsConnected
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        public bool Connect()
        {
            throw new NotImplementedException();
        }

        public bool Disconnect()
        {
            throw new NotImplementedException();
        }

        public bool Initialize(LANConfigure setting)
        {
            throw new NotImplementedException();
        }
    }
}
