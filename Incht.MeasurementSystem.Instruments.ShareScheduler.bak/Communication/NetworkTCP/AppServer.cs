using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.NetworkTCP.Server;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.NetworkTCP.SocketHandler;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.NetworkTCP.Message;
using Incht.Common.Extensions;
using System.Threading.Tasks;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.NetworkTCP
{
    public class AppServer : IDisposable
    {/// 服务器ID
     /// </summary>
        public const string ServiceID = "00000000-0000-0000-0000-000000000000";

        /// <summary>
        /// 服务器
        /// </summary>
        private BasicSocketServer server;
        /// <summary>
        /// 消息客户端
        /// </summary>
        private readonly IDictionary<string, IMessageClient> clients;
        /// <summary>
        /// 消息控制器
        /// </summary>

        private readonly MessageController controller;
        /// <summary>
        /// 命令调用器
        /// </summary>
        public CommandHandler CommandHandler { private set; get; }

        /// <summary>
        /// 命令回调用
        /// </summary>
        public Action<IMessageClient, string, string, string, string> CommandCallBack;

        /// <summary>
        /// 信息回调
        /// </summary>
        public Action<IMessageClient, string> MessageCallback;
        public AppServer()
        {
            controller = new MessageController();
            CommandHandler = new CommandHandler();
            clients = new ConcurrentDictionary<string, IMessageClient>();
           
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

        /// <summary>
        /// 开始服务
        /// </summary>
        /// <param name="port">端口</param>
        public void Start(int port)
        {
            if (server != null)
                return;
            server = new BasicSocketServer();
            server.ReceiveMessageEvent += new ReceiveMessageDelegate(server_ReceiveMessageEvent);
            server.ConnectionEvent += new SocketConnectionDelegate(server_ConnectionEvent);
            server.CloseConnectionEvent += new SocketConnectionDelegate(server_CloseConnectionEvent);
            server.Init(new IPEndPoint(IPAddress.Any, port));
            server.StartUp();
        }

        /// <summary>
        /// 停止服务
        /// </summary>
        public void Stop()
        {
            if (server == null)
                return;
            server.Shutdown();
            server.Dispose();
            server = null;
        }

        private void RecvMessage(AbstractTcpSocketClientHandler handler, MessageData msg)
        {
            var data = default(CommandData<Dictionary<string, object>>);
            switch (msg.MessageType)
            {
                case MessageType.Command:
                    data = CommandData<Dictionary<string, object>>.Deserialize(msg.MessageText);
                    if (data == null)
                        return;
                    break;
                case MessageType.Status: //接收回复
                    controller.SetResponded(msg.MessageID);
                    return;
                case MessageType.Result: //反馈信息
                    controller.RefreshCommand(msg.MessageID, msg.MessageText);
                    break;
                case MessageType.Message:
                    break;
                case MessageType.Error:
                    break;
            }

            //反馈客户接到消息
            if (MessageType.Status == msg.MessageType)
                return;
            var client = GetClient(msg.ClientID);

            var isConnectCommand = msg.MessageType == MessageType.Command &&
                data.Command.Equals("connect", StringComparison.OrdinalIgnoreCase);

            var isConnected = client != null;

            if (!isConnected || isConnectCommand)
            {
                //端口
                var port = 15000;

                client = new MessageClient(ServiceID, msg.ClientID, handler.IPAddr(), port, this.controller, handler);
               
            }
            //client.RespondCommand(e.MessageID);

            if (msg.MessageType == MessageType.Command)
            {
                switch (data.Command.ToLower())
                {
                    case "connect":
                        isConnected = true;

                        var duclient = clients.Values.FirstOrDefault(q => q.IP == client.IP && q.Port == client.Port);
                        if (duclient != null)
                            clients.Remove(duclient.ClientID);

                        clients[msg.ClientID] = client;
                        break;
                    case "disconnect":
                        clients.Remove(msg.ClientID);
                        break;
                    case "isconnect?":
                        break;
                }

                var errorMessage = "";
                if (!isConnected)
                {
                    errorMessage = $"客户端[{msg.ClientID}]已经登出了系统";
                }
               // else if (client.IP != msg.IPAddr)
                //{
               //     var newClient = new MessageClient(ServiceID, msg.ClientID, handler.IPAddr(), 15000, this.controller, handler);
                //    clients[msg.ClientID] = newClient;
                //    client = newClient;
                    //errorMessage = "客户端网络已经改变,需要您重新登陆";
                //}
                CommandHandler.ExecuteCommand(client, msg.MessageID, data.Command, data.Param, CommandCallBack, errorMessage);
            }
            else if (msg.MessageType == MessageType.Message)
                MessageCallback?.Invoke(client, msg.MessageText);

        }

        public IMessageClient GetClient(IMessageClient client)
        {
            return clients.Values.FirstOrDefault(q => q.ClientID == client.ClientID || (q.IP == client.IP || q.Port == client.Port));
        }

        public IMessageClient GetClient(string clientID)
        {
            var client = default(IMessageClient);
            clients.TryGetValue(clientID, out client);
            return client;
        }

        public IEnumerable<IMessageClient> GetClients()
        {
            return clients.Values;
        }

        public int ClientsCount
        {
            get
            {
                return clients.Count;
            }
        }

        public bool Synchronization(string command, Dictionary<string, object> param, Action<string> resultCallback = null)
        {
            if (clients.Count < 1)
            {
                resultCallback?.Invoke("没有客户端连接到服务");
                return false;
            }

            foreach (var client in clients.Values)
            {
                var result = client.SendCommand(command, param);
                if (result.Result != CommandResultType.Ok)
                {
                    resultCallback?.Invoke($"向 {client.ClientID} 发送命令{command}失败:{result.Message}");
                }
                else
                {
                    resultCallback?.Invoke($"向 {client.ClientID} 发送命令{command}成功");
                }
            }
            return true;
        }

        /// <summary>
        /// 消息广播
        /// </summary>
        /// <param name="message">广播消息</param>
        /// <returns></returns>
        public bool Broadcast(string message, Action<string> resultCallback = null)
        {
            if (clients.Count < 1)
            {
                resultCallback?.Invoke("没有客户端连接到服务");
                return false;
            }

            foreach (var client in clients.Values)
            {
                var result = client.SendMessage(message);
                if (result.Result != CommandResultType.Ok)
                {
                    resultCallback?.Invoke($"向 {client.ClientID} 发送消息失败:{result.Message}");
                }
                else
                {
                    resultCallback?.Invoke($"向 {client.ClientID} 发送消息成功");
                }
            }
            return true;
        }

        /// <summary>
        /// 检查所有客户端是否在线，如果不在线则移除
        /// </summary>
        public void ClientsIsOnline(Action<string> result = null)
        {
            if (clients.Count < 1)
            {
                result?.Invoke("没有客户端连接到服务");
                return;
            }

            var removes = new List<string>();
            foreach (var client in clients.Values)
            {
                if (!client.IsOnLine())
                {
                    removes.Add(client.ClientID);
                    result?.Invoke($"{client.ClientID}已经离线");
                }
                else
                {
                    result?.Invoke($"{client.ClientID}在线");
                }
            }
            foreach (var item in removes)
            {
                clients.Remove(item);
            }
        }

        public void Dispose()
        {
            Stop();
        }
    }
}
