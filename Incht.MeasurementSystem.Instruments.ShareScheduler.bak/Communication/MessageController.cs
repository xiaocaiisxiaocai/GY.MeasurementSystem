using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication
{
    class MessageController
    {
        public class QueueData
        {
            public int RespondType { set; get; }
            public CommandResult CommandResult { set; get; }
        }
        public class MessageQueue : IDisposable
        {
            private readonly string msgID;
            private readonly MessageType msgType;
            private readonly QueueData queueData;
            private readonly MessageController controller;
            public MessageQueue(MessageController c, QueueData data, string id, MessageType type)
            {
                controller = c;
                queueData = data;
                msgID = id;
                msgType = type;
            }

            /// <summary>
            /// 等待成功信息答复
            /// </summary>
            /// <param name="tryCount"></param>
            /// <param name="sendAction"></param>
            /// <param name="waitResponed"></param>
            /// <param name="waitResult"></param>
            /// <returns></returns>
            public CommandResult WaitRespond(int tryCount, Func<bool> sendAction, int waitResponed, int waitResult)
            {
                if (MessageType.Status == msgType || waitResponed < 1)
                    return new CommandResult().SetSuccess("已经发送");

                //if (!TryAction(sendAction, IsResponded, waitResponed, tryCount))
                //    return new CommandResult().SetTimeout(queueData.CommandResult != null ? queueData.CommandResult.Message : "对方未响应");
                if (!TryAction(sendAction, ()=> { return true; }, waitResponed, tryCount))
                    return new CommandResult().SetTimeout(queueData.CommandResult != null ? queueData.CommandResult.Message : "对方未响应");
                
                queueData.RespondType = 1;
                if (MessageType.Command != msgType || waitResult < 1)
                {
                    if (queueData.RespondType < 0)
                    {
                        return new CommandResult().SetTimeout(queueData.CommandResult != null ? queueData.CommandResult.Message : "对方未响应");
                    }
                    return new CommandResult().SetSuccess("发送成功");
                }

                if (!TryAction(null, IsResulted, waitResult, tryCount))
                    return new CommandResult().SetTimeout("对方反馈命令回应超时");

                return queueData.CommandResult;
            }

            private bool IsResponded()
            {
                return queueData.RespondType != 0;
            }

            private bool IsResulted()
            {
                return queueData.CommandResult != null;
            }

            private bool TryAction(Func<bool> action, Func<bool> isComplete, int timeOut, int count)
            {
                var tryCount = 0;
                var sw = System.Diagnostics.Stopwatch.StartNew();
                var doAction = new Func<bool>(() =>
                {
                    sw.Restart();
                    while (!isComplete())
                    {
                        if (sw.ElapsedMilliseconds > timeOut)
                        {
                            return false;
                        }
                        System.Threading.Thread.Sleep(1);
                    }
                    return true;
                });
                while (tryCount < count)
                {
                    if (action == null && doAction())
                        return true;
                    if (action != null && action.Invoke() && doAction())
                        return true;
                    tryCount++;
                    System.Threading.Thread.Sleep(1);
                }
                return false;
            }

            public void Dispose()
            {
                controller.RemoveMessageQueue(msgID);
            }
        }



        private readonly IDictionary<string, QueueData> queueRespond;
        public MessageController()
        {
            queueRespond = new ConcurrentDictionary<string, QueueData>();
        }

        public MessageQueue CreateQueue(string msgID, MessageType msgType)
        {
            var queueData = new QueueData() { RespondType = 0, CommandResult = default(CommandResult) };
            queueRespond[msgID] = queueData;
            return new MessageQueue(this, queueData, msgID, msgType);
        }

        private void RemoveMessageQueue(string msgID)
        {
            queueRespond.Remove(msgID);
        }

        /// <summary>
        /// 接受到消息反馈
        /// </summary>
        /// <param name="msgID"></param>
        public void SetResponded(string msgID)
        {
            var queueData = default(QueueData);
            if(queueRespond.TryGetValue(msgID, out queueData))
                queueData.RespondType = 1;
        }

        /// <summary>
        /// 超时
        /// </summary>
        /// <param name="msgID"></param>
        public void SetTimeouted(string msgID)
        {
            var queueData = default(QueueData);
            if (queueRespond.TryGetValue(msgID, out queueData))
                queueData.RespondType = -1;
        }

        /// <summary>
        /// 刷新
        /// </summary>
        /// <param name="msgID"></param>
        /// <param name="msgText"></param>
        public void RefreshCommand(string msgID, string msgText)
        {
            var queueData = default(QueueData);
            if (queueRespond.TryGetValue(msgID, out queueData))
                queueData.CommandResult = CommandResult.Deserialize(msgText);
        }
    }


   
}
