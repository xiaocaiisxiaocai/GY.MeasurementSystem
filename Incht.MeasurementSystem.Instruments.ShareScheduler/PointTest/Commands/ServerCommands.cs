using Incht.Common.Extensions;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Command;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Server;
using Incht.MeasurementSystem.Instruments.ShareScheduler.PointTest.Commands.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.PointTest.Commands
{
    /// <summary>
    /// 服务器指令处理
    /// </summary>
    class ServerCommands : ICommands
    {
        /// <summary>
        /// 服务器
        /// </summary>
        private readonly PointTestServerController _controller;
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="c"></param>
        public ServerCommands(PointTestServerController c)
        {
            _controller = c;
        }

        /// <summary>
        /// 请求服务器添加一个队列
        /// </summary>
        /// <param name="client"></param>
        /// <param name="wavelength"></param>
        /// <param name="routerID"></param>
        /// <param name="pdlRate"></param>
        /// <returns></returns>
        public CommandResult ServerSetAddQueue(ClientInfo client, double wavelength, int routerID, double pdlRate)
        {
            var result = _controller.AddQueue(client.ClientUID, routerID, wavelength, pdlRate);
            return new CommandResult().SetSuccess("", result.ToJsonString());
        }

        /// <summary>
        /// 请求服务器移除队列
        /// </summary>
        /// <param name="client"></param>
        /// <param name="queueID"></param>
        /// <returns></returns>
        public CommandResult ServerSetRemoveQueue(ClientInfo client, Guid queueID)
        {
            _controller.RemoveQueue(client.ClientUID, queueID);
            return new CommandResult().SetSuccess("");
        }

        /// <summary>
        /// 获取队列信息
        /// </summary>
        /// <param name="client"></param>
        /// <param name="queueID"></param>
        /// <returns></returns>
        public CommandResult ServerGetQueueInfo(ClientInfo client, Guid queueID)
        {
            var result = _controller.GetQueue(client.ClientUID, queueID);
            return new CommandResult().SetSuccess("", result.ToJsonString());
        }
    }
}
