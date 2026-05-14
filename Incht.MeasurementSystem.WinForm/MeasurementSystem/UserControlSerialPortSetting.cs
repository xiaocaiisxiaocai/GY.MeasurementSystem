using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Incht.MeasurementSystem.Instruments.Communicator.SerialPorts;
using Incht.Windows.Mvvm;
using Incht.Common.Extensions;
using Incht.MeasurementSystem.Instruments.Communicator;
using Incht.Windows;
using Incht.MeasurementSystem.Instruments;

namespace Incht.WinForm.MeasurementSystem
{
    public partial class UserControlSerialPortSetting : UserControl, ICommunicatorUI
    {
        public class SerialPortSetting : NotifyModel, ICommunicatorUIConfig
        {
            public virtual string PortName { set; get; } = "COM3";
            public virtual int BaudRate { set; get; } = 115200;

            public ICommunicatorConfigure ToConfigure()
            {
                return new SerialPortConfigure()
                {
                    PortName = this.PortName,
                    BaudRate = this.BaudRate
                };
            }
        }

        private readonly ViewModel<SerialPortSetting> vm;
        private readonly BindingList<KeyValuePair<string, string>> portsSource;
        public UserControlSerialPortSetting()
        {
            InitializeComponent();
            vm = ViewModel<SerialPortSetting>.Create();

            portsSource = new BindingList<KeyValuePair<string, string>>();
            Framework.UIHelper.ComplateSerialPortNames(portsSource);
         
            comboBox1.BindingDataSource(portsSource);
            var baudRateSource = new List<KeyValuePair<int, string>>();
            Framework.UIHelper.ComplateSerialPortBaudRate(baudRateSource);
            comboBox2.BindingDataSource(baudRateSource);
            comboBox2.SelectedValue = 115200;

            vm.EditorFor(comboBox1, m => m.PortName, c => c.SelectedValue);
            vm.EditorFor(comboBox2, m => m.BaudRate, c => c.SelectedValue);
        }
        
        public bool SetData(string data)
        {
            var config = data.FromJsonString<SerialPortSetting>();
            if (!portsSource.Any(q => q.Key == config.PortName))
                portsSource.Add(new KeyValuePair<string, string>(config.PortName, config.PortName + "(未连接)"));

            vm.Model.PortName = config.PortName;
            vm.Model.BaudRate = config.BaudRate;

            return true;
        }

        public string GetData()
        {
            return vm.Model.ToJsonString();
        }

        public ICommunicatorUIConfig GetUIConfig()
        {
            return vm.Model;
        }
        public ICommunicatorConfigure GetConfig()
        {
            return vm.Model.ToConfigure();
        }
    }
}
