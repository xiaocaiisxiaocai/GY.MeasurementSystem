using Incht.Common.Extensions;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Message;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Command
{
    class CommandController
    {
        /// <summary>
        /// 队列数据
        /// </summary>
        public class QueueData
        {
            /// <summary>
            /// 响应类型
            /// </summary>
            public int RespondType { set; get; }
            /// <summary>
            /// 回复指令
            /// </summary>
            public CommandResult CommandResult { set; get; }
        }

        public class CommandQueue : IDisposable
        {
            /// <summary>
            /// 消息ID
            /// </summary>
            private readonly Guid msgID;
            /// <summary>
            /// 消息类型
            /// </summary>
            private readonly MessageType msgType;
            /// <summary>
            /// 队列数据
            /// </summary>
            private readonly QueueData queueData;
            /// <summary>
            /// 指令控制器
            /// </summary>
            private readonly CommandController controller;

            /// <summary>
            /// 构造
            /// </summary>
            /// <param name="c"></param>
            /// <param name="data"></param>
            /// <param name="id"></param>
            /// <param name="type"></param>
            public CommandQueue(CommandController c, QueueData data, Guid id, MessageType type)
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
                if (MessageType.Status == msgType)
                    return new CommandResult().SetSuccess("已经发送");

    
                if (!sendAction.TryExecute(waitResponed, tryCount))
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

                var sw = System.Diagnostics.Stopwatch.StartNew();
                while (!IsResulted())
                {
                    if(sw.ElapsedMilliseconds > waitResult)
                        return new CommandResult().SetTimeout($"对方反馈命令回应超时,{sw.ElapsedMilliseconds}");
                }
               

                return queueData.CommandResult;
            }

            /// <summary>
            /// 是否已接受
            /// </summary>
            /// <returns></returns>
            private bool IsResponded()
            {
                return queueData.RespondType != 0;
            }

            /// <summary>
            /// 是否已经反馈
            /// </summary>
            /// <returns></returns>
            private bool IsResulted()
            {
                return queueData.CommandResult != null;
            }

            public void Dispose()
            {
                controller.RemoveMessageQueue(msgID);
            }
        }

        /// <summary>
        /// 响应队列
        /// </summary>
        private readonly IDictionary<Guid, QueueData> queueRespond;

        /// <summary>
        /// 构造
        /// </summary>
        public CommandController()
        {
            queueRespond = new ConcurrentDictionary<Guid, QueueData>();
        }

        /// <summary>
        /// 创建队列
        /// </summary>
        /// <param name="msgID"></param>
        /// <param name="msgType"></param>
        /// <returns></returns>
        public CommandQueue CreateQueue(Guid msgID, MessageType msgType)
        {
            var queueData = new QueueData() { RespondType = 0, CommandResult = default(CommandResult) };
            queueRespond[msgID] = queueData;
            return new CommandQueue(this, queueData, msgID, msgType);
        }

        /// <summary>
        /// 移除队列
        /// </summary>
        /// <param name="msgID"></param>
        private void RemoveMessageQueue(Guid msgID)
        {
            queueRespond.Remove(msgID);
        }

        /// <summary>
        /// 接受到消息反馈
        /// </summary>
        /// <param name="msgID"></param>
        public void SetResponded(Guid msgID)
        {
            var queueData = default(QueueData);
            if (queueRespond.TryGetValue(msgID, out queueData))
                queueData.RespondType = 1;
        }

        /// <summary>
        /// 超时
        /// </summary>
        /// <param name="msgID"></param>
        public void SetTimeouted(Guid msgID)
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
        public void RefreshCommand(Guid msgID, string msgText)
        {
            var queueData = default(QueueData);
            if (queueRespond.TryGetValue(msgID, out queueData))
                queueData.CommandResult = CommandResult.Deserialize(msgText);
        }
    }



}
