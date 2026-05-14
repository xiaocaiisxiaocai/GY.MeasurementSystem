using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.NetworkTCP.Server;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.NetworkTCP.Server
{
    /// <summary>
    /// Basic Socket Server. Implements the AbstractSocketServer class. The socket client handler class is BasicSocketClientHandler.
    /// </summary>
    public class BasicSocketServer : AbstractSocketServer
    {
        /// <summary>
        /// Return a BasicSocketClientHandler instance.
        /// </summary>
        /// <param name="handler">The socket client handler</param>
        /// <param name="sslStream">The ssl stream</param>
        /// <param name="sendHandleTimeout">The send timeout</param>
        /// <param name="socketSendTimeout">The socket timeout</param>
        /// <returns>The socket client handler</returns>
        protected override SocketHandler.AbstractTcpSocketClientHandler GetHandler(System.Net.Sockets.Socket handler, System.Net.Security.SslStream sslStream)
        {
            return new SocketHandler.AsyncSocketClientHandler(handler, sslStream);
        }
    }
}
