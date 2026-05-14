using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Message
{
    [Serializable]
    public class CommandMessageData
    {
        public Guid MessageID { set; get; }
        public Guid ClientID { set; get; }
        public MessageType MessageType { set; get; }
        public string MessageText { set; get; }
    }
}
