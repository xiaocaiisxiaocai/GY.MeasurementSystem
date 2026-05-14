using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using Incht.Common.Extensions;
using Incht.MeasurementSystem.Framework.BaseSettings;
using Incht.MeasurementSystem.Instruments;
using Incht.MeasurementSystem.Instruments.Communicator.SerialPorts;
using Incht.MeasurementSystem.Instruments.Communicator.TCPIP;
using Incht.MeasurementSystem.Instruments.Debug;
using Incht.MeasurementSystem.Instruments.PowerMeter.UC;
using Incht.MeasurementSystem.Instruments.ShareScheduler;
using Incht.MeasurementSystem.Instruments.ShareScheduler.PointTest;
using Incht.MeasurementSystem.Instruments.ShareScheduler.PointTest.Commands.Data;
using Incht.WinForm.Framework;
using Incht.WinForm.MeasurementSystem;

namespace Incht.WinForm.PointTestSystem
{
    internal class MeasurementController : IDisposable
    {
        public static readonly InstrumentConfig ServerConfig = new InstrumentConfig("CPIT.2018.Gygd", "InstrumentServer");
        private static Dictionary<MeasurementController.InstrumentType, string> instrumentGroup = new Dictionary<MeasurementController.InstrumentType, string>();
        private int module = 0;
        private int clientID = 1;
        private readonly Dictionary<MeasurementController.InstrumentType, IMeasurement> instrument;
        private IPowerMeter powerMeter;
        private static object locker = new object();
        public int pdlTestTime = 5;
        public double pdlRate = 3.0;
        private IShareClient<PointTestClientController> clientController;

        public static Dictionary<MeasurementController.InstrumentType, InstrumentConfig> Configs { private set; get; } = new Dictionary<MeasurementController.InstrumentType, InstrumentConfig>();

        public static void Regisry()
        {
            string system1 = "CPIT.2018.Gygd";
            MeasurementController.instrumentGroup.Clear();
            MeasurementController.instrumentGroup[MeasurementController.InstrumentType.PowerMeter] = "功率计";
            MeasurementController.Configs.Clear();
            foreach (KeyValuePair<MeasurementController.InstrumentType, string> keyValuePair in MeasurementController.instrumentGroup)
                MeasurementController.Configs[keyValuePair.Key] = new InstrumentConfig(system1, keyValuePair.Key.ToString());
            MeasurementController.InstrumentType instrumentType;
            if (((IEnumerable<int>)Program.SystemData.Setting.Profile.EnabledSystemTypes).Contains<int>(1000))
            {
                string system2 = system1;
                instrumentType = MeasurementController.InstrumentType.PowerMeter;
                string group = instrumentType.ToString();
                Type measurementType = typeof(DebuggerPM);
                List<Type> communicators = new List<Type>()
        {
          typeof (SerialPortCommunicatior)
        };
                MeasurementManger.Regisry(system2, group, measurementType, communicators, "DEBUG", "调试");
            }
            string system3 = system1;
            instrumentType = MeasurementController.InstrumentType.PowerMeter;
            string group1 = instrumentType.ToString();
            Type measurementType1 = typeof(UC8822PowerMeter);
            List<Type> communicators1 = new List<Type>()
      {
        typeof (SerialPortCommunicatior)
      };

            MeasurementManger.Regisry(system3, group1, measurementType1, communicators1, "UC8822PowerMeter", "UC UC8820");
            string system4 = system1;
            instrumentType = MeasurementController.InstrumentType.PowerMeter;
            string group2 = instrumentType.ToString();
            Type measurementType2 = typeof(GM8046BPowerMeter);
            List<Type> communicators2 = new List<Type>()
      {
        typeof (SerialPortCommunicatior)
      };
            MeasurementManger.Regisry(system4, group2, measurementType2, communicators2, "GM8046BPowerMeter", "UC GM8046B");
            string system5 = system1;
            instrumentType = MeasurementController.InstrumentType.PowerMeter;
            string group3 = instrumentType.ToString();
            Type measurementType3 = typeof(GM8046BPowerMeter);
            List<Type> communicators3 = new List<Type>()
      {
        typeof (SerialPortCommunicatior)
      };
            MeasurementManger.Regisry(system5, group3, measurementType3, communicators3, "GM8012PowerMeter", "UC GM8012");
            string system6 = system1;
            instrumentType = MeasurementController.InstrumentType.PowerMeter;
            string group4 = instrumentType.ToString();
            Type measurementType4 = typeof(UC8202PowerMeter);
            List<Type> communicators4 = new List<Type>()
      {
        typeof (SerialPortCommunicatior)
      };
            MeasurementManger.Regisry(system6, group4, measurementType4, communicators4, "UC8202PowerMeter", "UC UC8202");
            string system7 = system1;
            instrumentType = MeasurementController.InstrumentType.PowerMeter;
            string group5 = instrumentType.ToString();
            Type measurementType5 = typeof(UC8728PowerMeter);
            List<Type> communicators5 = new List<Type>()
      {
        typeof (SerialPortCommunicatior)
      };
            MeasurementManger.Regisry(system7, group5, measurementType5, communicators5, "UC8728PowerMeter", "UC UC8728");
        }



        public string ErrorString { private set; get; } = "";

        public double Wavelength { private set; get; } = double.MinValue;

        public MeasurementController()
        {
            this.instrument = new Dictionary<MeasurementController.InstrumentType, IMeasurement>();
            this.ErrorString = "";
            this.clientController = (IShareClient<PointTestClientController>)new ShareClient<PointTestClientController>();
            if (!((IEnumerable<int>)Program.SystemData.Setting.Profile.EnabledSystemTypes).Contains<int>(1000))
                return;
            this.clientController.Controller.RegisterCallback((Action<string>)(msg => System.Diagnostics.Debug.WriteLine(msg)));
        }

        public bool Initialize()
        {
            if (MeasurementController.instrumentGroup.Count < 1 || MeasurementController.instrumentGroup.Count != MeasurementController.Configs.Count)
            {
                this.ErrorString = "系统未注册仪器";
                return false;
            }
            foreach (KeyValuePair<MeasurementController.InstrumentType, InstrumentConfig> config in MeasurementController.Configs)
            {
                MeasurementController.InstrumentType key = config.Key;
                InstrumentConfig instrumentConfig = config.Value;
                if (instrumentConfig.Instrument_Type == "None")
                {
                    this.instrument[key] = (IMeasurement)null;
                }
                else
                {
                    string name = MeasurementController.instrumentGroup[key];
                    ICommunicatorConfigure communicatorConfig = instrumentConfig.Instrument_Communicator_Config;
                    IMeasurementSetting setting = (IMeasurementSetting)DefaultMeasurementSetting.Create(name, communicatorConfig);
                    this.instrument[key] = MeasurementManger.CreateMeasurementInstance(instrumentConfig.SystemID, instrumentConfig.GroupID, instrumentConfig.Instrument_Type, setting);
                    if (this.instrument[key] == null)
                    {
                        this.ErrorString = "初始仪器" + name + "失败";
                        return false;
                    }
                }
            }
            return true;
        }

        public static string GetPortName(int port)
        {
            TestPortSetting testPortSetting = TestPortSetting.Get(port);
            return testPortSetting.ChannelID == 0 ? "N/A" : string.Format("通道{0}", (object)testPortSetting.ChannelID);
        }

        public static int GetSimultaneityPort(int simultaneity, int dataPort)
        {
            return dataPort < 100000000 ? simultaneity * 100000000 + dataPort : dataPort;
        }

        public static bool GetPowerMeterModuleAndChannel(int port, out int module, out int channel)
        {
            if (port > 99)
                port = TestPortSetting.Get(port).ChannelID;
            module = Math.DivRem(port, 10, out channel);
            return true;
        }

        public bool Connect()
        {
            if (this.instrument.Count != MeasurementController.Configs.Count)
            {
                this.ErrorString = "仪器未初始化";
                return false;
            }
            foreach (IMeasurement measurement in this.instrument.Values)
            {
                if (measurement != null && measurement.IsConnected)
                    return true;
                if (!measurement.Connect())
                {
                    this.Disconnect();
                    this.ErrorString = measurement.CustomMeasurementName + "连接失败:" + measurement.ErrorString;
                    return false;
                }
            }
            if (!(MeasurementController.ServerConfig.Instrument_Communicator_Config is LANConfigure communicatorConfig))
            {
                this.Disconnect();
                this.ErrorString = "仪器服务器地址未设置";
                return false;
            }
            this.clientController.Initialize(communicatorConfig);
            if (!this.clientController.Connect())
            {
                this.Disconnect();
                this.ErrorString = this.clientController.ErrorString;
                return false;
            }
            this.clientID = MeasurementController.ServerConfig["Instrument_ClientID"].CastTo<int>(1);
            this.pdlTestTime = MeasurementController.ServerConfig["Instrument_PDLTestTime"].CastTo<int>(5);
            this.pdlRate = MeasurementController.ServerConfig["Instrument_PDLRate"].CastTo<double>(3.0);
            this.powerMeter = this.instrument[MeasurementController.InstrumentType.PowerMeter] as IPowerMeter;
            this.module = this.powerMeter.Channels.FirstOrDefault<KeyValuePair<int, int[]>>().Key;
            this.ErrorString = "所有仪器已经连接";
            return true;
        }

        public bool Disconnect()
        {
            foreach (IMeasurement measurement in this.instrument.Values)
            {
                if (measurement != null && measurement.IsConnected)
                    measurement.Disconnect();
            }
            if (this.clientController.IsConnected)
                this.clientController.Disconnect();
            this.ErrorString = "所有仪器已经断开";
            return true;
        }

        private bool CheckMeasurementConnect(IMeasurement m)
        {
            if (m != null && m.IsConnected)
                return true;
            this.ErrorString = (m == null ? "仪器" : m.CustomMeasurementName) + "未连接";
            return false;
        }

        public bool StartTest(double wavelength, bool pdlTest)
        {
            if (!this.clientController.IsConnected)
            {
                this.ErrorString = "服务器未连接";
                return false;
            }
            if (!this.clientController.Controller.StartTest(this.clientID, wavelength, pdlTest ? this.pdlRate : -1.0))
            {
                this.ErrorString = this.clientController.ErrorString;
                return false;
            }
            this.Wavelength = wavelength;
            return true;
        }

        public bool IsTesting()
        {
            QueueStatus queueStatus = this.clientController.IsConnected ? this.clientController.Controller.GetTestStatus() : throw new Exception("服务器未连接");
            switch (queueStatus)
            {
                case QueueStatus.Error:
                    throw new Exception(this.clientController.ErrorString);
                case QueueStatus.Closed:
                    throw new Exception("测试已经关闭");
                default:
                    return queueStatus == QueueStatus.Running;
            }
        }

        public bool StopTest()
        {
            if (!this.clientController.IsConnected)
            {
                this.ErrorString = "服务器未连接";
                return false;
            }
            if (this.clientController.Controller.StopTest())
                return true;
            this.ErrorString = this.clientController.ErrorString;
            return false;
        }

        private bool TryAction(Func<bool> action, int count)
        {
            for (int index = 0; index < count; ++index)
            {
                if (action())
                    return true;
                Thread.Sleep(50);
            }
            return false;
        }

        private bool SetMeterAverageTime(int channel, double time)
        {
            if (!this.CheckMeasurementConnect((IMeasurement)this.powerMeter))
                return false;
            if (!this.powerMeter.SetAverageTime(this.module, channel, time))
            {
                this.ErrorString = this.powerMeter.ErrorString;
                return false;
            }
            this.ErrorString = string.Format("{0} 通道{1}设置平均时间为 {2}", (object)this.powerMeter.CustomMeasurementName, (object)channel, (object)time);
            return true;
        }

        private bool SetMeterWaveLength(int channel, double waveLength)
        {
            if (!this.CheckMeasurementConnect((IMeasurement)this.powerMeter))
                return false;
            if (!this.powerMeter.SetWaveLength(this.module, channel, waveLength))
            {
                this.ErrorString = this.powerMeter.ErrorString;
                return false;
            }
            this.ErrorString = string.Format("{0} 通道{1}切换到波长 {2}", (object)this.powerMeter.CustomMeasurementName, (object)channel, (object)waveLength);
            return true;
        }

        private IPowerMeter GetPowerMeter(int id) => this.powerMeter;

        private bool ChangeRouter(int sw) => true;

        public IPowerMeterMaxMinAble GetMeterIsMaxMin(int id)
        {
            IPowerMeter powerMeter = this.GetPowerMeter(id);
            if (powerMeter == null)
            {
                this.ErrorString = "功率计不存在或者未连接";
                return (IPowerMeterMaxMinAble)null;
            }
            return !this.CheckMeasurementConnect((IMeasurement)powerMeter) ? (IPowerMeterMaxMinAble)null : powerMeter as IPowerMeterMaxMinAble;
        }

        public double GetMeterPower(int channel)
        {
            double pw = double.MinValue;
            TestPortSetting testPortSetting = TestPortSetting.Get(channel);
            IPowerMeter powerMeter = this.GetPowerMeter(testPortSetting.DeviceID);
            if (powerMeter == null)
            {
                this.ErrorString = "功率计不存在或者未连接";
                return pw;
            }
            if (!this.CheckMeasurementConnect((IMeasurement)powerMeter) || !this.ChangeRouter(testPortSetting.SwitchID))
                return pw;
            int module = 0;
            int channel1 = 0;
            MeasurementController.GetPowerMeterModuleAndChannel(testPortSetting.ChannelID, out module, out channel1);
            for (int index = 0; index < 10; ++index)
            {
                lock (MeasurementController.locker)
                    this.ErrorString = !powerMeter.GetPower(module, channel1, out pw) ? powerMeter.ErrorString : powerMeter.CustomMeasurementName + "读取功率成功";
                if (pw == double.MinValue)
                    Thread.Sleep(50);
                else
                    break;
            }
            return pw;
        }

        public Dictionary<int, double> GetMeterAllChannelPower(int id, int sw)
        {
            Dictionary<int, double> meterAllChannelPower = new Dictionary<int, double>();
            IPowerMeter powerMeter = this.GetPowerMeter(id);
            if (powerMeter == null)
            {
                this.ErrorString = "功率计不存在或者未连接";
                return meterAllChannelPower;
            }
            if (!this.CheckMeasurementConnect((IMeasurement)powerMeter) || !this.ChangeRouter(sw))
                return meterAllChannelPower;
            foreach (int key in powerMeter.Channels.Keys)
            {
                for (int index1 = 0; index1 < 10; ++index1)
                {
                    double[] pws = new double[0];
                    lock (MeasurementController.locker)
                    {
                        if (!powerMeter.GetPower(key, out pws))
                            this.ErrorString = powerMeter.ErrorString;
                    }
                    if (pws.Length == powerMeter.Channels[key].Length)
                    {
                        for (int index2 = 0; index2 < pws.Length; ++index2)
                            meterAllChannelPower[powerMeter.Channels[key][index2]] = pws[index2];
                        break;
                    }
                    Thread.Sleep(50);
                }
            }
            return meterAllChannelPower;
        }

        public double GetMeterMaxPower(int channel, double time)
        {
            double val1 = this.GetMeterPower(channel);
            Stopwatch stopwatch = Stopwatch.StartNew();
            do
            {
                double meterPower;
                do
                {
                    meterPower = this.GetMeterPower(channel);
                }
                while (meterPower == double.MinValue);
                val1 = val1 != double.MinValue ? Math.Max(val1, meterPower) : meterPower;
            }
            while ((double)stopwatch.ElapsedMilliseconds <= time * 1000.0);
            stopwatch.Stop();
            return val1;
        }

        public double GetMeterMinPower(int channel, double time)
        {
            double val1 = this.GetMeterPower(channel);
            Stopwatch stopwatch = Stopwatch.StartNew();
            do
            {
                double meterPower;
                do
                {
                    meterPower = this.GetMeterPower(channel);
                }
                while (meterPower == double.MinValue);
                val1 = val1 != double.MinValue ? Math.Min(val1, meterPower) : meterPower;
            }
            while ((double)stopwatch.ElapsedMilliseconds <= time * 1000.0);
            stopwatch.Stop();
            return val1;
        }

        public double[] GetMeterMaxMinPower(int channel, double time)
        {
            double meterPower1 = this.GetMeterPower(channel);
            double[] meterMaxMinPower = new double[2]
            {
        meterPower1,
        meterPower1
            };
            Stopwatch stopwatch = Stopwatch.StartNew();
            do
            {
                double meterPower2;
                do
                {
                    meterPower2 = this.GetMeterPower(channel);
                }
                while (meterPower2 == double.MinValue);
                meterMaxMinPower[0] = meterMaxMinPower[0] != double.MinValue ? Math.Max(meterMaxMinPower[0], meterPower2) : meterPower2;
                meterMaxMinPower[1] = meterMaxMinPower[1] != double.MinValue ? Math.Min(meterMaxMinPower[1], meterPower2) : meterPower2;
            }
            while ((double)stopwatch.ElapsedMilliseconds <= time * 1000.0);
            stopwatch.Stop();
            return meterMaxMinPower;
        }

        public Dictionary<int, double[]> GetAllChannelMaxMinPower(int id, int sww, double time)
        {
            Dictionary<int, double[]> channelMaxMinPower = new Dictionary<int, double[]>();
            foreach (KeyValuePair<int, double> keyValuePair in this.GetMeterAllChannelPower(id, sww))
                channelMaxMinPower[keyValuePair.Key] = new double[2]
                {
          keyValuePair.Value,
          keyValuePair.Value
                };
            Stopwatch stopwatch = Stopwatch.StartNew();
            do
            {
                Dictionary<int, double> meterAllChannelPower;
                do
                {
                    meterAllChannelPower = this.GetMeterAllChannelPower(id, sww);
                }
                while (meterAllChannelPower.Count < 1);
                foreach (KeyValuePair<int, double> keyValuePair in meterAllChannelPower)
                {
                    if (!channelMaxMinPower.ContainsKey(keyValuePair.Key))
                    {
                        channelMaxMinPower[keyValuePair.Key] = new double[2]
                        {
              keyValuePair.Value,
              keyValuePair.Value
                        };
                    }
                    else
                    {
                        channelMaxMinPower[keyValuePair.Key][0] = channelMaxMinPower[keyValuePair.Key][0] != double.MinValue ? Math.Max(channelMaxMinPower[keyValuePair.Key][0], keyValuePair.Value) : keyValuePair.Value;
                        channelMaxMinPower[keyValuePair.Key][1] = channelMaxMinPower[keyValuePair.Key][1] != double.MinValue ? Math.Min(channelMaxMinPower[keyValuePair.Key][1], keyValuePair.Value) : keyValuePair.Value;
                    }
                }
            }
            while ((double)stopwatch.ElapsedMilliseconds <= time * 1000.0);
            stopwatch.Stop();
            return channelMaxMinPower;
        }

        public void Dispose() => this.Disconnect();

        public enum InstrumentType
        {
            PowerMeter,
        }
    }
}
