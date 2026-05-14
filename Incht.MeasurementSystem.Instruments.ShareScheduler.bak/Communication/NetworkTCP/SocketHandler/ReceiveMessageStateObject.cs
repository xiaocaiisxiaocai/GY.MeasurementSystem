using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.NetworkTCP.Message;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.NetworkTCP.SocketHandler
{
    /// <summary>
    /// This class represents the object for a received message in the asynchronous receiving.
    /// </summary>
    public class ReceiveMessageStateObject
    {
        public AbstractTcpSocketClientHandler Handler { get; set; }
        public AbstractMessage Message { get; set; }
    }
}
