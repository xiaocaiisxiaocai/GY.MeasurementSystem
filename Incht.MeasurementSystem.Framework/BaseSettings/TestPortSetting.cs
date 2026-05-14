using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Framework.BaseSettings
{
    public class TestPortSetting
    {
        /// <summary>
        /// 同时测试分割
        /// </summary>
        public const int SimultaneityDivide = 100000000;
        /// <summary>
        /// 数据内容分割
        /// </summary>
        public const int DataDivide = 1000000;
        /// <summary>
        /// 光开关分割
        /// </summary>
        public const int SwitchDivide = 10000;
        /// <summary>
        /// 设备分割
        /// </summary>
        public const int DeviceDivide = 100;


        /// <summary>
        /// 端口
        /// </summary>
        public int Port { private set; get; }

        /// <summary>
        /// 数据端口
        /// </summary>
        public int DataPort { private set; get; }
        /// <summary>
        /// 分割端口
        /// </summary>
        public int SwitchPort { private set; get; }
        /// <summary>
        /// 光开关端口
        /// </summary>
        public int DevicePort { private set; get; }


        /// <summary>
        /// 同时测试ID
        /// </summary>
        public int SimultaneityID { private set; get; }
        /// <summary>
        /// 数据测试ID
        /// </summary>
        public int DataID { private set; get; }
        /// <summary>
        /// 光开关切换ID
        /// </summary>
        public int SwitchID { private set; get; }
        /// <summary>
        /// 设备测试ID
        /// </summary>
        public int DeviceID { private set; get; }
        /// <summary>
        /// 设备通道ID
        /// </summary>
        public int ChannelID { private set; get; }
        /// <summary>
        /// 方向
        /// </summary>
        public bool Direction { private set; get; }
        
        private TestPortSetting(int port)
        {
            var dataPort = 0;
            var switchPort = 0;
            var devicePort = 0;
            var channelID = 0;

            SimultaneityID = Math.DivRem(port, SimultaneityDivide, out dataPort);
            DataID = Math.DivRem(dataPort, DataDivide , out switchPort);
            SwitchID = Math.DivRem(switchPort, SwitchDivide , out devicePort);
            DeviceID = Math.DivRem(devicePort, DeviceDivide, out channelID);

            Port = port;
            DataPort = dataPort;
            SwitchPort = switchPort;
            DevicePort = devicePort;
            ChannelID = channelID;

            Direction = port > -1;
        }

        
        /// <summary>
        /// 获取端口设置
        /// </summary>
        /// <param name="port"></param>
        /// <returns></returns>
        public static TestPortSetting Get(int port)
        {
            return new TestPortSetting(port);
        }
    }
}
