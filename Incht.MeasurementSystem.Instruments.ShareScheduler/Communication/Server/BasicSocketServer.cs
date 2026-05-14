using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Server;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Server
{
    /// <summary>
    /// Socket服务器基类
    /// </summary>
    public class BasicSocketServer : AbstractSocketServer
    {
        /// <summary>
        /// 返回一个客户端示例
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
