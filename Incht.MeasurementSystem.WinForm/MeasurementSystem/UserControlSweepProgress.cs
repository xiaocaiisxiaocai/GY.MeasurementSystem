using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Incht.WinForm.MeasurementSystem
{
    public partial class UserControlSweepProgress : UserControl
    {
        public UserControlSweepProgress()
        {
            InitializeComponent();
        }

        public void ShowSweepProgress(string text, int progressValue)
        {
            lbText.Text = text;
            if (progressValue > pbTestinfo.Maximum)
                progressValue = pbTestinfo.Maximum;
            if (progressValue < pbTestinfo.Minimum)
                progressValue = pbTestinfo.Minimum;
            pbTestinfo.Value = progressValue;
        }
    }
}
