using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace Incht.WinForm.MeasurementSystem
{
    [ComVisible(true)]
    public class MessageLabel : Label
    {
        public MessageLabel()
        {
            this.SuspendLayout();
            this.BackColor = Color.DeepSkyBlue;
            this.Font = new Font("微软雅黑", 15F);
            this.ForeColor = Color.White;
            this.Margin = new Padding(4, 0, 4, 0);
            this.MinimumSize = new Size(0, 50);
            this.Size = new Size(100, 120);
            this.Text = "消息控件";
            this.TextAlign = ContentAlignment.MiddleCenter;
            this.ResumeLayout(false);
        }

        private static readonly Color[] colorList = new Color[] { Color.DeepSkyBlue, Color.LimeGreen, Color.Red, Color.DeepSkyBlue, Color.Orange };

        public void SetMessage(int msgType, string MsgString)
        {
            if (msgType >= colorList.Length || msgType < 0)
                msgType = 0;

            this.BackColor = colorList[msgType];
            this.Text = MsgString;
        }
    }
}
