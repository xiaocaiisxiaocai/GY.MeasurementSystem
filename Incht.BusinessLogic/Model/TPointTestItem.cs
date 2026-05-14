using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.Model
{
    public class TPointTestItem
    {
        /// <summary>
        /// 波长
        /// </summary>
        public double WaveLength { set; get; }
        /// <summary>
        /// 监控数据
        /// </summary>
        public double MonitorPower { set; get; }
        /// <summary>
        /// 功率
        /// </summary>
        public double Power { set; get; }
        /// <summary>
        /// 插损
        /// </summary>
        public double IL { set; get; }
        /// <summary>
        /// PDL
        /// </summary>
        public double PDL { set; get; }
        /// <summary>
        /// 最大功率
        /// </summary>
        public double MaxPower { set; get; }
        /// <summary>
        /// 最小功率
        /// </summary>
        public double MinPower { set; get; }
        /// <summary>
        /// 平均功率
        /// </summary>
        public double AvgPower { set; get; }
        /// <summary>
        /// 扩展数据
        /// </summary>
        public double[] ExtendData { set; get; }
    }
}
