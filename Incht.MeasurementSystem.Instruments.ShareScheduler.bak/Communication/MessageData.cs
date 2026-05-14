using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication
{
    [Serializable]
    public class MessageData
    {
        public string ClientID { set; get; }
        public string IPAddr { set; get; }
        public string MessageID { set; get; }
        public MessageType MessageType { set; get; }
        public string MessageText { set; get; }
        public DateTime MessageTime { set; get; }
    }
}
