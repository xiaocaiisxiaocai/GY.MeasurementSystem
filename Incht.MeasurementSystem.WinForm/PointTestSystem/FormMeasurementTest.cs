using Incht.BusinessLogic.Model;
using Incht.Common.Extensions;
using Incht.MeasurementSystem.Framework.WorkTask;
using Incht.Windows;
using Incht.WinForm.Framework;
using Incht.WinForm.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace Incht.WinForm.PointTestSystem
{
    public partial class FormMeasurementTest : Form
    {
        private readonly ReferencesProcess referencesProcess;
        private readonly MeasurementProcess measurementProcess;
        private readonly MeasurementController measurementController;
        private readonly MeasurementJobInformation measurementJob;
        private UserControlPointTestSystem[] testSystemControls;
        private bool _exit = false;
        private Stopwatch timeTick = Stopwatch.StartNew();

        public FormMeasurementTest()
        {
            this.InitializeComponent();
            this.Text = Program.SystemData.Setting.Profile.AppTitle + " - 测试作业";
            this.btReferencecs.Image = StaticImage.Referencecs;
            this.measurementJob = new MeasurementJobInformation();
            this.measurementController = new MeasurementController();
            this.referencesProcess = new ReferencesProcess();
            this.measurementProcess = new MeasurementProcess();
            this.referencesProcess.ProcessError += (EventHandler<UnhandledExceptionEventArgs>)((o, e) => AppFramework.Context.Execute((Action)(() => AppFramework.Context.ShowError(e.ExceptionObject.ToString(), "归零错误"))));
            this.measurementProcess.ProcessError += (EventHandler<UnhandledExceptionEventArgs>)((o, e) => AppFramework.Context.Execute((Action)(() => AppFramework.Context.ShowError(e.ExceptionObject.ToString(), "测试错误"))));
            this.measurementProcess.ProcessStart += (EventHandler)((o, e) =>
            {
                this.btReferencecs.Enabled = false;
                this.btStart.Image = (Image)Resources.stop_64;
                this.btStart.Text = "       停止测试";
                this.tslMsg.Text = "正在测试产品...";
            });
            this.measurementProcess.ProcessStop += (EventHandler)((o, e) =>
            {
                this.btReferencecs.Enabled = true;
                this.btStart.Image = (Image)Resources.Start_64;
                this.btStart.Text = "       开始测试";
                this.tslMsg.Text = "就绪";
                if (this.testSystemControls == null)
                    return;
                foreach (UserControlPointTestSystem testSystemControl in this.testSystemControls)
                    testSystemControl.SetStop();
            });
        }

        private void ReferencesMonitoring_Tick(object sender, EventArgs e)
        {
            if (this.timeTick.Elapsed.Seconds > 30)
            {
                double num = DateTime.Now.Subtract(this.measurementJob.WorkInfo.LoginDateTime).TotalHours;
                this.toolStripStatusLabel1.Text = string.Format("测试耗时：{0:F2}h", (object)num);
                if (num < 1.0)
                    num = 1.0;
                this.toolStripStatusLabel3.Text = string.Format("效率：{0:F0}PCS/h", (object)((double)(this.measurementProcess.PassCount + this.measurementProcess.FailCount) / num));
                this.timeTick.Restart();
            }
            if (this.measurementProcess.IsRunning && this.testSystemControls != null)
            {
                foreach (UserControlPointTestSystem testSystemControl in this.testSystemControls)
                    testSystemControl.UpdateTestTime();
            }
            if (this.referencesProcess.IsRunning || this.measurementProcess.IsRunning)
                return;
            double referenceTimeOutCount = this.measurementJob.ReferenceData.GetReferenceTimeOutCount(Program.SystemData.Setting.Profile.ReferencesTimeOut);
            if (referenceTimeOutCount > 0.0)
            {
                if (!this.btStart.Enabled)
                    this.btStart.Enabled = true;
                this.toolStripStatusLabel2.Text = string.Format("归零有效期：{0:F0}分钟", (object)referenceTimeOutCount);
            }
            else
            {
                if (!this.btStart.Enabled)
                    this.btStart.Enabled = false;
                this.toolStripStatusLabel2.Text = "归零有效期：已过期";
            }
        }

        public void LoadWorkInfo(
          string operatorID,
          string workOrderID,
          Guid productID,
          Guid stationID,
          Guid specID)
        {
            this.Cursor = Cursors.WaitCursor;
            ThreadPool.QueueUserWorkItem((WaitCallback)(o =>
            {
                this.SetStatusMessage(0, "正在初始化仪器...");
                if (!this.measurementController.Initialize())
                {
                    this.Hide();
                    AppFramework.Context.ShowError(this.measurementController.ErrorString, "初始仪器失败");
                    this._exit = true;
                    this.Close();
                }
                this.SetStatusMessage(0, "正在初始化工单...");
                if (!this.measurementJob.Login(operatorID, workOrderID, productID, stationID, specID))
                {
                    this.Hide();
                    AppFramework.Context.ShowError("初始化工单失败", "初始化工单失败");
                    this._exit = true;
                    this.Close();
                }
                this.SetStatusMessage(0, "正在初始化测试引擎...");
                this.measurementProcess.Register(this.measurementController, this.measurementJob);
                this.measurementProcess.RegisterCallback(new Action<DateTime, int, int, string, Guid, string, string, int>(this.SetTestInfo), new Action<string>(this.ShowStatus), new Action<int, int, string, int>(this.ShowWorkMessage), new Action<double, int, string>(this.SetReadingInfo), new Action<string, string, string>(this.SetReadingData));
                List<double> wls = new List<double>();
                List<int> chs = new List<int>();
                foreach (WorkInfoSpecItem workInfoSpecItem in this.measurementJob.SpecData.WorkInfoSpecItems)
                {
                    if (workInfoSpecItem.TestSetting.IsDouble())
                    {
                        double num = workInfoSpecItem.TestSetting.CastTo<double>(1550.0);
                        int portSetting = workInfoSpecItem.PortSetting;
                        if (!wls.Contains(num))
                            wls.Add(num);
                        if (portSetting != 0 && !chs.Contains(portSetting))
                            chs.Add(portSetting);
                    }
                }
                this.SetStatusMessage(0, "正在初始化界面...");
                AppFramework.Context.Execute((Action)(() =>
                {
                    this.tbProductType.Text = this.measurementJob.ProductType.ProductTypeName;
                    this.tbStationName.Text = this.measurementJob.StationInfo.StationName;
                    this.tbProductName.Text = this.measurementJob.ProductInfo.ProductName;
                    this.tbSeqName.Text = this.measurementJob.SpecData.SeqName;
                    this.tbOperatro.Text = this.measurementJob.WorkInfo.WorkInfoOperator;
                    this.lbPassQty.Text = this.measurementProcess.PassCount.ToString();
                    this.lbFailQty.Text = this.measurementProcess.FailCount.ToString();
                    int simultaneousNumber = Program.SystemData.Setting.Profile.SimultaneousNumber;
                    this.testSystemControls = new UserControlPointTestSystem[simultaneousNumber];
                    for (int index = 0; index < simultaneousNumber; ++index)
                    {
                        TabPage tabPage = new TabPage()
                        {
                            Name = Guid.NewGuid().ToString(),
                            Text = simultaneousNumber == 1 ? "产品测试" : string.Format("产品{0}测试", (object)(index + 1))
                        };
                        UserControlPointTestSystem controlPointTestSystem = new UserControlPointTestSystem()
                        {
                            Name = Guid.NewGuid().ToString(),
                            Dock = DockStyle.Fill,
                            Enabled = false
                        };
                        tabPage.Controls.Add((Control)controlPointTestSystem);
                        this.tabControl1.TabPages.Add(tabPage);
                        if (this.measurementJob.ReferenceData.GetReferenceTimeOutCount(Program.SystemData.Setting.Profile.ReferencesTimeOut) > 0.0)
                            controlPointTestSystem.SetMessage(3, "请扫描SN开始测试", 0);
                        else
                            controlPointTestSystem.SetMessage(3, "请先获取归零值...", 0);
                        controlPointTestSystem.SetSetting(this.measurementJob.SpecData.TempSetting, wls, chs);
                        foreach (WorkInfoSpecItem workInfoSpecItem in this.measurementJob.SpecData.WorkInfoSpecItems)
                            controlPointTestSystem.AddTestInfoRow(workInfoSpecItem);
                        controlPointTestSystem.Register(new Action<double, int, string>(this.measurementProcess.SetReadingInfo));
                        controlPointTestSystem.Enabled = true;
                        this.testSystemControls[index] = controlPointTestSystem;
                    }
                    this.btReferencecs.Enabled = true;
                    this.referencesMonitoring.Start();
                    this.Cursor = Cursors.Default;
                    this.testSystemControls[0].SetFocus();
                    this.SetStatusMessage(0, "就绪");
                }));
            }));
        }

        public void SetStatusMessage(int type, string msg)
        {
            AppFramework.Context.Execute((Action)(() =>
            {
                switch (type)
                {
                    case 1:
                        this.tslMsg.ForeColor = Color.LimeGreen;
                        break;
                    case 2:
                        this.tslMsg.ForeColor = Color.Red;
                        break;
                    default:
                        this.tslMsg.ForeColor = Color.Black;
                        break;
                }
                this.tslMsg.Text = msg;
            }));
        }

        private void SetReadingInfo(double wl, int ch, string unit)
        {
            AppFramework.Context.Execute((Action)(() =>
            {
                if (this.testSystemControls == null)
                    return;
                foreach (UserControlPointTestSystem testSystemControl in this.testSystemControls)
                    testSystemControl.SetReadingInfo(wl, ch, unit);
            }));
        }

        private void SetReadingData(string value, string max, string min)
        {
            AppFramework.Context.Execute((Action)(() =>
            {
                if (this.testSystemControls == null)
                    return;
                foreach (UserControlPointTestSystem testSystemControl in this.testSystemControls)
                    testSystemControl.SetReadingData(value, max, min);
            }));
        }

        private void SetTestInfo(
          DateTime date,
          int channel,
          int port,
          string type,
          Guid testID,
          string value1,
          string value2,
          int result)
        {
            AppFramework.Context.Execute((Action)(() => this.testSystemControls[channel].SetTestInfo(date, port, type, testID, value1, value2, result)));
        }

        private void ShowWorkMessage(int channel, int type, string error, int prg)
        {
            AppFramework.Context.Execute((Action)(() =>
            {
                if (type < 3)
                {
                    this.lbPassQty.Text = this.measurementProcess.PassCount.ToString();
                    this.lbFailQty.Text = this.measurementProcess.FailCount.ToString();
                }
                this.testSystemControls[channel].SetMessage(type, error, prg);
            }));
        }

        private void ShowStatus(string status)
        {
            AppFramework.Context.Execute((Action)(() => this.tslMsg.Text = status));
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            TestSystemTypeSetting.LoadSystem(1);
            this.referencesMonitoring.Enabled = false;
            if (this.measurementJob != null)
                this.measurementJob.Logout();
            if (this.referencesProcess != null)
                this.referencesProcess.StopProcess();
            if (this.measurementProcess != null)
                this.measurementProcess.StopProcess();
            if (this.measurementController == null)
                return;
            this.measurementController.Disconnect();
            this.measurementController.Dispose();
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            if (this.referencesProcess.IsRunning || this.measurementProcess.IsRunning)
            {
                e.Cancel = true;
                AppFramework.Context.ShowError("必须先停止测试才可以退出", "退出");
            }
            else if (!this._exit && !AppFramework.Context.ShowConfirm("是否退出当前测试作业？\n按[确认]确认退出,按[取消]继续作业。", "退出系统"))
                e.Cancel = true;
            else
                base.OnClosing(e);
        }

        private void btReferencecs_Click(object sender, EventArgs e)
        {
            if (this.testSystemControls == null || this.testSystemControls.Length < 1)
                return;
            bool[] flagArray = new bool[this.testSystemControls.Length];
            for (int index = 0; index < this.testSystemControls.Length; ++index)
                flagArray[index] = this.testSystemControls[index].EnableChannel;
            FormReferencecs formReferencecs = new FormReferencecs();
            formReferencecs.ShowInTaskbar = false;
            formReferencecs.Icon = this.Icon;
            formReferencecs.referencesProcess = this.referencesProcess;
            formReferencecs.measurementProcess = this.measurementProcess;
            formReferencecs.enableTestChannel = flagArray;
            int num = (int)formReferencecs.ShowDialog((IWin32Window)this);
        }

        private void btStart_Click(object sender, EventArgs e)
        {
            this.measurementProcess.OnlySave = this.chkOnlySave.Checked;
            if (this.referencesProcess.IsRunning)
                AppFramework.Context.ShowError("必须先停止归零再进行测试", "开始测试");
            else if (this.measurementProcess.IsRunning)
            {
                if (!AppFramework.Context.ShowConfirm("是否终止这次测试？", "停止测试"))
                    return;
                this.measurementProcess.StopProcess();
            }
            else
            {
                Dictionary<int, string> sns = new Dictionary<int, string>();
                for (int key = 0; key < this.testSystemControls.Length; ++key)
                {
                    if (this.testSystemControls[key].EnableChannel)
                    {
                        string upper = this.testSystemControls[key].SerialNumber.Trim().ToUpper();
                        if (string.IsNullOrEmpty(upper))
                        {
                            if (Program.SystemData.Setting.Profile.SimultaneousNumber > 1)
                                AppFramework.Context.ShowError(string.Format("请输入产品{0}的SN,如果不需要测试该通道请将[启用测试]取消勾选", (object)(key + 1)), "开始测试");
                            else
                                AppFramework.Context.ShowError("请输入产品SN,才可以测试");
                            this.testSystemControls[key].SetMessage(3, "请输入产品SN", 0);
                            this.testSystemControls[key].SetFocus();
                            return;
                        }
                        sns[key] = upper;
                        this.testSystemControls[key].ClearRowData();
                    }
                }
                this.measurementProcess.SetMeasurementSetting(false, DateTime.Now, 0, sns);
                foreach (IMeasurementTask measurementTask in this.measurementProcess.MeasurementTasks)
                    this.testSystemControls[measurementTask.TestOrderID].SetStart(measurementTask.StartTime);
                this.SetReadingData("-", "-", "-");
                this.measurementProcess.RunProcess();
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.tabControl1.SelectedIndex >= 0)
                ;
        }

        private void chkOnlySave_Click(object sender, EventArgs e)
        {
            measurementProcess.OnlySave = (sender as CheckBox).Checked;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            measurementProcess.OnlySave = chkOnlySave.Checked;
            this.measurementProcess.Print();
        }
    }
}
