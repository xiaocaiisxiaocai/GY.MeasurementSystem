using System;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.SocketHandler;
using System.Net;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Server
{
    /// <summary>
    /// 客户端信息
    /// </summary>
    public class ClientInfo : IDisposable
    {
        #region 属性
        /// <summary>
        /// TcpSocket处理器
        /// </summary>
        public AbstractTcpSocketClientHandler TcpSocketClientHandler { private set; get; }

        /// <summary>
        /// 客户端ID
        /// </summary>
        public Guid ClientUID { private set; get; }

        /// <summary>
        /// 客户端IP
        /// </summary>
        public string ClientIP { private set; get; }

        /// <summary>
        /// 客户端名称
        /// </summary>
        public string ClientName { set; get; }
        #endregion

        /// <summary>
        /// 构造函数.
        /// </summary>
        /// <param name="abstractTcpSocketClientHandler">The socket client handler</param>
        public ClientInfo(AbstractTcpSocketClientHandler abstractTcpSocketClientHandler)
        {
            TcpSocketClientHandler = abstractTcpSocketClientHandler;
            if (TcpSocketClientHandler == null || TcpSocketClientHandler.Socket == null)
            {
                ClientUID = Guid.Empty;
                ClientIP = string.Empty;
                ClientName = string.Empty;
            }
            else
            {
                ClientUID = TcpSocketClientHandler.UUID;
                ClientIP = ((IPEndPoint)TcpSocketClientHandler.Socket.IPEndPoint).Address.ToString();
                ClientName = string.Empty;
            }
        }
        
        /// <summary>
        /// 输出字符串信息.
        /// </summary>
        /// <returns>客户端信息</returns>
        public override string ToString()
        {
            if (TcpSocketClientHandler == null)
            {
                return "Client Info: null";
            }
            return string.Format("Client Info: {0},{1}", ClientUID, TcpSocketClientHandler.ToString());
        }

        #region IDisposable Members

        /// <summary>
        /// 销毁客户端
        /// </summary>
        public void Dispose()
        {
            if (TcpSocketClientHandler == null)
            {
                return;
            }
            TcpSocketClientHandler.Dispose();
            TcpSocketClientHandler = null;
        }

        #endregion
    }
}
