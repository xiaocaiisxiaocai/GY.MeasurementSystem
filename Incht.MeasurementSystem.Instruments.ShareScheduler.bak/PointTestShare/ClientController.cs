using Incht.Common.Extensions;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.NetworkTCP;
using Incht.MeasurementSystem.Instruments.ShareScheduler.PointTestShare.Commands;
using Incht.MeasurementSystem.Instruments.ShareScheduler.PointTestShare.Commands.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.PointTestShare
{
    public class ClientController : IDisposable
    {
        private AppClient client { set; get; }

        /// <summary>
        /// 当前队列ID
        /// </summary>
        private Guid CurrQueueID = Guid.Empty;

        /// <summary>
        /// 当前状态
        /// </summary>
        private QueueStatus CurrStatus = QueueStatus.Closed;

        /// <summary>
        /// 是否连接
        /// </summary>
        public bool IsConnect { private set; get; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrorString { private set; get; }

        /// <summary>
        /// 提示消息
        /// </summary>
        private Action<string> messageCallBack;

        private readonly object locker = new object();

        public ClientController(string id)
        {
            client = new AppClient(id);
            client.CommandHandler.Register<ClientCommands>(this);
            ErrorString = "";
        }

        /// <summary>
        /// 注册提示消息
        /// </summary>
        /// <param name="msg"></param>
        public void RegisterCallback(Action<string> msg)
        {
            messageCallBack = msg;
        }

        /// <summary>
        /// 连接到服务器
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="port"></param>
        /// <returns></returns>
        public bool Connect(string ip, int port)
        {
            var result = client.Connect(ip, port);
            if (result.Result != CommandResultType.Ok)
            {
                ErrorString = result.Message;
                return false;
            }
            IsConnect = true;
            return true;
        }

        /// <summary>
        /// 断开连接
        /// </summary>
        /// <returns></returns>
        public bool DisConnect()
        {
            CurrQueueID = Guid.Empty;
            CurrStatus = QueueStatus.Closed;

            if (client.IsConnect)
            {
                StopTestQueue(Guid.Empty);
                var result = client.DisConnect();
                return result.Result == CommandResultType.Ok;
            }
            IsConnect = false;
            return true;
        }

        /// <summary>
        /// 开始测试
        /// </summary>
        /// <param name="id"></param>
        /// <param name="wl"></param>
        /// <returns></returns>
        public bool StartTest(int id, double wl, double rate)
        {
            if (!client.IsConnect)
            {
                ErrorString = "未连接";
                return false;
            }
            lock (locker)
            {
                var result = client.ExecuteCommand(new ServerSetAddQueue() { RouterID = id, Wavelength = wl, PDLRate = rate });
                if (result.Result != CommandResultType.Ok)
                {
                    messageCallBack?.Invoke($"{result.Message}");
                    ErrorString = result.Message;
                    return false;
                }
                var data = result.Data.FromJsonString<ClientResultQueue>();
                if (data == null)
                {
                    ErrorString = "服务器返回数据错误";
                    return false;
                }
                if (data.Status == QueueStatus.Error)
                {
                    ErrorString = data.Message;
                    return false;
                }
                CurrQueueID = data.QueueID;
                CurrStatus = data.Status;
                ErrorString = data.Message;
                messageCallBack?.Invoke($"进程 {CurrQueueID} 待命测试");
            }
           
            return true;
        }

        /// <summary>
        /// 获取测试状态
        /// </summary>
        /// <param name="queueID"></param>
        /// <returns></returns>
        internal QueueStatus GetQueueStatus(Guid queueID)
        {
            lock (locker)
            {
                if (CurrQueueID != queueID)
                    return QueueStatus.Closed;
                if (CurrStatus == QueueStatus.Error)
                    return CurrStatus;
                return QueueStatus.Running;
            }
        }

        /// <summary>
        /// 设置队列状态
        /// </summary>
        /// <param name="queueID"></param>
        /// <param name="status"></param>
        /// <param name="message"></param>
        internal void SetQueueStatus(Guid queueID, QueueStatus status, string message)
        {
            lock (locker)
            {
                if (CurrQueueID == Guid.Empty)
                {
                    CurrQueueID = queueID;
                }
                if (CurrQueueID != queueID)
                {
                    messageCallBack?.Invoke($"进程 {queueID} 状态变更错误，当前进程为{CurrQueueID}");
                    return;
                }

                messageCallBack?.Invoke($"进程 {queueID} 状态 {status.ToString()}, {message}");
                CurrStatus = status;
                ErrorString = message;
            }
        }

        /// <summary>
        /// 设置测试队列
        /// </summary>
        /// <param name="queueID"></param>
        /// <returns></returns>
        private bool StopTestQueue(Guid queueID)
        {
            messageCallBack?.Invoke($"进程 {queueID} 停止测试");
            var result = client.ExecuteCommand(new ServerSetRemoveQueue() { QueueID = queueID });
            return result.Result == CommandResultType.Ok;
        }

        /// <summary>
        /// 测试状态
        /// </summary>
        /// <returns></returns>
        public QueueStatus GetTestStatus()
        {
            if (CurrQueueID == Guid.Empty)
                return QueueStatus.Closed;

            return CurrStatus;
        }

        /// <summary>
        /// 停止测试
        /// </summary>
        /// <returns></returns>
        public bool StopTest()
        {
            lock (locker)
            {
                if (CurrQueueID == Guid.Empty)
                    return true;

                StopTestQueue(CurrQueueID);
                CurrQueueID = Guid.Empty;
                CurrStatus = QueueStatus.Closed;
                ErrorString = "停止测试";
            }
            return true;
        }


        /// <summary>
        /// 析构
        /// </summary>
        public void Dispose()
        {
            if(client.IsConnect)
                client.DisConnect();
        }
    }
}
