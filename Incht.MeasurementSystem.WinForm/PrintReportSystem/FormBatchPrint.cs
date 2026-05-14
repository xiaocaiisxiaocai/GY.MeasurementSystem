using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Incht.Common.Extensions;
using Incht.Windows;

namespace Incht.WinForm.PrintReportSystem
{
    public partial class FormBatchPrint : Form
    {
        private Action<string[]> printCallback;

        public void RegisterCallback(Action<string[]> callback)
        {
            printCallback = callback;
        }

        public FormBatchPrint()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                AppFramework.Context.ShowConfirm("请输入SN号码");
                return;
            }

            var sns = textBox1.Text.Split("\r\n").Where(q=>!string.IsNullOrEmpty(q.Trim())).ToArray();
            if(sns.Length < 1)
            {
                AppFramework.Context.ShowConfirm("请输入SN号码");
                return;
            }
            printCallback?.Invoke(sns);
            this.Close();
        }
    }
}
