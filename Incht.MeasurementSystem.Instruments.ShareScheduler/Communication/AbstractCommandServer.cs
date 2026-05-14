using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Command;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Message;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Server;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.SocketHandler;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication
{
    public abstract class AbstractCommandServer : ICommandServer
    {
        /// <summary>
        /// 服务器ID
        /// </summary>
        public string ServerID { protected set; get; } = Guid.Empty.ToString();

        /// <summary>
        /// 是否正在运行
        /// </summary>
        public bool IsRunning { private set; get; } = false;

        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrorString { protected set; get; } = "";

        /// <summary>
        /// 任务工厂
        /// </summary>
        //protected readonly TaskFactory taskFactory;

        /// <summary>
        /// 命令调用器
        /// </summary>
        public CommandHandler CommandHandler { protected set; get; }

        /// <summary>
        /// 命令回调用
        /// </summary>
        public Action<ClientInfo, CommandData<Dictionary<string, object>>, CommandResult, bool, string> CommandCallBack;

        /// <summary>
        /// 通讯服务器
        /// </summary>
        protected BasicSocketServer Server { private set; get; }

        /// <summary>
        /// 构造
        /// </summary>
        public AbstractCommandServer()
        {
            //taskFactory = new TaskFactory();
            CommandHandler = new CommandHandler();
            CommandHandler.RegisterCommand("connect", (client, param) =>
            {
                object obj;
                if (param.TryGetValue("ClientName", out obj))
                    client.ClientName = obj.ToString();

                if (!param.TryGetValue("ServerID", out obj) || obj.ToString() != ServerID)
                {
                    return new CommandResult().SetUnauthorized("客户端版本与服务器不符");
                }
                return new CommandResult().SetSuccess("succeed");
            });
        }

        /// <summary>
        /// 开始
        /// </summary>
        /// <param name="port"></param>
        /// <returns></returns>
        public virtual bool Start(int port)
        {
            if (Server != null)
            {
                Server.Shutdown();
                Server = null;
            }
            try
            {
                Server = new BasicSocketServer();

                Server.ReceiveMessageEvent += new ReceiveMessageDelegate(server_ReceiveMessageEvent);
                Server.ConnectionEvent += new SocketConnectionDelegate(server_ConnectionEvent);
                Server.CloseConnectionEvent += new SocketConnectionDelegate(server_CloseConnectionEvent);

                Server.Init(new IPEndPoint(IPAddress.Any, port));
                Server.StartUp();
                IsRunning = true;
            }
            catch(Exception ex)
            {
                ErrorString = ex.Message;
                return false;
            }
           
           
            return true;
        }

        /// <summary>
        /// 停止
        /// </summary>
        /// <returns></returns>
        public virtual bool Stop()
        {
            if (Server != null)
            {
                Server.Shutdown();
                Server = null;
            }
            IsRunning = false;
            return true;
        }


        /// <summary>
        /// 获取客户端
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ClientInfo GetClient(Guid id)
        {
            if (Server == null)
                return null;

            return Server[id];
        }


        /// <summary>
        /// 连接事件
        /// </summary>
        /// <param name="handler"></param>
        private void server_CloseConnectionEvent(AbstractTcpSocketClientHandler handler)
        {

        }

        /// <summary>
        /// 断开事件
        /// </summary>
        /// <param name="handler"></param>
        private void server_ConnectionEvent(AbstractTcpSocketClientHandler handler)
        {

        }
        
        /// <summary>
        /// 接受消息事件
        /// </summary>
        /// <param name="handler"></param>
        /// <param name="message"></param>
        private void server_ReceiveMessageEvent(AbstractTcpSocketClientHandler handler, AbstractMessage message)
        {
            //taskFactory.StartNew(() =>
            //{
                var receivedMessage = message as CommandMessage;
                if (receivedMessage == null)
                    return;
                var messageObj = receivedMessage.GetMessage();

                if (messageObj == null)
                    return;

                var client = Server[handler];
                if (client == null)
                    return;

                CommandHandler.ProcessingCommand(client, messageObj, CommandCallBack);            
            //});
        }

    }
}
