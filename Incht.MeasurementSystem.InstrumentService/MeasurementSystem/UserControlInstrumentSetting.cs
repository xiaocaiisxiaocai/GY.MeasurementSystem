using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Incht.MeasurementSystem.Instruments;
using Incht.Common.Extensions;
using Incht.MeasurementSystem.Instruments.OpticalSource;
using Incht.WinForm.MeasurementSystem;
using Incht.MeasurementSystem.Instruments.Communicator;
using Incht.MeasurementSystem.Instruments.SweepFramework.SweptPolarizationController.Santec;
using Incht.Windows;

namespace Incht.WinForm.MeasurementSystem
{
    public partial class UserControlInstrumentSetting : UserControl
    {
        private string _system;
        private string _group;

        private readonly BindingList<KeyValuePair<string, string>> ds2;
        private readonly BindingList<KeyValuePair<string, string>> ds1;

        private readonly Dictionary<string, Control> controls;
        public UserControlInstrumentSetting()
        {
            InitializeComponent();

            controls = new Dictionary<string, Control>()
            {
                ["SerialPortCommunicatior"] = new UserControlSerialPortSetting() { Location = new Point(10, 10) },
                ["NI4882Communicatior"] = new UserControlGPIBSetting() { Location = new Point(10, 10) },
                ["NIVisaCommunicatior"] = new UserControlGPIBSetting() { Location = new Point(10, 10) },
                ["LANCommunicatior"] = new UserControlLANSetting() { Location = new Point(10, 10) },

            };

            ds2 = new BindingList<KeyValuePair<string, string>>();
            ds1 = new BindingList<KeyValuePair<string, string>>();

            comboBox2.BindingDataSource(ds2);
            comboBox1.BindingDataSource(ds1);
        }

        public void SetSetting(string system, string group)
        {
            _system = system;
            _group = group;
            var ds = MeasurementManger.GetMeasurementDataSource(system, group);
            ds1.Clear();
            foreach (var item in ds)
            {
                ds1.Add(item);
            }
            if (ds.Count > 0)
            {
                comboBox1.SelectedValue = ds[0].Key;
            }
            comboBox1_SelectedValueChanged(comboBox1, EventArgs.Empty);
        }

        public Dictionary<string, string> GetData()
        {
            var data = new Dictionary<string, string>();
            if (comboBox1.SelectedValue == null || comboBox2.SelectedValue == null)
                return data;

            data["Instrument_Type"] = comboBox1.SelectedValue.ToString();
            data["Instrument_Communicator_Type"] = comboBox2.SelectedValue.ToString();
            GetValue(data);
            return data;
        }

        public bool SetData(Dictionary<string, string> data)
        {
            if (!data.ContainsKey("Instrument_Type") || !data.ContainsKey("Instrument_Communicator_Type") || !data.ContainsKey("Instrument_Communicator_Setting"))
                return false;

            if (!string.IsNullOrEmpty(data["Instrument_Type"]))
                comboBox1.SelectedValue = data["Instrument_Type"];
            if (!string.IsNullOrEmpty(data["Instrument_Communicator_Type"]))
                comboBox2.SelectedValue = data["Instrument_Communicator_Type"];

            SetValue(data);
            return true;
        }

        private void GetValue(Dictionary<string, string> data)
        {
            if (comboBox2.SelectedValue == null)
                return;

            var c = panel2.Controls[0] as ICommunicatorUI;
            if (c == null)
                return;
            data["Instrument_Communicator_Setting"] = c.GetData();
        }

        private void SetValue(Dictionary<string, string> data)
        {
            if (string.IsNullOrEmpty(data["Instrument_Communicator_Type"]) || string.IsNullOrEmpty(data["Instrument_Communicator_Setting"]))
                return;

            comboBox2.SelectedValue = data["Instrument_Communicator_Type"];
            if (comboBox2.SelectedValue == null)
                return;

            var c = panel2.Controls[0] as ICommunicatorUI;
            if (c == null)
                return;

            c.SetData(data["Instrument_Communicator_Setting"]);
        }

        private void comboBox1_SelectedValueChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null || string.IsNullOrEmpty(_system) || string.IsNullOrEmpty(_group))
                return;

            var id = comboBox1.SelectedValue.ToString();
            panel4.BackColor = this.BackColor;
            var ds = MeasurementManger.GetCommunicatorDataSource(_system, _group, id);
            ds2.Clear();
            foreach (var item in ds)
            {
                ds2.Add(item);
            }
            if (ds.Count > 0)
            {
                comboBox2.SelectedValue = ds[0].Key;
                comboBox2_SelectedValueChanged(comboBox2, EventArgs.Empty);
            }

        }

        private void comboBox2_SelectedValueChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedValue == null || string.IsNullOrEmpty(_system) || string.IsNullOrEmpty(_group))
                return;

            var id = comboBox2.SelectedValue.ToString();

            panel2.Controls.Clear();

            var c = default(Control);
            if (controls.TryGetValue(id, out c))
                panel2.Controls.Add(c);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            IMeasurementSetting setting;
            ICommunicatorConfigure config;
            var data = GetData();
            if (data.Count < 1)
            {
                panel4.BackColor = Color.Red;
                AppFramework.Context.ShowError($"未设置信息");
                return;
            }
            var itype = data["Instrument_Type"];
            var ctype = data["Instrument_Communicator_Type"];
            var cdata = data["Instrument_Communicator_Setting"];

            if (!InstrumentConfig.GetConfig(ctype, cdata, out config))
            {
                panel4.BackColor = Color.Red;
                AppFramework.Context.ShowError($"连接类型错误");
                return;
            }

            if (_group == "PointOpticalSource")
            {
                var router = default(IRouter);
                if (itype == "PointOpticalSource01")
                    router = new Incht.MeasurementSystem.Instruments.Router.UC.FSW1U1x16SMFCPCRouter();
                else if (itype == "PointOpticalSource03")
                    router = new Incht.MeasurementSystem.Instruments.Router.Glsun.FSW_1xN_SM();
                else
                    router = new Incht.MeasurementSystem.Instruments.Router.Glsun.FSW_1x3_SM();

                router.Initialize(DefaultMeasurementSetting.Create(ctype, config));

                var wlSetting = new Dictionary<double, int[]>();

                setting = new GeneralRouterSetting()
                {
                    CustomMeasurementName = "点光源",
                    Router = router,
                    WaveLengthSetting = wlSetting
                };
            }
            else if (_group == "PolarizationController" && itype == "PCU100") //PCU100
            {
                var deviceName = (this.Parent.Controls.Find("tbDeviceName", true).FirstOrDefault() as TextBox).Text;
                setting = PCU100Setting.Create("PCU100", deviceName, config);
            }
            else
            {
                setting = DefaultMeasurementSetting.Create(ctype, config);
            }

            var measurement = MeasurementManger.CreateMeasurementInstance(
                _system, _group, itype, setting);

            if (measurement == null)
            {
                panel4.BackColor = Color.Red;
                AppFramework.Context.ShowConfirm($"初始仪器失败");
                return;
            }

            if (!measurement.Connect())
            {
                panel4.BackColor = Color.Red;
                AppFramework.Context.ShowConfirm($"连接仪器失败:{measurement.ErrorString}");
                measurement = null;
                return;
            }
            measurement.Disconnect();
            measurement = null;
            panel4.BackColor = Color.LimeGreen;

        }

        private bool GetConfig(string type, string data, out ICommunicatorConfigure config)
        {
            config = default(ICommunicatorConfigure);
            if (type == "NI4882Communicatior" || type == "NIVisaCommunicatior")
            {
                config = data.FromJsonString<UserControlGPIBSetting.GPIBSetting>().ToConfigure();
            }
            else if (type == "SerialPortCommunicatior")
            {
                config = data.FromJsonString<UserControlSerialPortSetting.SerialPortSetting>().ToConfigure();
            }
            else if (type == "LANCommunicatior")
            {
                config = data.FromJsonString<UserControlLANSetting.LANSetting>().ToConfigure();
            }
            else
                return false;

            return true;
        }

        public bool CreateMeasurementInstance(out IMeasurement measurement)
        {
            measurement = default(IMeasurement);

            var data = GetData();
            var itype = data["Instrument_Type"];
            var ctype = data["Instrument_Communicator_Type"];
            var cdata = data["Instrument_Communicator_Setting"];
            if (itype == "None")
                return true;

            IMeasurementSetting setting;
            ICommunicatorConfigure config;
            if (!GetConfig(ctype, cdata, out config))
            {
                return false;
            }

            if (_group == "PointOpticalSource" && itype == "GeneralRouterOpticalSource01")
            {
                var router = new Incht.MeasurementSystem.Instruments.Router.UC.FSW1U1x16SMFCPCRouter();
                router.Initialize(DefaultMeasurementSetting.Create(ctype, config));

                var wlSetting = new Dictionary<double, int[]>();

                setting = new GeneralRouterSetting()
                {
                    CustomMeasurementName = "点光源",
                    Router = router,
                    WaveLengthSetting = wlSetting
                };
            }
            else if (_group == "ISweptPolarizationController" && (itype == "PCU100SweptPolarizationController" || itype == "PCUSPU")) //PCU100
            {
                var deviceName = (this.Parent.Controls.Find("cbDeviceName", true).FirstOrDefault() as ComboBox).Text;
                setting = PCU100Setting.Create("PCU100", deviceName, config);
            }
            else
            {
                setting = DefaultMeasurementSetting.Create(ctype, config);
            }

            measurement = MeasurementManger.CreateMeasurementInstance(
                _system, _group, itype, setting);

            if (measurement == null)
                return false;

            return true;
        }

    }
}
