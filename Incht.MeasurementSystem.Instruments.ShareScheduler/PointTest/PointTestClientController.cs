using Incht.Common.Extensions;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Command;
using Incht.MeasurementSystem.Instruments.ShareScheduler.PointTest.Commands;
using Incht.MeasurementSystem.Instruments.ShareScheduler.PointTest.Commands.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.PointTest
{
    /// <summary>
    /// 客户端控制器
    /// </summary>
    public class PointTestClientController : IClientController, IDisposable
    {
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
        public bool IsConnected { private set; get; } = false;

        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrorString { private set; get; } = "";

        public string ServerID { private set; get; } = "Not defined PointTest Client";

        /// <summary>
        /// 指令客户端
        /// </summary>
        public ICommandClient Client { private set; get; }

        /// <summary>
        /// 提示消息
        /// </summary>
        private Action<string> messageCallBack;

        private readonly object locker = new object();

        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="c"></param>
        public PointTestClientController() : base()
        {
        }


        public bool SetCommandClient(ICommandClient client)
        {
            Client = client;
            Client.CommandHandler.Register<ClientCommands>(this);
            ServerID = "PointTestShareServer_v1.0.0.0";
            return true;
        }

        public bool Connect()
        {
            IsConnected = true;
            return true;
        }

        public bool Disconnect()
        {
            IsConnected = false;
            return true;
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
        /// 开始测试
        /// </summary>
        /// <param name="id"></param>
        /// <param name="wl"></param>
        /// <returns></returns>
        public bool StartTest(int id, double wl, double rate)
        {
            if (!Client.IsConnected)
            {
                messageCallBack?.Invoke("服务器已经断开连接");
                ErrorString = "服务器未连接";
                return false;
            }
            lock (locker)
            {
                var result = Client.ExecuteCommand(new ServerSetAddQueue() { RouterID = id, Wavelength = wl, PDLRate = rate });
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
            var result = Client.ExecuteCommand(new ServerSetRemoveQueue() { QueueID = queueID });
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

        }

    }
}
