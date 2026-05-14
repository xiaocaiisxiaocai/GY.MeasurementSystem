using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Incht.Common.Extensions;

namespace Incht.WinForm.MeasurementSystem
{
    public partial class UserControlTempSettting : UserControl
    {
        public UserControlTempSettting()
        {
            InitializeComponent();
        }

        private readonly List<string> tempSetting = new List<string>();
        private readonly List<TextBox> textBoxs = new List<TextBox>();
        public void SetSetting(int type, params string[] setting)
        {
            if (setting == null || setting.Length < 1)
                return;
            tempSetting.Clear();
            textBoxs.Clear();
            tempSetting.AddRange(setting);
            for (int i = 0; i < tempSetting.Count; i++)
            {
                var label = new Label()
                {
                    Name = $"label{i}",
                    Text = tempSetting[i],
                    Left = 0,
                    Top = 4,
                    AutoSize = true,
                };
                this.Controls.Add(label);
                var textBox = new TextBox()
                {
                    Name = $"textBox{i}",
                    Width = 50,
                    Left = label.Width + 10,
                    Top = 0,
                };
                this.Controls.Add(textBox);
                textBoxs.Add(textBox);

                if (type == 0)
                {
                    var height = Math.Max(label.Height, textBox.Height) + 5;
                    label.Top += i * height;
                    textBox.Top += i * height;
                }
                else
                {
                    var width = label.Width + textBox.Width + 20;
                    label.Left += i * width;
                    textBox.Left += i * width;
                }
            }

        }

        public bool SetValue(string value)
        {
            var val = value.Split(",");
            if (val == null || val.Length < 1 || val.Length > tempSetting.Count)
                return false;

            for (int i = 0; i < val.Length; i++)
            {
                textBoxs[i].Text = val[i];
            }
            return true;
        }

        public string GetValue()
        {
            var value = new List<string>();
            foreach (var textBox in textBoxs)
            {
                value.Add(textBox.Text);
            }
            return string.Join(",", value) ;
        }
    }
}
