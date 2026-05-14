using Incht.Common.Extensions;
using Incht.MeasurementSystem.Instruments;
using Incht.MeasurementSystem.Instruments.Communicator;
using Incht.MeasurementSystem.Instruments.Communicator.GeneralPurposeInterfaceBus;
using Incht.MeasurementSystem.Instruments.OpticalSource;
using Incht.MeasurementSystem.Instruments.SweepFramework.SweptPolarizationController.Santec;
using Incht.Windows.Profile;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.WinForm.MeasurementSystem
{
    public interface ICommunicatorUIConfig
    {
        ICommunicatorConfigure ToConfigure();
    }

    public interface ICommunicatorUI
    {
        string GetData();

        bool SetData(string data);
        ICommunicatorUIConfig GetUIConfig();
        ICommunicatorConfigure GetConfig();
    }

    class InstrumentConfig
    {

        private static readonly Dictionary<string, Ini> inifiles;
        static InstrumentConfig()
        {
            inifiles = new Dictionary<string, Ini>();
            inifiles["InstrumentService"] = new Ini(new System.IO.FileInfo("InstrumentConfig.ini").FullName);
        }
        
        public string SystemID { private set; get; }

        public string GroupID { private set; get; }

        private readonly Ini file;
        public InstrumentConfig(string system, string type)
        {
            SystemID = system;
            GroupID =  type;
            if (!inifiles.ContainsKey(SystemID))
            {
                inifiles[SystemID] = new Ini($"InstrumentConfig.{system}.ini");
            }
            file = inifiles[SystemID];
        }

        public string this[string key]
        {
            get
            {
                return file.GetValue(
                    GroupID,
                    key,
                    "");
            }
            set
            {
                file.SetValue(
                    GroupID,
                    key,
                    value);
            }
        }

        public T Get<T>(string key, T defValue)
        {
            var value = file.GetValue(
                    GroupID,
                    key,
                    "");

            if (string.IsNullOrEmpty(value))
                return defValue;

            return value.CastTo(defValue);
        }


        public string Instrument_Type
        {
            get
            {
                return this["Instrument_Type"];
            }
            set
            {
                this["Instrument_Type"] = value;
            }
        }

        public string Instrument_Communicator_Type
        {
            get
            {
                return this["Instrument_Communicator_Type"];
            }
            set
            {
                this["Instrument_Communicator_Type"] = value;
            }
        }

        public string Instrument_Communicator_Setting
        {
            get
            {
                return this["Instrument_Communicator_Setting"];
            }
            set
            {
                this["Instrument_Communicator_Setting"] = value;
            }
        }

        public ICommunicatorConfigure Instrument_Communicator_Config
        {
            get
            {
                 var config = default(ICommunicatorConfigure);
                if (GetConfig(Instrument_Communicator_Type, Instrument_Communicator_Setting, out config))
                    return config;
                
                return config;
            }
        }

        public static bool GetConfig(string type, string setting, out ICommunicatorConfigure config)
        {
            config = default(ICommunicatorConfigure);
            if (type == "NI4882Communicatior" || type == "NIVisaCommunicatior")
            {
                var c = setting.FromJsonString<UserControlGPIBSetting.GPIBSetting>().ToConfigure();
                if (type == "NI4882Communicatior")
                {
                    ((GPIBConfigure)c).GPIBType = GPIBType.NI4882;
                }
                else
                {
                    ((GPIBConfigure)c).GPIBType = GPIBType.NIVisa;
                }
                config = c;
            }
            else if (type == "SerialPortCommunicatior")
            {
                config = setting.FromJsonString<UserControlSerialPortSetting.SerialPortSetting>().ToConfigure();
            }
            else if (type == "LANCommunicatior")
            {
                config = setting.FromJsonString<UserControlLANSetting.LANSetting>().ToConfigure();
            }
            else
                return false;

            return true;
        }

        public bool CreateMeasurementInstance(out IMeasurement measurement)
        {
            measurement = default(IMeasurement);
            
            var itype = Instrument_Type;
            var ctype = Instrument_Communicator_Type;
            var cdata = Instrument_Communicator_Setting;
            if (itype == "None")
                return true;

            IMeasurementSetting setting;
            ICommunicatorConfigure config;
            if (!GetConfig(ctype, cdata, out config))
            {
                return false;
            }

            if (GroupID == "PointOpticalSource")
            {
                var router = default(IRouter);
                if (itype == "PointOpticalSource01")
                    router = new Incht.MeasurementSystem.Instruments.Router.UC.FSW1U1x16SMFCPCRouter();
                else if (itype == "PointOpticalSource03")
                    router = new Incht.MeasurementSystem.Instruments.Router.Glsun.FSW_1xN_SM();
                else
                    router = new Incht.MeasurementSystem.Instruments.Router.Glsun.FSW_1x3_SM();

                router.Initialize(DefaultMeasurementSetting.Create(ctype, config));
                
                var wlSetting = new Dictionary<double, int[]>()
                        {
                            { 1526D, new int[]{ 1,1 } },
                            { 1550D, new int[]{ 1,2 } },
                            { 1566D, new int[]{ 1,3 } },
                        };
                var wl = this["Instrument_WaveLengthSetting"];
                if (!string.IsNullOrEmpty(wl))
                    wlSetting = wl.FromJsonString<Dictionary<double, int[]>>();

                setting = new GeneralRouterSetting()
                {
                    CustomMeasurementName = "点光源",
                    Router = router,
                    WaveLengthSetting = wlSetting
                };
            }
            else if (GroupID == "ISweptPolarizationController" && (itype == "PCU100" || itype == "PCU100SweptPolarizationController" || itype == "PCUSPU")) //PCU100
            {
                var deviceName = this["Instrument_DeviceName"];
                setting = PCU100Setting.Create("PCU100", deviceName, config);
            }
            else
            {
                setting = DefaultMeasurementSetting.Create(ctype, config);
            }

            measurement = MeasurementManger.CreateMeasurementInstance(
                SystemID, GroupID, itype, setting);

            if (measurement == null)
                return false;

            return true;
        }
    }
}
