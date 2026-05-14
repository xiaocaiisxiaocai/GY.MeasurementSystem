using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler
{
    /// <summary>
    /// 客户端控制器接口
    /// </summary>
    public interface IClientController
    {
        /// <summary>
        /// 服务ID，辨识客户端是否连接对应版本服务器
        /// </summary>
        string ServerID { get; }
        /// <summary>
        /// 错误信息
        /// </summary>
        string ErrorString { get; }
        /// <summary>
        /// 指令客户端
        /// </summary>
        ICommandClient Client { get; }
        /// <summary>
        /// 是否已经连接
        /// </summary>
        bool IsConnected { get; }
        /// <summary>
        /// 设置客户端
        /// </summary>
        /// <param name="client"></param>
        /// <returns></returns>
        bool SetCommandClient(ICommandClient client);
        /// <summary>
        /// 连接服务器
        /// </summary>
        /// <returns></returns>
        bool Connect();
        /// <summary>
        /// 断开服务器
        /// </summary>
        /// <returns></returns>
        bool Disconnect();
    }
}
