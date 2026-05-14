using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler
{
    /// <summary>
    /// 服务控制器接口
    /// </summary>
    public interface IServerController
    {
        /// <summary>
        /// 服务ID，辨识客户端是否连接对应版本服务器
        /// </summary>
        string ServerID { get;  }
        /// <summary>
        /// 错误信息
        /// </summary>
        string ErrorString { get; }
        /// <summary>
        /// 指令服务器
        /// </summary>
        ICommandServer Server { get; }
        /// <summary>
        /// 设置指令服务器
        /// </summary>
        /// <param name="server"></param>
        /// <returns></returns>
        bool SetCommandServer(ICommandServer server);
        /// <summary>
        /// 是否开启
        /// </summary>
        bool IsStarted { get; }
        /// <summary>
        /// 连接
        /// </summary>
        /// <returns></returns>
        bool Connect();
        /// <summary>
        /// 断开
        /// </summary>
        /// <returns></returns>
        bool Disconnect();
    }
}
