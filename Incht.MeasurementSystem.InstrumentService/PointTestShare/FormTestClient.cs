using Incht.MeasurementSystem.Instruments.ShareScheduler;
using Incht.MeasurementSystem.Instruments.ShareScheduler.PointTest;
using Incht.MeasurementSystem.Instruments.ShareScheduler.PointTest.Commands.Data;
using Incht.Windows;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Incht.MeasurementSystem.InstrumentService.PointTestShare
{
    public partial class FormTestClient : Form
    {
        private IShareClient<PointTestClientController> client;
        public FormTestClient()
        {
            InitializeComponent();
            
            var id = "TestClient_" + Guid.NewGuid().ToString("N");
            client = new ShareClient<PointTestClientController>();
            client.Controller.RegisterCallback(AddMessage);
            textBox1.Text = id;
        }

        // <summary>
        /// 添加日志消息
        /// </summary>
        /// <param name="msg"></param>
        private void AddMessage(string msg)
        {
            if (this.IsDisposed)
                return;
            AppFramework.Context.Execute(
                  new Action(() =>
                  {
                      if (textBox2.Lines.Length > 500)
                          textBox2.Clear();
                      textBox2.AppendText($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {msg}\r\n");
                      textBox2.ScrollToCaret();
                  }));
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (client.IsConnected)
            {
                if (!AppFramework.Context.ShowConfirm("是否断开服务器连接?"))
                    return;
                
                client.Controller.StopTest();

                panel1.Enabled = false;
                button3.Text = "连接服务";

                client.Disconnect();
                AddMessage("断开连接");
                return;
            }

            client.Initialize(
                new MeasurementSystem.Instruments.Communicator.TCPIP.LANConfigure()
                {
                    IPAdress = textBox3.Text,
                    Port = (int)numericUpDown2.Value
                });
            if (client.Connect())
            {
                panel1.Enabled = true;
                button3.Text = "断开服务";
                AddMessage("连接成功");
            }
            else
            {
                AddMessage(client.ErrorString);
                button3.Text = "连接服务";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            var wl = (double)numericUpDown1.Value;
            var id = (int)numericUpDown3.Value;
            var rate = (double)numericUpDown5.Value;
            var wait = (int)numericUpDown4.Value;
            new TaskFactory().StartNew(new Action(() =>
            {
                if (!client.Controller.StartTest(id, wl, rate))
                {
                    SetStatus(client.ErrorString);
                    AppFramework.Context.Execute(() =>
                    {
                        button1.Enabled = true;
                    });
                    return;
                }
                SetStatus("等待测试");
                var status = QueueStatus.InQueue;
                while (status == QueueStatus.InQueue)
                {
                    System.Threading.Thread.Sleep(10);
                    status = client.Controller.GetTestStatus();
                }
                switch (status)
                {
                    case QueueStatus.Closed:
                        SetStatus("服务测试已经停止");
                        client.Controller.StopTest();
                        AppFramework.Context.Execute(() =>
                        {
                            button1.Enabled = true;
                        });
                        return;
                    case QueueStatus.Error:
                        SetStatus(client.ErrorString);
                        client.Controller.StopTest();
                        AppFramework.Context.Execute(() =>
                        {
                            button1.Enabled = true;
                        });
                        return;
                }

                SetStatus("正在测试");
                System.Threading.Thread.Sleep(wait);
                client.Controller.StopTest();
                SetStatus("停止测试");
                AppFramework.Context.Execute(() =>
                {
                    button1.Enabled = true;
                });
            }));
        }

        private void SetStatus(string msg)
        {
            AppFramework.Context.Execute(() =>
            {
                label4.Text = msg;
            });
        }
    }
}
