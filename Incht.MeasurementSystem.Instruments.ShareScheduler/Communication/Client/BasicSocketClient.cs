using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.SocketHandler;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Client
{
    /// <summary>
    /// Socket客户端基类
    /// </summary>
    public class BasicSocketClient : AbstractSocketClient
    {
        /// <summary>
        /// 返回一个TcpSocketClientHandler新实例
        /// </summary>
        /// <param name="handler">The client socket handler</param>
        /// <param name="stream">The ssl stream</param>
        /// <param name="sendHandleTimeout">The send timeout</param>
        /// <param name="socketSendTimeout">The socket timeout</param>
        /// <returns>The BasicSocketClientHandler instance created</returns>
        protected override AbstractTcpSocketClientHandler GetHandler(System.Net.Sockets.Socket handler, System.Net.Security.SslStream stream)
        {
            return new AsyncSocketClientHandler(handler, stream);
        }

        public Server.ClientInfo GetServer()
        {
            return new Server.ClientInfo(handler);
        }
    }
}
