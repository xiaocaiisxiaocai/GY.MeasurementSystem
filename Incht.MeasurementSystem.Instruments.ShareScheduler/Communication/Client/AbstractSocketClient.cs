using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Diagnostics;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Message;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.SocketHandler;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Client
{
    /// <summary>
    /// 抽线Socket客户端
    /// </summary>
    public abstract class AbstractSocketClient
    {
        /// <summary>
        /// TcpSocket处理器
        /// </summary>
        protected AbstractTcpSocketClientHandler handler = null;
        /// <summary>
        /// 连接委托
        /// </summary>
        private SocketConnectionDelegate connectionEvent = null;
        /// <summary>
        /// 关闭连接委托
        /// </summary>
        private SocketConnectionDelegate closeConnectionEvent = null;
        /// <summary>
        /// 接受消息委托
        /// </summary>
        private SocketConnectionDelegate inReceivingEvent = null;
        /// <summary>
        /// 接收消息委托
        /// </summary>
        private ReceiveMessageDelegate receiveMessageEvent = null;
        /// <summary>
        /// 证书
        /// </summary>
        private bool flagRemoteCertificateNameMismatch = false;
        /// <summary>
        /// Lock object for raise event
        /// </summary>
        private readonly object raiseLock = new object();

        /// <summary>
        /// 默认构造器
        /// </summary>
        public AbstractSocketClient()
            : base()
        {
            // Timeout default value
            KeepAlive = false;
        }

        /// <summary>
        /// Implement this method to create a Socket Client class.
        /// </summary>
        /// <param name="handler">The socket client handler</param>
        /// <param name="stream">The ssl stream</param>
        /// <param name="sendHandleTimeout">The send timeout</param>
        /// <param name="socketSendTimeout">The socket send timeout</param>
        /// <returns></returns>
        protected abstract AbstractTcpSocketClientHandler GetHandler(Socket handler, SslStream stream);

        #region Properties

        /// <summary>
        /// Get/set Socket Keep Alive flag.
        /// </summary>
        public bool KeepAlive
        {
            get
            {
                if (this.handler != null)
                {
                    return this.handler.KeepAlive;
                }
                return false;
            }
            set
            {
                if (this.handler != null)
                {
                    this.handler.KeepAlive = value;
                }
            }
        }

        /// <summary>
        /// 连接状态
        /// </summary>
        public bool IsConnected { private set; get; } = false;

        #endregion

        #region Events

        /// <summary>
        /// 连接事件
        /// </summary>
        public event SocketConnectionDelegate ConnectionEvent
        {
            add { lock (raiseLock) { connectionEvent += value; } }
            remove { lock (raiseLock) { connectionEvent -= value; } }
        }

        /// <summary>
        /// 关闭连接事件
        /// </summary>
        public event SocketConnectionDelegate CloseConnectionEvent
        {
            add { lock (raiseLock) { closeConnectionEvent += value; } }
            remove { lock (raiseLock) { closeConnectionEvent -= value; } }
        }

        /// <summary>
        /// 进入消息事件
        /// </summary>
        public event SocketConnectionDelegate InReceivingEvent
        {
            add { lock (raiseLock) { inReceivingEvent += value; } }
            remove { lock (raiseLock) { inReceivingEvent -= value; } }
        }

        /// <summary>
        /// 接受消息事件
        /// </summary>
        public event ReceiveMessageDelegate ReceiveMessageEvent
        {
            add { lock (raiseLock) { receiveMessageEvent += value; } }
            remove { lock (raiseLock) { receiveMessageEvent -= value; } }
        }

        #endregion

        /// <summary>
        /// 关闭客户端
        /// </summary>
        public void Close()
        {
            if (handler == null)
            {
                return;
            }
            handler.Close();
        }

        #region Connect methods

        /// <summary>
        /// 使用SSL连接服务器
        /// </summary>
        /// <param name="endPoint">The remote end point</param>
        /// <param name="clientCertificatePath">The client certificate file</param>
        /// <param name="certificatePassword">The client certifciate password</param>
        public void Connect(IPEndPoint endPoint, string clientCertificatePath, string certificatePassword)
        {
            // Load the client certificte
            X509Certificate2 clientCertificate = new X509Certificate2(clientCertificatePath, certificatePassword);
            X509CertificateCollection clientCertificateList = new X509CertificateCollection();
            clientCertificateList.Add(clientCertificate);
            // Connect the client to the remote end point
            TcpClient sslTcpClient = new TcpClient();
            sslTcpClient.Connect(endPoint);
            sslTcpClient.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive, this.KeepAlive);
            // Open a ssl stream for the communication
            SslStream sslStream = new SslStream(sslTcpClient.GetStream(), false, new RemoteCertificateValidationCallback(this.OnVerifyCertificate));
            sslStream.AuthenticateAsClient("NONE", clientCertificateList, SslProtocols.Ssl3, false); //TODO: params from config for mutual auth, protocol and revocation
            // Create the socket client handler, add the callback for the event and start to receiving
            Socket client = sslTcpClient.Client;
            client.Blocking = true;
            handler = GetHandler(client, sslStream);
            handler.ReceiveMessageEvent += new ReceiveMessageDelegate(handler_ReceiveMessageEvent);
            handler.CloseConnectionEvent += new SocketConnectionDelegate(handler_CloseConnectionEvent);
            handler.InReceivingEvent += new SocketConnectionDelegate(handler_InReceivingEvent);
            IsConnected = true;
            this.OnConnection(handler);
            handler.StartReceive();
        }

        /// <summary>
        /// 连接服务器
        /// </summary>
        /// <param name="endPoint">The remote end point</param>
        public void Connect(IPEndPoint endPoint)
        {
            // Connect the client to the remote end point
            Socket client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive, this.KeepAlive);
            client.Connect(endPoint);
            client.Blocking = true;
            // Create the socket client handler, add the callback for the event and start to receiving
            handler = GetHandler(client, null);
            handler.ReceiveMessageEvent += new ReceiveMessageDelegate(handler_ReceiveMessageEvent);
            handler.CloseConnectionEvent += new SocketConnectionDelegate(handler_CloseConnectionEvent);
            handler.InReceivingEvent += new SocketConnectionDelegate(handler_InReceivingEvent);
            IsConnected = true;
            this.OnConnection(handler);
            handler.StartReceive();
        }

        #endregion

        #region 验证证书方法

        /// <summary>
        /// 验证证书
        /// </summary>
        /// <param name="sender">The sender</param>
        /// <param name="certificate">The certificate</param>
        /// <param name="chain">The chain</param>
        /// <param name="sslPolicyErrors">The error policy</param>
        /// <returns></returns>
        private bool OnVerifyCertificate(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            lock (this)
            {
                //Return true if the server certificate is ok
                if (sslPolicyErrors == SslPolicyErrors.None)
                {
                    return true;
                }

                bool acceptCertificate = true;
                string msg = "The server could not be validated for the following reason(s):\r\n";

                //The server did not present a certificate
                if ((sslPolicyErrors &
                    SslPolicyErrors.RemoteCertificateNotAvailable) == SslPolicyErrors.RemoteCertificateNotAvailable)
                {
                    msg = msg + "\r\n    -The server did not present a certificate.\r\n";
                    acceptCertificate = false;
                }
                else
                {
                    //The certificate does not match the server name
                    if ((sslPolicyErrors &
                        SslPolicyErrors.RemoteCertificateNameMismatch) == SslPolicyErrors.RemoteCertificateNameMismatch)
                    {
                        if (flagRemoteCertificateNameMismatch)
                        {
                            msg = msg + "\r\n    -The certificate name does not match the authenticated name.\r\n";
                            acceptCertificate = false;
                        }
                        else
                        {
                            if (NetworkTCPSetting.TraceTcpSocket) Trace.WriteLine("The certificate name does not match the authenticated name");
                        }
                    }

                    //There is some other problem with the certificate
                    if ((sslPolicyErrors &
                        SslPolicyErrors.RemoteCertificateChainErrors) == SslPolicyErrors.RemoteCertificateChainErrors)
                    {
                        foreach (X509ChainStatus item in chain.ChainStatus)
                        {
                            if (item.Status != X509ChainStatusFlags.RevocationStatusUnknown &&
                                item.Status != X509ChainStatusFlags.OfflineRevocation)
                            {
                                break;
                            }

                            if (item.Status != X509ChainStatusFlags.NoError)
                            {
                                msg = msg + "\r\n    -" + item.StatusInformation;
                                acceptCertificate = false;
                            }
                        }
                    }
                }
                if (acceptCertificate == false)
                {
                    if (NetworkTCPSetting.TraceTcpSocket) Trace.WriteLine(msg);
                }
                return acceptCertificate;
            }
        }

        #endregion

        #region Raise event methods

        /// <summary>
        /// 触发一个连接事件
        /// </summary>
        /// <param name="abstractTcpSocketClientHandler">The socket client handler closed</param>
        protected virtual void OnConnection(AbstractTcpSocketClientHandler abstractTcpSocketClientHandler)
        {
            connectionEvent?.Invoke(handler);
        }

        /// <summary>
        /// 触发一个断开连接事件
        /// </summary>
        /// <param name="handler">The socket client handler of the close connection</param>
        private void handler_CloseConnectionEvent(AbstractTcpSocketClientHandler handler)
        {
            IsConnected = false;
            closeConnectionEvent?.Invoke(handler);
        }

        /// <summary>
        /// 触发一个消息接受事件
        /// </summary>
        /// <param name="handler">The socket client handler of the close connection</param>
        private void handler_InReceivingEvent(AbstractTcpSocketClientHandler handler)
        {
            inReceivingEvent?.Invoke(handler);
        }

        /// <summary>
        /// 触发一个接收消息时间
        /// </summary>
        /// <param name="handler">The socket client handler of the close connection</param>
        /// <param name="message">The message received</param>
        private void handler_ReceiveMessageEvent(AbstractTcpSocketClientHandler handler, AbstractMessage message)
        {
            OnReceiveMessage(handler, message);
        }

        /// <summary>
        /// 接受到消息
        /// </summary>
        /// <param name="handler">The socket client handler of the close connection</param>
        /// <param name="message">The message received</param>
        protected virtual void OnReceiveMessage(AbstractTcpSocketClientHandler handler, AbstractMessage message)
        {
            receiveMessageEvent?.Invoke(handler, message);
        }

        #endregion

        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="message">The message to send</param>
        /// <returns>True if the message has been sent, otherwise false</returns>
        public bool Send(AbstractMessage message)
        {
            if (handler == null)
            {
                return false;
            }
            return handler.Send(message);
        }

        /// <summary>
        /// 异步发送消息
        /// </summary>
        /// <param name="message">The message to send</param>
        public void SendAsync(AbstractMessage message)
        {
            if (handler == null)
            {
                return;
            }
            handler.SendAsync(message);
        }

        #region IDisposable Members

        /// <summary>
        /// 销毁客户端
        /// </summary>
        public void Dispose()
        {
            if (handler != null)
            {
                handler.Close();
                handler.Dispose();
                handler = null;
            }
        }

        #endregion
    }
}
