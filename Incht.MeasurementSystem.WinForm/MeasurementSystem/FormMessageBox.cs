using Incht.Windows;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Incht.WinForm.MeasurementSystem
{
    public partial class FormMessageBox : Form
    {
        public static int MessageBoxResult { private set; get; }
        public static string MessageBoxValue { private set; get; }
        private FormMessageBox()
        {
            InitializeComponent();
            MessageBoxResult = 0;
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            if (AppFramework.Context.MainForm.WindowState == FormWindowState.Minimized)
                AppFramework.Context.MainForm.WindowState = FormWindowState.Normal;
        }
        
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            //this.Left = Screen.PrimaryScreen.WorkingArea.Width - this.Width - 10;
            //this.Top = Screen.PrimaryScreen.WorkingArea.Height - this.Height - 10;
        }

        protected override void OnClosed(EventArgs e)
        {
            if (MessageBoxResult == 0)
                MessageBoxResult = 1;

            if (messbox.comboBox1.Visible)
            {
                if (messbox.comboBox1.DropDownStyle == ComboBoxStyle.DropDown)
                    MessageBoxValue = messbox.comboBox1.Text;
                else
                    MessageBoxValue = messbox.comboBox1.SelectedValue == null ? "" : messbox.comboBox1.SelectedValue.ToString();
            }

            base.OnClosed(e);
        }


        private void button1_Click(object sender, EventArgs e)
        {
            MessageBoxResult = 1;
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBoxResult = 2;
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBoxResult = 3;
            this.Close();
        }
        
        private static FormMessageBox messbox;

        public static void SetClose(int result = 1)
        {
            if (AppFramework.Context.MainForm.InvokeRequired)
            {
                AppFramework.Context.MainForm.Invoke(
                     new MethodInvoker(delegate
                    {
                        SetClose(result);
                    }));
                return;
            }
            if (!messbox.IsNormalState())
                return;
            MessageBoxResult = result;
            messbox.Close();
        }

        public static bool IsShowed()
        {
            if (!messbox.IsNormalState())
                return false;
            return true;
        }

        public static void SetShow(Form form, string title, string text, int showType, List<KeyValuePair<string, string>> source = null)
        {
            if (form == null)
                form = AppFramework.Context.MainForm;

            if (AppFramework.Context.MainForm.InvokeRequired)
            {
                AppFramework.Context.MainForm.Invoke(
                    new MethodInvoker(delegate
                    {
                        SetShow(form, title, text, showType, source);
                    })
                );
                return;
            }

            messbox = new FormMessageBox() { Text = title };
            messbox.label1.Text = text;
            messbox.StartPosition = FormStartPosition.CenterScreen;
            messbox.Icon = form.Icon;
            messbox.ShowInTaskbar = false;
            if (source != null)
            {
                messbox.comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
                messbox.comboBox1.DisplayMember = "Value";
                messbox.comboBox1.ValueMember = "Key";
                messbox.comboBox1.DataSource = source;
                messbox.comboBox1.Visible = true;

                if (messbox.comboBox1.Items.Count > 0)
                    messbox.comboBox1.SelectedIndex = 0;
            }

            switch (showType)
            {
                case 0:
                    messbox.label1.ForeColor = Color.Black;
                    break;
                case 1: //成功提示
                    messbox.label1.ForeColor = Color.White;
                    messbox.BackColor = Color.LimeGreen;

                    messbox.button1.Visible = true;
                    messbox.button1.Text = "确定";
                    messbox.button2.Visible = false;
                    messbox.button3.Visible = false;
                    break;
                case 2: //失败提示
                    messbox.label1.ForeColor = Color.White;
                    messbox.BackColor = Color.Red;

                    messbox.button1.Visible = true;
                    messbox.button1.Text = "继续测试";
                    messbox.button2.Visible = true;
                    messbox.button2.Text = "停止测试";
                    messbox.button3.Visible = true;
                    messbox.button3.Text = "重新测试";
                    break;
                case 3: //失败可不可重新测试
                    messbox.label1.ForeColor = Color.White;
                    messbox.BackColor = Color.Red;
                    messbox.button1.Visible = true;
                    messbox.button1.Text = "继续测试";
                    messbox.button2.Visible = true;
                    messbox.button2.Text = "停止测试";
                    messbox.button3.Visible = false;
                    break;
                case 4: //失败只能停止测试
                    messbox.label1.ForeColor = Color.White;
                    messbox.BackColor = Color.Red;
                    messbox.button1.Visible = false;
                    messbox.button2.Visible = true;
                    messbox.button2.Text = "停止测试";
                    messbox.button3.Visible = false;
                    break;
                case 10: //可编辑选择框
                    messbox.label1.ForeColor = Color.Black;

                    messbox.button1.Visible = true;
                    messbox.button1.Text = "确定";
                    messbox.button2.Visible = false;
                    messbox.button3.Visible = false;

                    messbox.comboBox1.DropDownStyle = ComboBoxStyle.DropDown;
                    messbox.comboBox1.Visible = true;
                    break;
                default:
                    return;
            }

            MessageBoxResult = 0;
            MessageBoxValue = "";
            messbox.Show(form);
        }
        
    }
}
