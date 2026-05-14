using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler
{
    public class ShareClient<T> : AbstractCommandClient, IShareClient<T> where T : IClientController, new()
    {
        public T Controller { private set; get; }
        public ShareClient() : base()
        {
            Controller = new T();
            Controller.SetCommandClient(this);
            ServerID = Controller.ServerID;
        }

        /// <summary>
        /// 连接
        /// </summary>
        /// <returns></returns>
        public override bool Connect()
        {
            if (!base.Connect())
            {
                return false;
            }

            var result = Controller.Connect();
            if (!result)
            {
                base.Disconnect();
                ErrorString = Controller.ErrorString;
                return false;
            }
            return result;
        }

        /// <summary>
        /// 断开
        /// </summary>
        /// <returns></returns>
        public override bool Disconnect()
        {
            if (IsConnected)
            {
                Controller.Disconnect();
                return base.Disconnect();
            }
            return true;
        }
    }
}
