using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.PointTest.Commands.Data
{
    [CommandRequest("ServerCommands.ServerSetAddQueue")]
    class ServerSetAddQueue
    {
        /// <summary>
        /// 波长
        /// </summary>
        public double Wavelength { set; get; }
        /// <summary>
        /// 路由ID
        /// </summary>
        public double RouterID { set; get; }

        /// <summary>
        /// PDL速度
        /// </summary>
        public double PDLRate { set; get; }
    }
}
