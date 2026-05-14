using Incht.MeasurementSystem.Instruments;
using Incht.MeasurementSystem.Instruments.Communicator.TCPIP;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Command;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication
{
    /// <summary>
    /// 命令客户端
    /// </summary>
    public interface ICommandClient
    {
        /// <summary>
        /// 服务器ID
        /// </summary>
        string ServerID { get; }
        /// <summary>
        /// 服务器信息
        /// </summary>
        ClientInfo ServerInfo {get; }
        /// <summary>
        /// 命令处理器
        /// </summary>
        CommandHandler CommandHandler { get; }
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="setting"></param>
        /// <returns></returns>
        bool Initialize(LANConfigure setting);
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
        /// <summary>
        /// 是否连接
        /// </summary>
        bool IsConnected { get; }
        /// <summary>
        /// 错误消息
        /// </summary>
        string ErrorString { get; }

        /// <summary>
        /// 异步执行指令
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="data"></param>
        /// <param name="callback"></param>
        void ExecuteCommand<T>(T data, Action<CommandResult> callback) where T : class, new();

        /// <summary>
        /// 执行指令
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="data"></param>
        /// <returns></returns>
        CommandResult ExecuteCommand<T>(T data) where T : class, new();
    }
}
