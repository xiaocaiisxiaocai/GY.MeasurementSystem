using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Command;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication
{
    /// <summary>
    /// 命令服务器
    /// </summary>
    public interface ICommandServer
    {
        /// <summary>
        /// 服务器ID
        /// </summary>
        string ServerID { get; }
        /// <summary>
        /// 命令处理器
        /// </summary>
        CommandHandler CommandHandler { get; }

        /// <summary>
        /// 错误消息
        /// </summary>
        string ErrorString { get; }

        /// <summary>
        /// 是否正在运行
        /// </summary>
        bool IsRunning { get; }

        /// <summary>
        /// 开始服务
        /// </summary>
        /// <param name="port"></param>
        /// <returns></returns>
        bool Start(int port);

        /// <summary>
        /// 停止服务
        /// </summary>
        /// <returns></returns>
        bool Stop();

        /// <summary>
        /// 获取客户端
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        ClientInfo GetClient(Guid id);
    }
}
