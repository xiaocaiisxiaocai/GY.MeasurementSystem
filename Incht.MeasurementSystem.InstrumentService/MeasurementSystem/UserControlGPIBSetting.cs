using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Incht.MeasurementSystem.Instruments.Communicator.GeneralPurposeInterfaceBus;
using Incht.Windows.Mvvm;
using Incht.MeasurementSystem.Instruments.Communicator;
using Incht.Common.Extensions;
using Incht.MeasurementSystem.Instruments;

namespace Incht.WinForm.MeasurementSystem
{
    public partial class UserControlGPIBSetting : UserControl, ICommunicatorUI
    {
        public class GPIBSetting : NotifyModel, ICommunicatorUIConfig
        {
            public virtual int BoardId { set; get; } = 0;
            public virtual int PrimaryAddress { set; get; } = 2;
            public virtual GPIBType GPIBType { set; get; } = GPIBType.NIVisa;

            public ICommunicatorConfigure ToConfigure()
            {
                return new GPIBConfigure()
                {
                    BoardId = this.BoardId,
                    PrimaryAddress = this.PrimaryAddress,
                    GPIBType = this.GPIBType
                };
            }
        }

        private readonly ViewModel<GPIBSetting> vm;
        public UserControlGPIBSetting()
        {
            InitializeComponent();
            vm = ViewModel<GPIBSetting>.Create();
            
            vm.EditorFor(numericUpDown1, m => m.BoardId, c => c.Value);
            vm.EditorFor(numericUpDown2, m => m.PrimaryAddress, c => c.Value);
        }

        public bool SetData(string data)
        {
            var config = data.FromJsonString<GPIBSetting>();
            vm.Model.BoardId = config.BoardId;
            vm.Model.PrimaryAddress = config.PrimaryAddress;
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
