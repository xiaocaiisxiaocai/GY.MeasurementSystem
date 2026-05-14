using Incht.Windows;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Incht.WinForm.PrintReportSystem
{
    public partial class FormExpandDataModify : Form
    {
        public BindingList<KeyValuePair<string, string>> Exdata;
        public string Key
        {
            get
            {
                return textBox1.Text;
            }
            set
            {
                textBox1.Text = value;
            }
        }

        public string Value
        {
            get
            {
                return textBox2.Text;
            }
            set
            {
                textBox2.Text = value;
            }
        }
        public FormExpandDataModify()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                AppFramework.Context.ShowError("请输入Key");
                return;
            }
            if (string.IsNullOrEmpty(textBox2.Text))
            {
                AppFramework.Context.ShowError("请输入Value");
                return;
            }

            var data = Exdata.ToDictionary(k => k.Key, v => v.Value);

            if (data.ContainsKey(textBox1.Text))
            {
                Exdata.Remove(Exdata.FirstOrDefault(q => q.Key == textBox1.Text));
            }
            Exdata.Add(new KeyValuePair<string, string>(textBox1.Text, textBox2.Text));
            Exdata.ResetBindings();
            this.Close();
        }
    }
}
