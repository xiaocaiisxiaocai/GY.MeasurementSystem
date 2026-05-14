using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.NetworkTCP.Client;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.NetworkTCP.SocketHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.NetworkTCP.Message;
using System.Net;
using System.Threading.Tasks;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.NetworkTCP
{
    public class AppClient
    {
        private BasicSocketClient client;
        /// <summary>
        /// 消息控制器
        /// </summary>

        private readonly MessageController controller;

        public CommandHandler CommandHandler { private set; get; }

        private IMessageClient server;
        /// <summary>
        /// 信息回调
        /// </summary>
        public Action<string> MessageCallback;
        /// <summary>
        /// 错误消息回调
        /// </summary>
        public Action<string> ErrorCallback;
        /// <summary>
        /// 命令回调用
        /// </summary>
        public Action<IMessageClient, string, string, string, string> CommandCallBack;
        public AppClient() : this(Guid.NewGuid().ToString())
        { }

        public AppClient(string clientID)
        {
            ClientID = clientID;
            controller = new MessageController();
            CommandHandler = new CommandHandler();
        }

        private void client_CloseConnectionEvent(AbstractTcpSocketClientHandler handler)
        {
        }

        private void client_ConnectionEvent(AbstractTcpSocketClientHandler handler)
        {
        }

        private void client_ReceiveMessageEvent(AbstractTcpSocketClientHandler handler, AbstractMessage message)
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
            if (server == null || msg.ClientID != AppServer.ServiceID)
                return; //只接受服务器指令

            //if (e.MessageType != MessageType.Status)
            //    server.RespondCommand(e.MessageID);

            switch (msg.MessageType)
            {
                case MessageType.Command:
                    var data = CommandData<Dictionary<string, object>>.Deserialize(msg.MessageText);
                    if (data == null)
                        return;

                    if (server != null)
                        CommandHandler.ExecuteCommand(server, msg.MessageID, data.Command, data.Param, CommandCallBack);
                    break;
                case MessageType.Status:
                    controller.SetResponded(msg.MessageID);
                    break;
                case MessageType.Result:
                    controller.RefreshCommand(msg.MessageID, msg.MessageText);
                    break;
                case MessageType.Message:
                    MessageCallback?.Invoke(msg.MessageText);
                    break;
                case MessageType.Error:
                    ErrorCallback?.Invoke(msg.MessageText);
                    break;
            }
        }


        /// <summary>
        /// 接收服务信息端口
        /// </summary>
        public int ClientPort { private set; get; } = 15000;
        /// <summary>
        /// 是否连接到服务器
        /// </summary>
        public bool IsConnect { private set; get; } = false;

        /// <summary>
        /// 客户端ID
        /// MAC地址，不以IP做标识
        /// </summary>
        public string ClientID { private set; get; }


        /// <summary>
        /// 连接到服务器
        /// </summary>
        /// <param name="ip">服务器IP</param>
        /// <param name="port">服务器端口</param>
        /// <param name="type">服务器通讯类型</param>
        /// <returns></returns>
        public CommandResult Connect(
            string ip,
            int port)
        {
            if (client == null)
            {
                try
                {
                    client = new BasicSocketClient();
                    client.ReceiveMessageEvent += new ReceiveMessageDelegate(client_ReceiveMessageEvent);
                    client.ConnectionEvent += new SocketConnectionDelegate(client_ConnectionEvent);
                    client.CloseConnectionEvent += new SocketConnectionDelegate(client_CloseConnectionEvent);
                    client.Connect(new IPEndPoint(IPAddress.Parse(ip), port));
                }
                catch(Exception ex)
                {
                    client = null;
                    return new CommandResult() { Result = CommandResultType.ServerError, Message = ex.Message };
                }
               
            }

            server = new MessageClient(this.ClientID, AppServer.ServiceID, ip, port, this.controller, client.ClientHandler);
            var result = SendCommand(
                "connect",
                new Dictionary<string, object>() {
                    { "Port", 15000 }
                });
            IsConnect = result.Result == CommandResultType.Ok;
            return result;
        }

        public CommandResult ReConnect()
        {
            if (server == null)
                return new CommandResult().SetError("服务器已经断开");
            
            var result = SendCommand(
                "connect",
                new Dictionary<string, object>() {
                    { "Port", 15000 }
                });
            IsConnect = result.Result == CommandResultType.Ok;
            return result;
        }

        /// <summary>
        /// 断开连接
        /// </summary>
        /// <returns></returns>
        public CommandResult DisConnect()
        {
            IsConnect = false;
            var result = SendCommand(
                "disconnect",
                new Dictionary<string, object>(), 1, 0);
            if (client != null)
            {
                server = null;
                client.Close();
                client.Dispose();
                client = null;
            }
            return result;
        }

        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="message"></param>
        public CommandResult SendMessage(string message)
        {
            if (server == null)
                return new CommandResult().SetUnauthorized("未连接到服务器");
            return server.SendMessage(message);
        }

        /// <summary>
        /// 发送命令
        /// </summary>
        /// <param name="command"></param>
        /// <param name="param"></param>
        /// <param name="tryCount"></param>
        /// <param name="waitResult"></param>
        /// <returns></returns>
        private CommandResult SendCommand<T>(string command, T param, int tryCount, int waitResult) where T : class, new()
        {
            if (server == null)
                return new CommandResult().SetUnauthorized("未连接到服务器");

            if (client == null || !client.IsConnected)
            {
                try
                {
                    client = new BasicSocketClient();
                    client.ReceiveMessageEvent += new ReceiveMessageDelegate(client_ReceiveMessageEvent);
                    client.ConnectionEvent += new SocketConnectionDelegate(client_ConnectionEvent);
                    client.CloseConnectionEvent += new SocketConnectionDelegate(client_CloseConnectionEvent);
                    client.Connect(new IPEndPoint(IPAddress.Parse(server.IP), server.Port));
                }
                catch (Exception ex)
                {
                    return new CommandResult() { Result = CommandResultType.ServerError, Message = ex.Message };
                }
            }


            var result = server.SendCommand(command, param, tryCount, waitResult);
            if (result.Result == CommandResultType.Unauthorized)
            {
                if (ReConnect().Result == CommandResultType.Ok)
                    result = server.SendCommand(command, param, tryCount, waitResult);
            }
            return result;
        }

        /// <summary>
        /// 发送命令（无需反馈信息）
        /// </summary>
        /// <param name="command"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public CommandResult SendCommand(string command, Dictionary<string, object> param)
        {
            return SendCommand(command, param, 1, 0);
        }

        /// <summary>
        /// 查询命令
        /// </summary>
        /// <param name="command"></param>
        /// <param name="param"></param>
        /// <param name="tryCount"></param>
        /// <param name="waitResult"></param>
        /// <returns></returns>
        public CommandResult QueryCommand<T>(string command, T param, int tryCount, int waitResult) where T : class, new()
        {
            return SendCommand(command, param, tryCount, waitResult);
        }

        /// <summary>
        /// 异步调用
        /// </summary>
        /// <param name="command"></param>
        /// <param name="param"></param>
        /// <param name="callback"></param>
        /// <param name="tryCount"></param>
        /// <param name="waitResult"></param>
        public void AsyncQueryCommand<T>(string command, T param, Action<CommandResult> callback, int tryCount = 1, int waitResult = 60000) where T : class, new()
        {
            if (server == null)
            {
                callback(new CommandResult().SetError("未连接到服务器"));
                return;
            }
            var newCallback = new Action<CommandResult>((result) =>
            {
                if (result.Result == CommandResultType.Unauthorized)
                {
                    if (ReConnect().Result == CommandResultType.Ok)
                        result = server.SendCommand(command, param, tryCount, waitResult);
                }
                callback?.Invoke(result);
            });
            server.QueryCommand(command, param, newCallback, tryCount, waitResult);
        }

        public void Dispose()
        {
            if (IsConnect)
                DisConnect();

        }
    }
}
