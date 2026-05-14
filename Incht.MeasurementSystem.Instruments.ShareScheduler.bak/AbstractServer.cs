using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.NetworkTCP.Message;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.NetworkTCP.Server;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.NetworkTCP.SocketHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler
{
    abstract class AbstractServer : IServer
    {
        public Guid ServerID { protected set; get; } = Guid.Empty;
        public string ErrorString { protected set; get; }

        protected BasicSocketServer server { private set; get; }

        public bool Start(int port)
        {
            if (server != null)
                return true;

            server = new BasicSocketServer();
            server.ReceiveMessageEvent += new ReceiveMessageDelegate(server_ReceiveMessageEvent);
            server.ConnectionEvent += new SocketConnectionDelegate(server_ConnectionEvent);
            server.CloseConnectionEvent += new SocketConnectionDelegate(server_CloseConnectionEvent);
            server.Init(new IPEndPoint(IPAddress.Any, port));
            server.StartUp();
            return true;
        }

        public bool Stop()
        {
            throw new NotImplementedException();
        }
        
        private void server_CloseConnectionEvent(AbstractTcpSocketClientHandler handler)
        {

        }

        private void server_ConnectionEvent(AbstractTcpSocketClientHandler handler)
        {

        }

        private void server_ReceiveMessageEvent(AbstractTcpSocketClientHandler handler, AbstractMessage message)
        {
            new TaskFactory().StartNew(() =>
            {
                var receivedMessage = message as JsonMessage;
                if (receivedMessage == null)
                    return;
                var messageObj = receivedMessage.GetMessage();

                if (messageObj == null)
                    return;

                RecvMessage(handler, messageObj);
            });
        }

        private void RecvMessage(AbstractTcpSocketClientHandler handler, MessageData msg)
        {

        }
    }
}
