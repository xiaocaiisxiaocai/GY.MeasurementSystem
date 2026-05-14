using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net.Sockets;
using System.Net.Security;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.NetworkTCP.SocketHandler;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.NetworkTCP.Message;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.NetworkTCP.SocketHandler
{
    /// <summary>
    /// Basic Socket Client Handler. Implements the AbstractAsyncTcpSocketClientHandler class. The message class is BasicMessage.
    /// </summary>
    class AsyncSocketClientHandlerReceiveQueue : AbstractAsyncTcpSocketClientHandler
    {
        /// <summary>
        /// The constructor for SSL connection.
        /// </summary>
        /// <param name="handler">The socket cient handler</param>
        /// <param name="stream">The ssl stream</param>
        public AsyncSocketClientHandlerReceiveQueue(Socket handler, SslStream stream)
            : base(handler, stream, true)
        {
        }

        /// <summary>
        /// The constructor for not SSL connection.
        /// </summary>
        /// <param name="handler">The socket cient handler</param>
        public AsyncSocketClientHandlerReceiveQueue(Socket handler)
            : base(handler, null, true)
        {
        }

        /// <summary>
        /// Return a BasicMessage empty instance.
        /// </summary>
        /// <returns>The BasicMessage instance</returns>
        protected override AbstractMessage GetMessageInstance()
        {
            return new JsonMessage();
        }
    }
}
