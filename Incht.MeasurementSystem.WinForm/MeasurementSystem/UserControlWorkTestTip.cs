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
    public partial class UserControlWorkTestTip : UserControl
    {
        public UserControlWorkTestTip()
        {
            InitializeComponent();
        }
        
        public void SetMessage(int msgType, string MsgString, int progressValue)
        {
            if (msgType > 5 || msgType < 0)
                msgType = -1;

            if (msgType == 5)
            {
                userControlSweepProgress1.Visible = true;
                messageLabel1.Visible = false;
                userControlSweepProgress1.ShowSweepProgress(MsgString, progressValue);
            }
            else if (msgType > -1)
            {
                this.Visible = true;
                userControlSweepProgress1.Visible = false;
                messageLabel1.Visible = true;
                messageLabel1.SetMessage(msgType, MsgString);
            }
            else
            {
                this.Visible = false;
            }
        }
    }
}
