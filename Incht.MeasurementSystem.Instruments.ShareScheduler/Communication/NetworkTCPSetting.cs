using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication
{
    /// <summary>
    /// 通讯设置
    /// </summary>
    static class NetworkTCPSetting
    {
        /// <summary>
        /// 输出通讯信息
        /// </summary>
        public static bool TraceTcpSocket { private set; get; } = false;
    }
}
