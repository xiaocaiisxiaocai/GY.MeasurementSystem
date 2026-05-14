using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Message;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Message
{
    /// <summary>
    /// 基础头类
    /// </summary>
    class BasicHeader : IMessageHeader
    {
        /// <summary>
        /// 是否完成
        /// </summary>
        protected bool complete = false;
        
        /*
         * The header structure is : byte1 byte2 int (message length) guid (message UID) guid (client UID)
         */
        public byte Byte1 { protected set; get; } = 0x01;                // 1 
        public byte Byte2 { protected set; get; } = 0xFF;                // 1 

        /// <summary>
        /// 消息类型
        /// </summary>
        public byte MessageType { protected set; get; } = 0x00;          // 1
        /// <summary>
        /// 消息长度
        /// </summary>
        public int MessageLength { protected set; get; } = -1;          // 4
        /// <summary>
        /// 消息ID
        /// </summary>
        public Guid MessageUID { protected set; get; } = Guid.Empty;    // 16 
        /// <summary>
        /// 客户端ID
        /// </summary>
        public Guid ClientUID { protected set; get; } = Guid.Empty;     // 16 
        /// <summary>
        /// 头长度
        /// </summary>
        public int HeaderLength
        {
            get
            {
                return 39;
            }
        }

        public BasicHeader()
        {

        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="clientUID">The client UID</param>
        /// <param name="messageUID">The message UID</param>
        /// <param name="msg">The message</param>
        public BasicHeader(Guid clientUID, Guid messageUID, byte messageType, byte[] msg)
        {
            MessageUID = messageUID;
            ClientUID = clientUID;
            MessageType = messageType;
            MessageLength = msg.Length + HeaderLength;
        }

        public bool IsComplete()
        {
            return complete;
        }

        #region Read/Write methods

        /// <summary>
        /// 将头对象写入到Buffer.
        /// </summary>
        /// <param name="destBuffer">The buffer</param>
        /// <param name="offset">Offset in the buffer</param>
        /// <returns>The next position in the buffer after the header</returns>
        public int Write(byte[] destBuffer, int offset)
        {
            destBuffer[offset++] = Byte1;
            destBuffer[offset++] = Byte2;
            destBuffer[offset++] = MessageType;
            offset = Write(destBuffer, offset, MessageLength);
            offset = Write(destBuffer, offset, MessageUID);
            offset = Write(destBuffer, offset, ClientUID);
            return offset;
        }

        /// <summary>
        /// 从Buffer读取到头对象.
        /// </summary>
        /// <param name="sourceBuffer">The buffer</param>
        /// <param name="offset">The offset in the buffer</param>
        /// <returns>The next position in the buffer after the header</returns>
        public int Read(byte[] sourceBuffer, int offset)
        {
            if (sourceBuffer.Length - offset < HeaderLength)
            {
                complete = false;
                return 0;

            }
            complete = true;
            int v = 0;
            MessageLength = 0;
            Byte1 = sourceBuffer[offset++];
            Byte2 = sourceBuffer[offset++];
            MessageType = sourceBuffer[offset++];
            if (Byte1 != 0x1 || Byte2 != 0xFF)
            {
                throw new MessageException("Invalid message");
            }
            offset = Read(sourceBuffer, offset, ref v);
            MessageLength = v;
            Guid guid = Guid.Empty;
            offset = Read(sourceBuffer, offset, ref guid);
            MessageUID = guid;
            offset = Read(sourceBuffer, offset, ref guid);
            ClientUID = guid;
            return offset;
        }

        /// <summary>
        /// 读取一个int对象
        /// </summary>
        /// <param name="sourceBuffer">The buffer</param>
        /// <param name="offset">Offset in the buffer</param>
        /// <param name="value">The int value read</param>
        /// <returns>The next position in the buffer after the int</returns>
        private int Read(byte[] sourceBuffer, int offset, ref int value)
        {
            value = 0;
            for (int i = 24; i >= 0; i -= 8)
            {
                value += sourceBuffer[offset++] << i;
            }
            return offset;
        }

        /// <summary>
        /// 写入一个int对象
        /// </summary>
        /// <param name="destBuffer">The buffer</param>
        /// <param name="offset">The offset in the buffer</param>
        /// <param name="value">The int value to write</param>
        /// <returns>The next position in the buffer after the int</returns>
        private int Write(byte[] destBuffer, int offset, int value)
        {
            uint mask = 0xFF000000;

            for (int i = 24; i >= 0; i -= 8)
            {
                destBuffer[offset++] = (byte)((value & mask) >> i);
                mask = mask >> 8;
            }
            return offset;
        }

        /// <summary>
        /// 读取一个 Guid 对象.
        /// </summary>
        /// <param name="sourceBuffer">The buffer</param>
        /// <param name="offset">Offset in the buffer</param>
        /// <param name="value">The Guid value read</param>
        /// <returns>The next position in the buffer after the Guid</returns>
        private int Read(byte[] sourceBuffer, int offset, ref Guid value)
        {
            byte[] source = value.ToByteArray();
            Buffer.BlockCopy(sourceBuffer, offset, source, 0, source.Length);
            value = new Guid(source);
            offset += source.Length;
            return offset;
        }

        /// <summary>
        /// 写入一个 Guid 对象.
        /// </summary>
        /// <param name="destBuffer">The buffer</param>
        /// <param name="offset">The offset in the buffer</param>
        /// <param name="value">The Guid value to write</param>
        /// <returns>The next position in the buffer after the Guid</returns>
        private int Write(byte[] destBuffer, int offset, Guid value)
        {
            byte[] source = value.ToByteArray();
            Buffer.BlockCopy(source, 0, destBuffer, offset, source.Length);
            offset += source.Length;
            return offset;
        }

        #endregion

    }
}
