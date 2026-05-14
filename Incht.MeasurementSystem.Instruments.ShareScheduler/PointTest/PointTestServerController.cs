using Incht.Common.Extensions;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Command;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Server;
using Incht.MeasurementSystem.Instruments.ShareScheduler.PointTest.Commands;
using Incht.MeasurementSystem.Instruments.ShareScheduler.PointTest.Commands.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.PointTest
{
    /// <summary>
    /// 服务控制器
    /// </summary>
    public class PointTestServerController : IServerController, IDisposable
    {
        /// <summary>
        /// 队列信息
        /// </summary>
        private class QueueInfo
        {
            /// <summary>
            /// 队列ID
            /// </summary>
            public Guid QueueID { set; get; }

            /// <summary>
            /// 客户端ID
            /// </summary>
            public Guid ClientID { set; get; }

            /// <summary>
            /// 光开关ID
            /// </summary>
            public int RouterID { set; get; }

            /// <summary>
            /// 波长
            /// </summary>
            public double Wavelength { set; get; }

            /// <summary>
            /// 状态
            /// </summary>
            public QueueStatus Status { set; get; }

            /// <summary>
            /// PDL速度
            /// </summary>
            public double PDLRate { set; get; }

            /// <summary>
            /// 消息
            /// </summary>
            public string Message { set; get; }
        }


        /// <summary>
        /// 服务器ID
        /// </summary>
        public string ServerID { private set; get; } = "Not defined PointTest Server";
        /// <summary>
        /// 消息回调
        /// </summary>
        private Action<string> messageCallBack;
        /// <summary>
        /// 状态回调
        /// </summary>
        private Action<string> statusCallBack;


        /// <summary>
        /// 光源集合
        /// </summary>
        private readonly Dictionary<int, IOpticalSource> opticalSources;

        /// <summary>
        /// 光开关集合
        /// </summary>
        private readonly Dictionary<int, IRouter> routers;
        /// <summary>
        /// 偏振控制器集合
        /// </summary>
        private readonly Dictionary<int, IPolarizationController> pdls;

        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrorString { protected set; get; } = "";
        /// <summary>
        /// 是否启动
        /// </summary>
        public bool IsStarted { protected set; get; } = false;


        /// <summary>
        /// 队列
        /// </summary>
        private readonly List<QueueInfo> queueInfos;

        /// <summary>
        /// 锁
        /// </summary>
        private readonly object locker = new object();

        /// <summary>
        /// 队列处理任务
        /// </summary>
        private Task task;

        /// <summary>
        /// 当前队列ID
        /// </summary>
        private Guid CurrentQueueID = Guid.Empty;

        /// <summary>
        /// 持续测试时间
        /// </summary>
        public double DurationTest { set; get; } = 2D;


        /// <summary>
        /// 指令服务器
        /// </summary>
        public ICommandServer Server { private set; get; }

        /// <summary>
        /// 任务工厂
        /// </summary>
        private readonly TaskFactory taskFactory = new TaskFactory();

        /// <summary>
        /// 构造
        /// </summary>
        public PointTestServerController()
        {
            opticalSources = new Dictionary<int, IOpticalSource>();
            routers = new Dictionary<int, IRouter>();
            pdls = new Dictionary<int, IPolarizationController>();
            queueInfos = new List<QueueInfo>();
            ErrorString = "";
        }

        public bool SetCommandServer(ICommandServer server)
        {
            Server = server;
            Server.CommandHandler.Register<ServerCommands>(this);
            ServerID = "PointTestShareServer_v1.0.0.0";
            return true;
        }

        /// <summary>
        /// 注册界面反馈
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="status"></param>
        public void RegisterCallback(Action<string> msg, Action<string> status)
        {
            messageCallBack = msg;
            statusCallBack = status;
        }

        /// <summary>
        /// 连接仪器
        /// </summary>
        /// <param name="port"></param>
        /// <returns></returns>
        public bool Connect()
        {
            if (opticalSources.Count < 1 ||
                routers.Count < 1)
            {
                ErrorString = "请先设置硬件";
                return false;
            }
            foreach (var source in opticalSources.Values)
            {
                if (source != null && !source.IsConnected)
                {
                    if (!source.Connect())
                    {
                        ErrorString = source.ErrorString;
                        return false;
                    }
                }
            }

            foreach (var router in routers.Values)
            {
                if (router != null && !router.IsConnected)
                {
                    if (!router.Connect())
                    {
                        ErrorString = router.ErrorString;
                        return false;
                    }
                }
            }

            foreach (var pdl in pdls.Values)
            {
                if (pdl != null && !pdl.IsConnected)
                {
                    if (!pdl.Connect())
                    {
                        ErrorString = pdl.ErrorString;
                        return false;
                    }
                }
            }

            IsStarted = true;

            task = taskFactory.StartNew(ProcessHandling);
            return true;
        }

        /// <summary>
        /// 停止服务
        /// </summary>
        /// <returns></returns>
        public bool Disconnect()
        {
            if (IsStarted)
                IsStarted = false;
            else
                DisconnectInstrument();
            return true;
        }

        private bool DisconnectInstrument()
        {
            foreach (var source in opticalSources.Values)
            {
                if (source != null && source.IsConnected)
                    source.Disconnect();
            }

            foreach (var router in routers.Values)
            {
                if (router != null && router.IsConnected)
                    router.Disconnect();
            }

            foreach (var pdl in pdls.Values)
            {
                if (pdl != null && pdl.IsConnected)
                {
                    pdl.Disconnect();
                }
            }
            return true;
        }


        /// <summary>
        /// 注册光源及PDL(无功率计)
        /// </summary>
        /// <param name="source"></param>
        /// <param name="pdl"></param>
        /// <returns></returns>
        public bool Register(IOpticalSource source, IRouter router, IPolarizationController pdl)
        {
            opticalSources.Clear();
            routers.Clear();
            pdls.Clear();

            if (source != null)
                opticalSources.Add(0, source);

            if (router != null)
                routers.Add(0, router);

            if (pdl != null)
                pdls.Add(0, pdl);

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="clientID"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        private QueueStatus SendResult(Guid clientID, ClientResultQueue result)
        {
            var client = Server.GetClient(clientID);
            if (client == null)
                return QueueStatus.Closed;
            var r = Server.CommandHandler.ExecuteCommand(client, result);
            if (r.Result != CommandResultType.Ok)
                return QueueStatus.Error;

            return (QueueStatus)r.Data.CastTo(-1);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="wavelength"></param>
        /// <param name="routerID"></param>
        /// <param name="pdlRate"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        private bool SetTestStatus(double wavelength, int routerID, double pdlRate, out string message)
        {
            message = "";
            if (pdlRate > 0)
            {
                foreach (var pdl in pdls.Values)
                {
                    if (lastRate != pdlRate)
                    {
                        if (pdlStatus)
                            pdl.SetAuto(false);
                        pdl.SetRate(pdlRate);
                    }
                    var status = false;
                    for (int i = 0; i < 10; i++)
                    {
                        if (!pdl.IsConnected && !pdl.Connect())
                            messageCallBack?.Invoke($"偏振控制器断开连接重新连接失败,{pdl.ErrorString}");

                        if (pdl.SetAuto(true))
                        {
                            if (!pdl.GetAuto(out status) || !status)
                            {
                                messageCallBack?.Invoke($"启动偏振发送成功，但检查到启动,{pdl.ErrorString}");
                                continue;
                            }

                            break;
                        }
                        else
                        {
                            messageCallBack?.Invoke($"启动偏振控制器失败,{pdl.ErrorString}");
                            Common.Log.LogHelper.WriteDebugLog(pdl.ErrorString);
                        }
                    }
                }
                messageCallBack?.Invoke($"启动偏振控制器,速度{pdlRate}");

                lastRate = pdlRate;
                pdlStatus = true;
            }
            else
            {
                foreach (var pdl in pdls.Values)
                {
                    pdl.SetAuto(false);
                    for (int i = 0; i < 4; i++)
                    {
                        pdl.SetPosition(i, 0);
                    }
                }
                pdlStatus = false;
            }


            foreach (var router in routers.Values)
            {
                if (!router.SetRouter(1, routerID))
                {
                    message = $"切换到工位{routerID}失败,{router.ErrorString}";
                    return false;
                }
            }
            foreach (var source in opticalSources.Values)
            {
                if (!source.SetWaveLength(wavelength))
                {
                    message = $"切换波长{wavelength}失败,{source.ErrorString}";
                    return false;
                }
            }
            return true;
        }

        private double lastRate = -2D;
        private bool pdlStatus = false;

        /// <summary>
        /// 
        /// </summary>
        private void ProcessHandling()
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();

            var info = default(QueueInfo);
            while (IsStarted)
            {
                if (CurrentQueueID != Guid.Empty)
                {
                    if (sw.Elapsed.Seconds > 10)
                    {
                        lock (locker)
                        {
                            info = queueInfos.FirstOrDefault(q => q.QueueID == CurrentQueueID);
                        }

                        if (info == null)
                        {
                            CurrentQueueID = Guid.Empty;
                            continue;
                        }
                        
                        var r = SendResult(info.ClientID, GetResultQueue(info));
                        if (r != QueueStatus.Running)
                        {
                            lock (locker)
                            {
                                queueInfos.Remove(info);
                            }
                            CurrentQueueID = Guid.Empty;
                        }

                        sw.Restart();
                    }
                    System.Threading.Thread.Sleep(10);
                    continue;
                }
                if (!GetQueueInfo(out info))
                {
                    if (pdlStatus && sw.Elapsed.Seconds > DurationTest)
                    {
                        foreach (var pdl in pdls.Values)
                        {
                            pdl.SetAuto(false);
                        }
                        pdlStatus = false;
                        messageCallBack?.Invoke("停止偏振控制器");
                    }
                    System.Threading.Thread.Sleep(10);
                    continue;
                }
                lock (locker)
                {
                    info = queueInfos.FirstOrDefault(q => q.Status == QueueStatus.InQueue);
                    if (info == null)
                    {
                        queueInfos.Clear();
                        System.Threading.Thread.Sleep(10);
                        continue;
                    }
                }
                var message = "";
                if (!SetTestStatus(info.Wavelength, info.RouterID, info.PDLRate, out message))
                {
                    info.Status = QueueStatus.Error;
                    info.Message = message;
                    lock (locker)
                    {
                        queueInfos.Remove(info);
                    }
                    messageCallBack?.Invoke(message);
                    statusCallBack?.Invoke("错误");
                }
                else
                {
                    info.Status = QueueStatus.Running;
                    info.Message = "执行中";
                    CurrentQueueID = info.QueueID;
                    var s = info.PDLRate > 0 ? info.PDLRate.ToString() : "不启用";
                    statusCallBack?.Invoke($" 工位：{info.RouterID}, 波长：{info.Wavelength}, 偏振：{s}");
                }
                if (info != null)
                    SendResult(info.ClientID, GetResultQueue(info));

                sw.Restart();
            }
            lock (locker)
            {
                queueInfos.Clear();
            }
            DisconnectInstrument();
        }

        private bool GetQueueInfo(out QueueInfo info)
        {
            lock (locker)
            {
                if (queueInfos.Count < 1)
                {
                    info = null;
                    return false;
                }
                info = queueInfos.FirstOrDefault(q => q.Status == QueueStatus.InQueue);
            }
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        private ClientResultQueue GetResultQueue(QueueInfo info)
        {
            return new ClientResultQueue()
            {
                QueueID = info.QueueID,
                RountID = info.RouterID,
                Wavelength = info.Wavelength,
                Status = info.Status,
                Message = info.Message
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="clientID"></param>
        /// <param name="routerID"></param>
        /// <param name="wavelength"></param>
        /// <returns></returns>
        internal ClientResultQueue AddQueue(Guid clientID, int routerID, double wavelength, double pdlRate)
        {
            var info = default(QueueInfo);
            lock (locker)
            {
                info = queueInfos.FirstOrDefault(q => q.Wavelength == wavelength && q.RouterID == routerID);
                if (info == null)
                {
                    info = new QueueInfo()
                    {
                        QueueID = Guid.NewGuid(),
                        ClientID = clientID,
                        RouterID = routerID,
                        Wavelength = wavelength,
                        PDLRate = pdlRate,
                        Status = QueueStatus.InQueue,
                        Message = "队列中"
                    };
                    queueInfos.RemoveAll(q => q.ClientID == clientID);
                    queueInfos.Add(info);
                }
            }
            messageCallBack?.Invoke($"添加 客户端{routerID}，波长{wavelength} 队列");
            return GetResultQueue(info);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="clientID"></param>
        /// <param name="queueID"></param>
        internal void RemoveQueue(Guid clientID, Guid queueID)
        {
            var info = default(QueueInfo);
            lock (locker)
            {
                if (queueID == Guid.Empty)
                {
                    queueInfos.RemoveAll(q => q.ClientID == clientID);
                    return;
                }
                info = queueInfos.FirstOrDefault(q => q.ClientID == clientID && q.QueueID == queueID);
                if (info == null)
                    return;

                queueInfos.Remove(info);
                if (CurrentQueueID == queueID)
                    CurrentQueueID = Guid.Empty;
            }
            messageCallBack?.Invoke($"移除 客户端{info.RouterID}，波长{info.Wavelength} 队列");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="clientID"></param>
        /// <param name="queueID"></param>
        /// <returns></returns>
        internal ClientResultQueue GetQueue(Guid clientID, Guid queueID)
        {
            lock (locker)
            {
                var info = queueInfos.FirstOrDefault(q => q.QueueID == queueID);
                if (info != null)
                    return GetResultQueue(info);
            }

            return new ClientResultQueue()
            {
                QueueID = queueID,
                RountID = 0,
                Wavelength = 0D,
                Status = QueueStatus.Closed,
                Message = "已经完成"
            };
        }

        /// <summary>
        /// 
        /// </summary>
        public void Dispose()
        {
            Disconnect();
        }

    }
}
