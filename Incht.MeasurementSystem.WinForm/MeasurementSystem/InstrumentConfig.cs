using Incht.Common.Extensions;
using Incht.MeasurementSystem.Instruments;
using Incht.MeasurementSystem.Instruments.Communicator;
using Incht.MeasurementSystem.Instruments.Communicator.GeneralPurposeInterfaceBus;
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
            inifiles[Framework.Program.AppID] = new Ini(new System.IO.FileInfo("InstrumentConfig.ini").FullName);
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
                inifiles[SystemID] = new Ini($"InstrumentConfig_{inifiles.Count}.ini");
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
    }
}
