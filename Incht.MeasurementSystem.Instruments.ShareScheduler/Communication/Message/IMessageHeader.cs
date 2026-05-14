
using System;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Message
{
    /// <summary>
    /// 消息头抽象类
    /// </summary>
    public interface IMessageHeader
    {
        /// <summary>
        /// 客户端ID
        /// </summary>
        Guid ClientUID { get; }
        /// <summary>
        /// Get the Message UID.
        /// </summary>
        Guid MessageUID { get; }
        /// <summary>
        /// 消息类型
        /// </summary>
        byte MessageType { get; }
        /// <summary>
        /// Get the message length.
        /// </summary>
        int MessageLength { get; }
        /// <summary>
        /// Get the header length.
        /// </summary>
        int HeaderLength { get; }

        /// <summary>
        /// 写入buffer
        /// </summary>
        /// <param name="destBuffer">The buffer</param>
        /// <param name="offset">The offset in the buffer</param>
        /// <returns>The next position in the buffer after the header</returns>
        int Write(byte[] destBuffer, int offset);
        /// <summary>
        /// 读取buffer
        /// </summary>
        /// <param name="destBuffer">The buffer</param>
        /// <param name="offset">The offset in the buffer</param>
        /// <returns>The next position in the buffer after the header. Return 0 in case the hedaer is not complete</returns>
        int Read(byte[] sourceBuffer, int offset);

        /// <summary>
        /// 检查是否完成
        /// </summary>
        /// <returns>True if the header is complete, otherwise false</returns>
        bool IsComplete();
    }
}
