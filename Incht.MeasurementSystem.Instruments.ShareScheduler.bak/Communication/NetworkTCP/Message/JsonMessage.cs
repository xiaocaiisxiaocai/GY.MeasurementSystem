using Incht.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.NetworkTCP.Message
{
    class JsonMessage : AbstractMessage
    {
        public JsonMessage()
            : base()
        {
        }

        public JsonMessage(MessageData message)
            : base()
        {
            byte[] bytes = Encoding.Unicode.GetBytes(message.ToJsonString());
            byte[] newBytes = GZipHelper.Compress(bytes);
            var serverID = message.ClientID.ExtendToGuidOrMD5();
            var messageID = Guid.NewGuid();

            header = new BasicHeader(serverID, messageID, newBytes);
            body = newBytes;
        }

        public MessageData GetMessage()
        {
            byte[] buffer = this.GetBuffer();

            var newBytes = GZipHelper.Decompress(buffer);
            var json = Encoding.Unicode.GetString(newBytes, 0, newBytes.Length).Trim('\0');
            //#if DEBUG
            // Incht.Common.Log.LogHelper.WriteDebugLog(json);
            //#endif

           return json.FromJsonString<MessageData>();
        }

        /// <summary>
        /// Return an empty BasicHeader instance.
        /// </summary>
        /// <returns>The BasicHeader instance</returns>
        protected override AbstractMessageHeader GetMessageHeaderInstance()
        {
            return new BasicHeader();
        }

    }
}
