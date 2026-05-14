using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Incht.Windows.Mvvm;
using Incht.MeasurementSystem.Instruments.Communicator.TCPIP;
using Incht.MeasurementSystem.Instruments.Communicator;
using Incht.Common.Extensions;
using Incht.MeasurementSystem.Instruments;

namespace Incht.WinForm.MeasurementSystem
{
    public partial class UserControlLANSetting : UserControl, ICommunicatorUI
    {
        public class LANSetting : NotifyModel, ICommunicatorUIConfig
        {
            public virtual string IPAdress { set; get; } = "127.0.0.1";
            public virtual int Port { set; get; } = 5000;

            public ICommunicatorConfigure ToConfigure()
            {
                return new LANConfigure()
                {
                    IPAdress = this.IPAdress,
                    Port = this.Port
                };
            }
        }
        private readonly ViewModel<LANSetting> vm;

        public UserControlLANSetting()
        {
            InitializeComponent();
            vm = ViewModel<LANSetting>.Create();

            vm.EditorFor(textBox1, m => m.IPAdress, c => c.Text);
            vm.EditorFor(numericUpDown1, m => m.Port, c => c.Value);
        }

        public bool SetData(string data)
        {
            var config = data.FromJsonString<LANSetting>();
            vm.Model.IPAdress = config.IPAdress;
            vm.Model.Port = config.Port;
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
