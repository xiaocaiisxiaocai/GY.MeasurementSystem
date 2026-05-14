using Incht.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Message
{
    class CommandMessage : AbstractMessage
    {
        /// <summary>
        /// 构造消息对象
        /// </summary>
        public CommandMessage()
            : base()
        {
        }

        /// <summary>
        /// 构造消息对象
        /// </summary>
        /// <param name="data"></param>
        public CommandMessage(CommandMessageData data)
            : base()
        {
            byte[] bytes = Encoding.Unicode.GetBytes(data.MessageText);
            byte[] newBytes = GZipHelper.Compress(bytes);
            header = new BasicHeader(data.ClientID, data.MessageID, (byte)data.MessageType, newBytes);
            body = newBytes;
        }

        /// <summary>
        /// 获取消息数据
        /// </summary>
        /// <returns></returns>
        public CommandMessageData GetMessage()
        {
            var data = new CommandMessageData();
            data.ClientID = header.ClientUID;
            data.MessageID = header.MessageUID;
            data.MessageType =(MessageType)header.MessageType;
            var buffer = this.GetBuffer();
            var newBytes = GZipHelper.Decompress(buffer);
            var json = Encoding.Unicode.GetString(newBytes, 0, newBytes.Length).Trim('\0');
            //#if DEBUG
            // Incht.Common.Log.LogHelper.WriteDebugLog(json);
            //#endif
            data.MessageText = json;
           return data;
        }

        /// <summary>
        /// 返回一个空头实例
        /// </summary>
        /// <returns>The BasicHeader instance</returns>
        protected override IMessageHeader GetMessageHeaderInstance()
        {
            return new BasicHeader();
        }

    }
}
