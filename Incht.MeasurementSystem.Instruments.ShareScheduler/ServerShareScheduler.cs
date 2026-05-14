using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler
{
    public class ServerShareScheduler<T> : AbstractCommandServer, IServerShareScheduler<T> where T : IServerController, new()
    {
        public T Controller { private set; get; }

        public ServerShareScheduler() : base()
        {
            Controller = new T();
            Controller.SetCommandServer(this);
            ServerID = Controller.ServerID;
        }

        public override bool Start(int port)
        {
            if (!Controller.IsStarted)
            {
                if (!Controller.Connect())
                {
                    ErrorString = Controller.ErrorString;
                    return false;
                }
            }
            if (!base.Start(port))
            {
                Controller.Disconnect();
                return false;
            }
            return true;
        }

        public override bool Stop()
        {
            if (Controller.IsStarted)
            {
                Controller.Disconnect();
            }
            return base.Stop();
        }
    }
}
