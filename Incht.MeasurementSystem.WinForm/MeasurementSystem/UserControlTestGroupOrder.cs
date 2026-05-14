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
    public partial class UserControlTestGroupOrder : UserControl
    {
        public UserControlTestGroupOrder()
        {
            InitializeComponent();
            numericUpDown1.ValueChanged += NumericUpDown_ValueChanged;
            numericUpDown2.ValueChanged += NumericUpDown_ValueChanged;
        }

        private void NumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            base.Text = (
                numericUpDown1.Value * SystemGroupSetting.TempGroupDivide +
                numericUpDown2.Value).ToString();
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
                var order = 0;
                var temp = Math.DivRem(v, SystemGroupSetting.TempGroupDivide, out order);
                numericUpDown1.Value = temp;
                numericUpDown2.Value = order;
                base.Text = v.ToString();
            }
        }
    }
}
