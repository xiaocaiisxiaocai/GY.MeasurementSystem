using Incht.Common.Extensions;
using Incht.MeasurementSystem.Instruments.ShareScheduler.Communication;
using Incht.MeasurementSystem.Instruments.ShareScheduler.PointTestShare.Commands.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.PointTestShare.Commands
{
    class ServerCommands : ICommands
    {
        /// <summary>
        /// 控制器
        /// </summary>
        private ServerController _controller;
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="controller"></param>
        public ServerCommands(ServerController controller)
        {
            _controller = controller;
        }

        /// <summary>
        /// 请求服务器添加一个队列
        /// </summary>
        /// <param name="client"></param>
        /// <param name="wavelength"></param>
        /// <param name="routerID"></param>
        /// <param name="pdlRate"></param>
        /// <returns></returns>
        public CommandResult ServerSetAddQueue(IMessageClient client, double wavelength, int routerID, double pdlRate)
        {
            var result = _controller.AddQueue(client.ClientID, routerID, wavelength, pdlRate);
            return new CommandResult().SetSuccess("", result.ToJsonString());
        }

        /// <summary>
        /// 请求服务器移除队列
        /// </summary>
        /// <param name="client"></param>
        /// <param name="queueID"></param>
        /// <returns></returns>
        public CommandResult ServerSetRemoveQueue(IMessageClient client, Guid queueID)
        {
            _controller.RemoveQueue(client.ClientID, queueID);
            return new CommandResult().SetSuccess("");
        }

        /// <summary>
        /// 获取队列信息
        /// </summary>
        /// <param name="client"></param>
        /// <param name="queueID"></param>
        /// <returns></returns>
        public CommandResult ServerGetQueueInfo(IMessageClient client, Guid queueID)
        {
            var result = _controller.GetQueue(client.ClientID, queueID);
            return new CommandResult().SetSuccess("", result.ToJsonString());
        }
    }
}
