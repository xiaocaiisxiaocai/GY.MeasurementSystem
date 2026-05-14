using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Incht.MeasurementSystem.Framework.BaseSettings;
using Incht.Common.Extensions;

namespace Incht.WinForm.MeasurementSystem
{
    public partial class UserControlPortSetting : UserControl
    {
        public UserControlPortSetting()
        {
            InitializeComponent();
            numericUpDown1.ValueChanged += NumericUpDown_ValueChanged;
            numericUpDown2.ValueChanged += NumericUpDown_ValueChanged;
            numericUpDown3.ValueChanged += NumericUpDown_ValueChanged;
            numericUpDown4.ValueChanged += NumericUpDown_ValueChanged;
        }

        private void NumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            base.Text = (
                numericUpDown1.Value * TestPortSetting.DataDivide +
                numericUpDown2.Value * TestPortSetting.SwitchDivide +
                numericUpDown3.Value * TestPortSetting.DeviceDivide +
                numericUpDown4.Value).ToString();
        }
        
        public override string Text
        {
            get
            {
                return base.Text;
            }

            set
            {
                var v = value.CastTo(0);
                var setting = TestPortSetting.Get(v);
                numericUpDown1.Value = setting.DataID;
                numericUpDown2.Value = setting.SwitchID;
                numericUpDown3.Value = setting.DeviceID;
                numericUpDown4.Value = setting.ChannelID;
                base.Text = v.ToString();
            }
        }
    }
}
