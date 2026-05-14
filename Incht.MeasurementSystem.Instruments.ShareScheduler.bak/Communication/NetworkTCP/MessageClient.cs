using Incht.Common.Extensions;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.NetworkTCP.Message;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.NetworkTCP.SocketHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.NetworkTCP
{
    class MessageClient : IMessageClient
    {
        private readonly MessageController controller;
        private readonly AbstractTcpSocketClientHandler clientHandler;
        private int respondTime = 5000;
        /// <summary>
        /// 服务端ID
        /// </summary>
        public string SenderID { private set; get; }
        /// <summary>
        /// 客户端标识
        /// </summary>
        public string ClientID { private set; get; }
        /// <summary>
        /// 客户端IP
        /// </summary>
        public string IP { private set; get; }
        /// <summary>
        /// 客户端端口
        /// </summary>
        public int Port { private set; get; }
        /// <summary>
        /// 命令回调用
        /// </summary>
        public Action<int, IMessageClient, string, string, string> CommandCallBack { set; get; }

        public MessageClient(
            string serverID,
            string clientID,
            string ip,
            int port,
            MessageController c,
            AbstractTcpSocketClientHandler handler)
        {
            controller = c;
            SenderID = serverID;
            ClientID = clientID;
            IP = ip;
            Port = port;
            clientHandler = handler;
        }

        /// <summary>
        /// 发送数据
        /// </summary>
        /// <param name="type"></param>
        /// <param name="text"></param>
        /// <param name="waitRespond"></param>
        /// <returns></returns>
        private CommandResult SendData(MessageType type, string text, int tryCount = 1, int waitRespond = 0, int waitResult = 0)
        {
            if (string.IsNullOrEmpty(IP) || Port < 1)
                return new CommandResult().SetError("IP或者端口错误");

            var msgID = Guid.NewGuid().ToString();
            //创建响应序列
            using (var respond = controller.CreateQueue(msgID, type))
            {
                var command = respond.WaitRespond(tryCount, () =>
                {
                    return Send(msgID, type, text);
                }, waitRespond, waitResult);

                if (command.Result != CommandResultType.Ok && command.Result != CommandResultType.Failed)
                    Common.Log.LogHelper.WriteWarnLog($"{IP}\r\n{command.Result}\r\n{command.Message}");

                return command;
            }
        }

        private bool Send(string msgID, MessageType type, string text)
        {

            var message = new MessageData()
            {
                ClientID = SenderID,
                IPAddr = IP,
                MessageID = msgID,
                MessageType = type,
                MessageText = text,
                MessageTime = DateTime.Now
            };
            
            var data = new JsonMessage(message);

            try
            {
                clientHandler.SendAsync(data);
            }
            catch (Exception ex)
            {
                controller.RefreshCommand(msgID, new CommandResult().SetException(ex).ToJsonString());
                controller.SetTimeouted(msgID);

                Incht.Common.Log.LogHelper.WriteLog($"Incht.MeasurementSystem.Instruments.ShareScheduler.Communication\r\n{text}", ex);
            }

            return true;
        }

        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public CommandResult SendMessage(string message)
        {
            return SendData(MessageType.Message, message, 1, respondTime);
        }

        /// <summary>
        /// 发送命令
        /// </summary>
        /// <param name="command"></param>
        /// <param name="param"></param>
        /// <param name="tryCount"></param>
        /// <param name="waitResult"></param>
        /// <returns></returns>
        public CommandResult SendCommand<T>(string command, T param, int tryCount = 1, int waitResult = 0) where T : class, new()
        {
            command = new CommandData<T>()
            {
                Command = command,
                Param = param
            }.ToJsonString();
            return SendData(MessageType.Command, command, tryCount, respondTime, waitResult);
        }

        /// <summary>
        /// 异步查询信息
        /// </summary>
        /// <param name="command"></param>
        /// <param name="param"></param>
        /// <param name="callback"></param>
        /// <param name="tryCount"></param>
        /// <param name="waitResult"></param>
        public void QueryCommand<T>(string command, T param, Action<CommandResult> callback, int tryCount, int waitResult) where T : class, new()
        {
            new System.Threading.Tasks.Task(() =>
            {
                var result = SendCommand(command, param, tryCount, waitResult);
                callback(result);
            }).Start();
        }

        /// <summary>
        /// 响应消息
        /// </summary>
        /// <param name="msgID"></param>
        /// <returns></returns>
        public bool RespondCommand(string msgID)
        {
            return Send(msgID, MessageType.Status, "");
        }

        /// <summary>
        /// 响应反馈
        /// </summary>
        /// <param name="msgID"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public bool CommandReturn(string msgID, CommandResult result)
        {
            if (string.IsNullOrEmpty(IP) || Port < 1)
                return false;

            var text = result.ToJsonString();
            using (var respond = controller.CreateQueue(msgID, MessageType.Result))
            {
                var command = respond.WaitRespond(1, () =>
                {
                    return Send(msgID, MessageType.Result, text);
                }, respondTime, 0);
                if (command.Result != CommandResultType.Ok && command.Result != CommandResultType.Failed)
                    Common.Log.LogHelper.WriteDebugLog($"CommandReturn\r\n{command.Result}\r\n{command.Message}");
                return command.Result == CommandResultType.Ok;
            }
        }

        /// <summary>
        /// 检查客户端是否在线
        /// </summary>
        /// <returns></returns>
        public bool IsOnLine()
        {
            return SendCommand("IsConnect?", new Dictionary<string, object>(), 1).Result == CommandResultType.Ok;
        }
    }
}
