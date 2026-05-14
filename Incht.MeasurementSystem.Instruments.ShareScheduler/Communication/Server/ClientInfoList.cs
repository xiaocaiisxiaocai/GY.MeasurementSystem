using System;
using System.Collections;
using System.Diagnostics;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.SocketHandler;
using Incht.Common.Extensions;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Server
{
    /// <summary>
    /// 客户端稽核
    /// </summary>
    class ClientInfoList : IDisposable
    {
        /// <summary>
        /// Hashtable保存客户端
        /// </summary>
        private Hashtable clientList = Hashtable.Synchronized(new Hashtable());

        #region 添加，移除客户端方法

        /// <summary>
        /// 添加一个客户端端
        /// </summary>
        /// <param name="client">The client to add</param>
        public void AddClient(ClientInfo client)
        {
            lock (this)
            {
                if (!clientList.ContainsKey(client))
                {
                    clientList.Add(client.TcpSocketClientHandler, client);
                    if (NetworkTCPSetting.TraceTcpSocket) Trace.WriteLine(string.Format("{0} added to the server", client));
                }
            }
        }

        /// <summary>
        /// 移除一个客户端
        /// </summary>
        /// <param name="client">The client to remove</param>
        public void RemoveClient(ClientInfo client)
        {
            if (client == null || client.TcpSocketClientHandler == null)
            {
                lock (this)
                {
                    AbstractTcpSocketClientHandler[] handlerList = new AbstractTcpSocketClientHandler[clientList.Count];
                    clientList.Keys.CopyTo(handlerList, 0);
                    foreach (var item in handlerList)
                    {
                        if (item.Socket == null)
                            clientList.Remove(item);
                    }
                }
                return;
            }
            lock (this)
            {
                if (clientList.ContainsKey(client.TcpSocketClientHandler))
                {
                    clientList.Remove(client.TcpSocketClientHandler);
                    if (NetworkTCPSetting.TraceTcpSocket) Trace.WriteLine(string.Format("{0} removed from the server", client));
                }
            }
        }

        #endregion

        #region Properties

        /// <summary>
        /// 获取客户端端个数
        /// </summary>
        public virtual int Count
        {
            get
            {
                lock (this)
                {
                    return clientList.Count;
                }
            }
        }

        /// <summary>
        /// TCPSocket得到客户端.
        /// </summary>
        /// <param name="abstractTcpSocketClientHandler">TCPSocket</param>
        /// <returns>客户端信息</returns>
        public virtual ClientInfo this[AbstractTcpSocketClientHandler abstractTcpSocketClientHandler]
        {
            get
            {
                lock (this)
                {
                    if (!clientList.ContainsKey(abstractTcpSocketClientHandler))
                    {
                        return null;
                    }
                    return (ClientInfo)clientList[abstractTcpSocketClientHandler];
                }
            }
        }

        /// <summary>
        /// 从客户端ID得到客户端
        /// </summary>
        /// <param name="clientUID">客户端ID</param>
        /// <returns>客户端信息</returns>
        public virtual ClientInfo this[string clientUID]
        {
            get
            {
                var id = clientUID.ExtendToGuidOrMD5();
                return this[id];
            }
        }

        /// <summary>
        /// 从客户端ID得到客户端
        /// </summary>
        /// <param name="clientUID">客户端ID</param>
        /// <returns>客户端信息</returns>
        public virtual ClientInfo this[Guid clientUID]
        {
            get
            {
                lock (this)
                {
                    ClientInfo ret = null;
                    foreach (ClientInfo client in clientList.Values)
                    {
                        if (client.ClientUID == clientUID)
                        {
                            ret = client;
                            break;
                        }
                    }
                    return ret;
                }
            }
        }

        #endregion

        /// <summary>
        /// 复制一个新的客户端清单
        /// </summary>
        /// <returns>A clone of the client list as a Client Info array</returns>
        public ClientInfo[] CloneClientList()
        {
            lock (this)
            {
                ClientInfo[] handlerList = new ClientInfo[clientList.Count];
                clientList.Values.CopyTo(handlerList, 0);
                return handlerList;
            }
        }

        #region IDisposable Members

        /// <summary>
        /// 销毁所有客户端
        /// </summary>
        public void Dispose()
        {
            lock (this)
            {
                foreach (ClientInfo clientInfo in clientList.Values)
                {
                    if (clientInfo.TcpSocketClientHandler != null)
                    {
                        clientInfo.TcpSocketClientHandler.Dispose();
                    }
                }
            }
        }

        #endregion
    }
}
