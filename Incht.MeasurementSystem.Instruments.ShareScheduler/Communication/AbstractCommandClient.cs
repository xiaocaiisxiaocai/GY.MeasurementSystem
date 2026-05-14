using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Incht.MeasurementSystem.Instruments.Communicator.TCPIP;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Client;
using System.Net;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Command;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.SocketHandler;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Message;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Server;
using System.Collections.Concurrent;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication
{
    public class AbstractCommandClient : ICommandClient
    {
        /// <summary>
        /// 服务器ID
        /// </summary>
        public string ServerID { protected set; get; } = Guid.Empty.ToString();
        /// <summary>
        /// 连接服务器
        /// </summary>
        private BasicSocketClient client;
        /// <summary>
        /// 命令处理器
        /// </summary>
        public CommandHandler CommandHandler { private set; get; }
        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrorString { protected set; get; }
        /// <summary>
        /// 服务器信息
        /// </summary>
        protected IPEndPoint ServerEndPoint { private set; get; }

        /// <summary>
        /// 命令回调用
        /// </summary>
        public Action<ClientInfo, CommandData<Dictionary<string, object>>, CommandResult, bool, string> CommandCallBack;

        /// <summary>
        /// 服务端
        /// </summary>
        public ClientInfo ServerInfo { private set; get; }

        public bool IsConnected
        {
            get
            {
                return client != null && client.IsConnected;
            }
        }

        /// <summary>
        /// 任务工厂
        /// </summary>
        //protected readonly TaskFactory taskFactory;

        /// <summary>
        /// 构造
        /// </summary>
        public AbstractCommandClient()
        {
            //taskFactory = new TaskFactory();
            CommandHandler = new CommandHandler();
        }

      
        /// <summary>
        /// 连接
        /// </summary>
        /// <returns></returns>
        public virtual bool Connect()
        {
            if (ServerEndPoint != null)
            {
                if (client == null || !client.IsConnected)
                {
                    try
                    {
                        client = new BasicSocketClient();
                        client.ReceiveMessageEvent += new ReceiveMessageDelegate(client_ReceiveMessageEvent);
                        client.ConnectionEvent += new SocketConnectionDelegate(client_ConnectionEvent);
                        client.CloseConnectionEvent += new SocketConnectionDelegate(client_CloseConnectionEvent);
                        client.Connect(ServerEndPoint);
                    }
                    catch (Exception ex)
                    {
                        ErrorString = ex.Message;
                        client = null;
                        return false;
                    }
                    ServerInfo = client.GetServer();
                    var result = CommandHandler.QueryCommand(
                            ServerInfo,
                            "connect",
                            new Dictionary<string, object>() {
                                { "ClientID",  ServerInfo.ClientUID },
                                { "ClientName",  $"{Environment.MachineName}/{Environment.UserName}" },
                                { "ServerID", ServerID}
                            },
                            1,
                            10000);

                    if (result.Result != CommandResultType.Ok)
                    {
                        ErrorString = result.Message;
                        client.Close();
                        client = null;
                        return false;
                    }
                }
                return true;
            }
            return false;
        }


        private void client_CloseConnectionEvent(AbstractTcpSocketClientHandler handler)
        {

        }

        private void client_ConnectionEvent(AbstractTcpSocketClientHandler handler)
        {
        }

        private ConcurrentQueue<Action> _action = new ConcurrentQueue<Action>();
        private void ProcessingReceive()
        {
            while (IsConnected)
            {
                if (_action.IsEmpty)
                    System.Threading.Thread.Sleep(1);

                var action = default(Action);
                if (_action.TryDequeue(out action))
                    action();
            }

        }

        private void client_ReceiveMessageEvent(AbstractTcpSocketClientHandler handler, AbstractMessage message)
        {
            //taskFactory.StartNew(() =>
            //{  
                var receivedMessage = message as CommandMessage;
                if (receivedMessage == null)
                    return;
                var messageObj = receivedMessage.GetMessage();

                if (messageObj == null)
                    return;
                if (ServerInfo != null)
                    CommandHandler.ProcessingCommand(ServerInfo, messageObj, CommandCallBack);
            //});
        }

        /// <summary>
        /// 断开
        /// </summary>
        /// <returns></returns>
        public virtual bool Disconnect()
        {
            if(client != null)
                client.Close();

            client = null;
            return true;
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="setting"></param>
        /// <returns></returns>
        public bool Initialize(LANConfigure setting)
        {
            ServerEndPoint = new IPEndPoint(IPAddress.Parse(setting.IPAdress), setting.Port);
            return true;
        }

        /// <summary>
        /// 执行名称
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="data"></param>
        /// <param name="callback"></param>
        public void ExecuteCommand<T>(T data, Action<CommandResult> callback) where T : class, new()
        {
            if (!IsConnected)
            {
                return;
            }
            this.CommandHandler.ExecuteCommand(this.ServerInfo, data, callback);
        }

        /// <summary>
        /// 执行命令
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="data"></param>
        /// <returns></returns>
        public CommandResult ExecuteCommand<T>(T data) where T : class, new()
        {
            if (!IsConnected)
            {
                return new CommandResult() { Result = CommandResultType.Unauthorized, Message = "未连接到服务器" };
            }
            return this.CommandHandler.ExecuteCommand(this.ServerInfo, data);
        }
    }
}
