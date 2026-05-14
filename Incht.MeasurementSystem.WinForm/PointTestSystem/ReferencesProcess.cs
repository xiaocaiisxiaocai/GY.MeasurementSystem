using Incht.BusinessLogic.DomainModel;
using Incht.BusinessLogic.Model;
using Incht.Common.Extensions;
using Incht.MeasurementSystem.Framework.BaseSettings;
using Incht.MeasurementSystem.Framework.WorkTask;
using Incht.MeasurementSystem.Instruments;
using Incht.Windows;
using Incht.WinForm.Framework;
using Incht.WinForm.MeasurementSystem;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace Incht.WinForm.PointTestSystem
{
    internal class ReferencesProcess : ProcessBase
    {
        private Form refForm;
        private Action<Guid, string, string, int> testResultCallback;
        private Action<double, int> testInfoCallback;
        private Action<string> readingCallback;
        private double currentWavelength = double.MinValue;
        private int currentChannel = int.MinValue;
        private bool pdlReferces = false;
        private string recordFile = "ReferenceRecord.json";

        public MeasurementController MeasurementController { private set; get; }

        public MeasurementJobInformation MeasurementJob { private set; get; }

        public List<ReferenceTestItem> TestItems { private set; get; }

        public Guid[] TestTypes { private set; get; }

        public Dictionary<int, Dictionary<double, List<KeyValuePair<DateTime, double>>>> ReferenceRecord { private set; get; }

        public List<double> Wavelengths { private set; get; }

        public List<int> Channels { private set; get; }

        public ReferencesProcess()
        {
            this.TestItems = new List<ReferenceTestItem>();
            this.ProcessItems.Add(new ProcessBase.TestItemSetting()
            {
                ItemID = Guid.NewGuid(),
                ItemName = "连接仪器",
                ItemAction = new Action(this.ConnectAction)
            });
            this.ProcessItems.Add(new ProcessBase.TestItemSetting()
            {
                ItemID = Guid.NewGuid(),
                ItemName = "获取IL Reference",
                ItemAction = new Action(this.Test1Action)
            });
            this.ProcessItems.Add(new ProcessBase.TestItemSetting()
            {
                ItemID = Guid.NewGuid(),
                ItemName = "获取RL Reference",
                ItemAction = new Action(this.Test2Action)
            });
            this.ProcessItems.Add(new ProcessBase.TestItemSetting()
            {
                ItemID = Guid.NewGuid(),
                ItemName = "保存Reference",
                ItemAction = new Action(this.SaveAction)
            });
            this.TestTypes = this.ProcessItems.Select<ProcessBase.TestItemSetting, Guid>((Func<ProcessBase.TestItemSetting, Guid>)(q => q.ItemID)).ToArray<Guid>();
            this.Wavelengths = new List<double>();
            this.Channels = new List<int>();
            this.LoadReferenceRecord();
        }

        private void LoadReferenceRecord()
        {
            if (!File.Exists(this.recordFile))
                this.ReferenceRecord = new Dictionary<int, Dictionary<double, List<KeyValuePair<DateTime, double>>>>();
            else
                this.ReferenceRecord = File.ReadAllText(this.recordFile).FromJsonString<Dictionary<int, Dictionary<double, List<KeyValuePair<DateTime, double>>>>>();
        }

        private void SaveReferenceRecord()
        {
            File.WriteAllText(this.recordFile, this.ReferenceRecord.ToJsonString<Dictionary<int, Dictionary<double, List<KeyValuePair<DateTime, double>>>>>());
        }

        public bool SaveCustomData(List<KeyValuePair<Guid, double>> list)
        {
            foreach (KeyValuePair<Guid, double> keyValuePair in list)
            {
                KeyValuePair<Guid, double> dataItem = keyValuePair;
                ReferenceTestItem referenceTestItem = this.TestItems.FirstOrDefault<ReferenceTestItem>((Func<ReferenceTestItem, bool>)(q => q.ItemID == dataItem.Key));
                if (referenceTestItem.ReferenceType >= 0 && referenceTestItem.ReferenceData != null)
                {
                    referenceTestItem.ReferenceData.Clear();
                    referenceTestItem.ReferenceData.Add(new TPointTestItem()
                    {
                        WaveLength = referenceTestItem.Wavelenght,
                        MonitorPower = 0.0,
                        Power = dataItem.Value,
                        IL = 0.0,
                        PDL = 0.0,
                        MaxPower = 0.0,
                        MinPower = 0.0,
                        AvgPower = 0.0,
                        ExtendData = new double[0]
                    });
                    this.MeasurementJob.ReferenceData.AddReferences(referenceTestItem.ReferenceType, referenceTestItem.Channel, (IList<Incht.MeasurementSystem.Framework.Calculate.TestData.PointTestItem>)referenceTestItem.ReferenceData.Select<TPointTestItem, Incht.MeasurementSystem.Framework.Calculate.TestData.PointTestItem>((Func<TPointTestItem, Incht.MeasurementSystem.Framework.Calculate.TestData.PointTestItem>)(q => new Incht.MeasurementSystem.Framework.Calculate.TestData.PointTestItem(q))).ToList<Incht.MeasurementSystem.Framework.Calculate.TestData.PointTestItem>());
                }
            }
            this.MeasurementJob.ReferenceData.CompleteReference(true);
            return true;
        }

        private void SaveAction()
        {
            if (this.IsStop)
                return;
            ReferenceTestItem referenceTestItem = this.TestItems.LastOrDefault<ReferenceTestItem>();
            this.testResultCallback(referenceTestItem.ItemID, "正在保存", "", 3);
            this.MeasurementJob.ReferenceData.ResetReferenceTimeOut();
            if (!this.SaveReference())
            {
                referenceTestItem.ValueString = "Fail";
                this.testResultCallback(referenceTestItem.ItemID, "失败", "", 2);
            }
            else
            {
                referenceTestItem.ValueString = "OK";
                this.testResultCallback(referenceTestItem.ItemID, "通过", "", 1);
            }
        }

        private bool SaveReference()
        {
            foreach (ReferenceTestItem testItem in this.TestItems)
            {
                if (testItem.ReferenceType >= 0 && testItem.ReferenceData != null)
                {
                    if (testItem.ReferenceData.Count < 1)
                    {
                        this.testResultCallback(testItem.ItemID, "无数据", "", 2);
                        return false;
                    }
                    if (!this.ReferenceRecord.ContainsKey(testItem.Channel))
                        this.ReferenceRecord[testItem.Channel] = new Dictionary<double, List<KeyValuePair<DateTime, double>>>();
                    if (!this.ReferenceRecord[testItem.Channel].ContainsKey(testItem.Wavelenght))
                        this.ReferenceRecord[testItem.Channel][testItem.Wavelenght] = new List<KeyValuePair<DateTime, double>>();
                    if (this.ReferenceRecord[testItem.Channel][testItem.Wavelenght].Count > 9)
                        this.ReferenceRecord[testItem.Channel][testItem.Wavelenght].RemoveAt(0);
                    this.ReferenceRecord[testItem.Channel][testItem.Wavelenght].Add(new KeyValuePair<DateTime, double>(DateTime.Now, testItem.ReferenceData.FirstOrDefault<TPointTestItem>().Power));
                }
            }
            this.SaveReferenceRecord();
            return true;
        }

        private void Test2Action()
        {
            if (this.IsStop)
                return;
            List<ReferenceTestItem> list = this.TestItems.Where<ReferenceTestItem>((Func<ReferenceTestItem, bool>)(q => q.TestTypeID == this.TestTypes[2])).ToList<ReferenceTestItem>();
            Guid guid = Guid.Empty;
            foreach (ReferenceTestItem referenceTestItem in list)
            {
                if (this.IsStop)
                    break;
                this.testResultCallback(referenceTestItem.ItemID, "正在测试", referenceTestItem.LastValueString, 3);
                this.UpdateTestInfo(referenceTestItem.Wavelenght, 1);
                if (guid == Guid.Empty && this.ShowMessage(0, string.Format("请将回损探头连接到功率计通道{0},并打折光源线,开始获取系统回损", (object)referenceTestItem.Channel)) != 1)
                    break;
                guid = referenceTestItem.TestTypeID;
                this.TestItem(referenceTestItem);
            }
        }

        private void Test1Action()
        {
            if (this.IsStop)
                return;
            List<ReferenceTestItem> list = this.TestItems.Where<ReferenceTestItem>((Func<ReferenceTestItem, bool>)(q => q.TestTypeID == this.TestTypes[1])).ToList<ReferenceTestItem>();
            int num = -1;
            Guid guid = Guid.Empty;
            if (list.Count < 1)
                return;
            if (!this.MeasurementJob.SpecData.WorkInfoSpecItems.Any<WorkInfoSpecItem>((Func<WorkInfoSpecItem, bool>)(q => this.MeasurementJob.SpecData.GetTestGroup(q.TestGroupID).TestGroupTestType == "Point")) && this.MeasurementJob.SpecData.WorkInfoSpecItems.Any<WorkInfoSpecItem>((Func<WorkInfoSpecItem, bool>)(q => this.MeasurementJob.SpecData.GetTestGroup(q.TestGroupID).TestGroupTestType == "PointPDL")))
                this.pdlReferces = true;
            foreach (ReferenceTestItem referenceTestItem in list)
            {
                if (this.IsStop)
                    break;
                this.testResultCallback(referenceTestItem.ItemID, "正在测试", referenceTestItem.LastValueString, 3);
                this.UpdateTestInfo(referenceTestItem.Wavelenght, referenceTestItem.Channel);
                if (num != referenceTestItem.Channel && this.ShowMessage(0, string.Format("请将光源连接到 功率计通道{0},开始获取归零值", (object)referenceTestItem.Channel)) != 1)
                    break;
                num = referenceTestItem.Channel;
                guid = referenceTestItem.TestTypeID;
                this.TestItem(referenceTestItem);
            }
        }

        private void ConnectAction()
        {
            foreach (ReferenceTestItem testItem in this.TestItems)
            {
                testItem.ValueString = "";
                this.testResultCallback(testItem.ItemID, "", testItem.LastValueString, 0);
            }
            ReferenceTestItem referenceTestItem = this.TestItems.FirstOrDefault<ReferenceTestItem>((Func<ReferenceTestItem, bool>)(q => q.TestTypeID == this.TestTypes[0]));
            this.testResultCallback(referenceTestItem.ItemID, "正在连接", "", 3);
            if (!this.MeasurementController.Connect())
            {
                this.testResultCallback(referenceTestItem.ItemID, this.MeasurementController.ErrorString, "", 2);
                this.ShowMessage(4, this.MeasurementController.ErrorString);
                this.IsStop = true;
            }
            else
            {
                referenceTestItem.LastValueString = "已连接";
                referenceTestItem.ValueString = "OK";
                this.testResultCallback(referenceTestItem.ItemID, "通过", "", 1);
            }
        }

        private void WaitTestStart(bool testPDL, double wl, Action action)
        {
            if (!this.MeasurementController.StartTest(wl, testPDL))
                throw new Exception(string.Format("切换到波长{0}失败,{1}", (object)wl, (object)this.MeasurementController.ErrorString));
            while (!this.MeasurementController.IsTesting())
            {
                if (this.IsStop)
                {
                    this.MeasurementController.StopTest();
                    throw new Exception("手动停止");
                }
                Thread.Sleep(100);
            }
            Thread.Sleep(1000);
            try
            {
                if (action == null)
                    return;
                action();
            }
            catch (Exception ex)
            {
                this.MeasurementController.StopTest();
                throw ex;
            }
            finally
            {
                this.MeasurementController.StopTest();
            }
        }

        private void TestItem(ReferenceTestItem item)
        {
            double wavelenght = item.Wavelenght;
            int ch = item.Channel;
            this.UpdateTestInfo(wavelenght, ch);
            double value1 = double.MinValue;
            try
            {
                this.WaitTestStart(this.pdlReferces, wavelenght, (Action)(() =>
                {
                    if (item.TestTypeID == this.TestTypes[1])
                    {
                        if (this.pdlReferces)
                            this.TryAction((Func<bool>)(() =>
                            {
                                if (this.IsStop)
                                    return false;
                                List<double> meterPowers = this.GetMeterPowers(ch, (double)this.MeasurementController.pdlTestTime);
                                if (meterPowers.Count < 1)
                                    return false;
                                double num5 = Math.Round(meterPowers.Max(), 3);
                                double num6 = Math.Round(meterPowers.Min(), 3);
                                double num7 = Math.Round(meterPowers.Average(), 3);
                                double num8 = num5;
                                if (Program.SystemData.Setting.Profile.CalculateILType > 0)
                                {
                                    switch (Program.SystemData.Setting.Profile.CalculateILType)
                                    {
                                        case 1:
                                            num8 = num5;
                                            break;
                                        case 2:
                                            num8 = num6;
                                            break;
                                        case 3:
                                            num8 = num7;
                                            break;
                                    }
                                }
                                value1 = num8;
                                return true;
                            }), 10);
                        else
                            value1 = this.MeasurementController.GetMeterPower(ch);
                    }
                    else
                        value1 = this.MeasurementController.GetMeterMinPower(ch, Program.SystemData.Setting.Profile.RetrunLosssTime);
                }));
            }
            catch (Exception ex)
            {
                this.testResultCallback(item.ItemID, ex.Message, item.LastValueString, 2);
                this.IsStop = true;
                return;
            }
            if (Program.SystemData.Setting.Profile.CheckOpticalSource && value1 < Program.SystemData.Setting.Profile.OpticalSourceThreshold)
            {
                this.testResultCallback(item.ItemID, value1.ToString(), "", 2);
                this.ShowMessage(4, "光源太弱,请检查接线后再测试");
            }
            else if (value1 == double.MinValue)
            {
                this.testResultCallback(item.ItemID, "读取失败", item.LastValueString, 2);
                this.ShowMessage(4, this.MeasurementController.ErrorString);
            }
            else
            {
                item.ReferenceData.Clear();
                item.ReferenceData.Add(new TPointTestItem()
                {
                    WaveLength = wavelenght,
                    MonitorPower = 0.0,
                    Power = value1,
                    IL = 0.0,
                    PDL = 0.0,
                    MaxPower = 0.0,
                    MinPower = 0.0,
                    AvgPower = 0.0,
                    ExtendData = new double[0]
                });
                string lastValueString = item.LastValueString;
                item.LastValueString = value1.ToString("F3");
                item.ValueString = string.Format("{0}", (object)value1);
                this.testResultCallback(item.ItemID, value1.ToString("F3"), lastValueString, 1);
            }
        }

        private bool TryAction(Func<bool> action, int count)
        {
            for (int index = 0; index < 10 && !this.IsStop; ++index)
            {
                if (action())
                    return true;
                Thread.Sleep(50);
            }
            return false;
        }

        private List<double> GetMeterPowers(int channel, double time)
        {
            List<double> meterPowers = new List<double>();
            TestPortSetting setting = TestPortSetting.Get(channel);
            IPowerMeterMaxMinAble pm = this.MeasurementController.GetMeterIsMaxMin(setting.DeviceID);
            if (pm != null)
            {
                Thread.Sleep(10);
                this.TryAction((Func<bool>)(() => pm.SetPowerMaxMin(0, setting.ChannelID, 1)), 10);
                Stopwatch stopwatch = Stopwatch.StartNew();
                while (!this.IsStop)
                {
                    if ((double)stopwatch.ElapsedMilliseconds > time * 1000.0)
                    {
                        stopwatch.Stop();
                        break;
                    }
                    Thread.Sleep(10);
                }
                this.TryAction((Func<bool>)(() => pm.SetPowerMaxMin(0, setting.ChannelID, 0)), 10);
                double pw = double.MinValue;
                this.TryAction((Func<bool>)(() => pm.GetMaxPower(0, setting.ChannelID, out pw) && pw != double.MinValue), 10);
                if (pw == 0.0)
                    return new List<double>();
                if (pw != double.MinValue)
                    meterPowers.Add(pw);
                this.TryAction((Func<bool>)(() => pm.GetMinPower(0, setting.ChannelID, out pw) && pw != double.MinValue), 10);
                if (pw != double.MinValue)
                    meterPowers.Add(pw);
            }
            else
            {
                Stopwatch stopwatch = Stopwatch.StartNew();
                while (!this.IsStop)
                {
                    double meterPower = this.MeasurementController.GetMeterPower(channel);
                    if (meterPower != double.MinValue)
                    {
                        meterPowers.Add(meterPower);
                        if ((double)stopwatch.ElapsedMilliseconds > time * 1000.0)
                        {
                            stopwatch.Stop();
                            break;
                        }
                    }
                }
            }
            return meterPowers;
        }

        public void TestItemAgain(Guid itemID)
        {
            ReferenceTestItem referenceTestItem = this.TestItems.FirstOrDefault<ReferenceTestItem>((Func<ReferenceTestItem, bool>)(q => q.ItemID == itemID));
            if (referenceTestItem == null || referenceTestItem.TestTypeID == this.TestTypes[0] || referenceTestItem.TestTypeID != this.TestTypes[this.TestTypes.Length - 1])
                return;
            this.testResultCallback(referenceTestItem.ItemID, "正在重新测试", referenceTestItem.LastValueString, 3);
            this.TestItem(referenceTestItem);
            this.SaveReference();
        }

        public void SetTestInfo(double wl, int ch)
        {
            if (wl == double.MinValue || ch == int.MinValue)
                return;
            if (wl != this.currentWavelength)
                this.currentWavelength = wl;
            if (ch == this.currentChannel)
                return;
            this.currentChannel = ch;
        }

        public override bool RunProcess()
        {
            if (this.MeasurementController == null || this.MeasurementJob == null || this.testResultCallback == null)
            {
                AppFramework.Context.ShowError("请先初始化归零系统");
                return false;
            }
            base.RunProcess();
            return true;
        }

        private int ShowMessage(int type, string msg, string title = "归零测试")
        {
            if (this.currentChannel == int.MinValue)
                this.currentChannel = this.Channels.FirstOrDefault<int>();
            if (this.currentWavelength == double.MinValue)
                this.currentWavelength = this.Wavelengths.FirstOrDefault<double>();
            Action<double, int> testInfoCallback = this.testInfoCallback;
            if (testInfoCallback != null)
                testInfoCallback(this.currentWavelength, this.currentChannel);
            FormMessageBox.SetShow(this.refForm, title, msg, type);
            while (FormMessageBox.MessageBoxResult == 0)
            {
                if (this.IsStop)
                {
                    FormMessageBox.SetClose(2);
                    break;
                }
                Dictionary<int, double> meterAllChannelPower = this.MeasurementController.GetMeterAllChannelPower(1, 1);
                Action<string> readingCallback = this.readingCallback;
                if (readingCallback != null)
                    readingCallback(string.Join(", ", meterAllChannelPower.Values.Select<double, string>((Func<double, string>)(q => q != double.MinValue ? q.ToString("F2") : "-")).ToArray<string>()));
                Thread.Sleep(50);
            }
            Action<string> readingCallback1 = this.readingCallback;
            if (readingCallback1 != null)
                readingCallback1("-");
            if (FormMessageBox.MessageBoxResult == 2)
                this.IsStop = true;
            return FormMessageBox.MessageBoxResult;
        }

        private void UpdateTestInfo(double wl, int ch)
        {
            this.currentWavelength = wl;
            this.currentChannel = ch;
            Action<double, int> testInfoCallback = this.testInfoCallback;
            if (testInfoCallback == null)
                return;
            testInfoCallback(wl, ch);
        }

        public void Register(
          MeasurementController controller,
          MeasurementJobInformation job,
          bool[] testChannel)
        {
            this.MeasurementController = controller;
            this.MeasurementJob = job;
            List<Guid> ILgroups = job.SpecData.TestSystemGroups.Where<TestSystemGroup>((Func<TestSystemGroup, bool>)(q => q.TestGroupTestType == "Point" || q.TestGroupTestType == "PointPDL")).Select<TestSystemGroup, Guid>((Func<TestSystemGroup, Guid>)(q => q.TestGroupID)).ToList<Guid>();
            List<Guid> RLgroups = job.SpecData.TestSystemGroups.Where<TestSystemGroup>((Func<TestSystemGroup, bool>)(q => q.TestGroupTestType == "RL")).Select<TestSystemGroup, Guid>((Func<TestSystemGroup, Guid>)(q => q.TestGroupID)).ToList<Guid>();
            List<WorkInfoSpecItem> list1 = job.SpecData.WorkInfoSpecItems.Where<WorkInfoSpecItem>((Func<WorkInfoSpecItem, bool>)(q => ILgroups.Any<Guid>((Func<Guid, bool>)(g => g == q.TestGroupID)) || RLgroups.Any<Guid>((Func<Guid, bool>)(g => g == q.TestGroupID)))).ToList<WorkInfoSpecItem>();
            List<WorkInfoSpecItem> list2 = job.SpecData.WorkInfoSpecItems.Where<WorkInfoSpecItem>((Func<WorkInfoSpecItem, bool>)(q => RLgroups.Any<Guid>((Func<Guid, bool>)(g => g == q.TestGroupID)))).ToList<WorkInfoSpecItem>();
            List<IGrouping<int, WorkInfoSpecItem>> list3 = list1.GroupBy<WorkInfoSpecItem, int>((Func<WorkInfoSpecItem, int>)(q => q.PortSetting % 1000000)).ToList<IGrouping<int, WorkInfoSpecItem>>();
            this.TestItems.Clear();
            this.TestItems.Add(new ReferenceTestItem()
            {
                ItemID = Guid.NewGuid(),
                TestTypeID = this.TestTypes[0],
                ItemName = "连接仪器",
                Wavelenght = 0.0,
                Channel = 0,
                ReferenceType = -1,
                ReferenceData = (List<TPointTestItem>)null,
                LastValueString = "",
                ValueString = "",
                ReferenceResult = -1,
                OrderID = this.TestItems.Count + 1
            });
            this.Wavelengths.Clear();
            this.Channels.Clear();
            for (int simultaneity = 0; simultaneity < Program.SystemData.Setting.Profile.SimultaneousNumber; ++simultaneity)
            {
                if (testChannel.Length <= simultaneity || testChannel[simultaneity])
                {
                    foreach (IGrouping<int, WorkInfoSpecItem> source in list3)
                    {
                        if (source.Key != 0)
                        {
                            List<WorkInfoSpecItem> list4 = source.ToList<WorkInfoSpecItem>();
                            if (list4.Count >= 1)
                            {
                                int simultaneityPort = MeasurementController.GetSimultaneityPort(simultaneity, source.Key);
                                string portName = MeasurementController.GetPortName(simultaneityPort);
                                foreach (IGrouping<double, WorkInfoSpecItem> grouping in list4.Where<WorkInfoSpecItem>((Func<WorkInfoSpecItem, bool>)(q => q.TestSetting.IsDouble())).GroupBy<WorkInfoSpecItem, double>((Func<WorkInfoSpecItem, double>)(q => q.TestSetting.CastTo<double>())))
                                {
                                    double key = grouping.Key;
                                    string str = "";
                                    Incht.MeasurementSystem.Framework.Calculate.TestData.PointTestItem reference = job.ReferenceData.GetReference(1, simultaneityPort, key);
                                    if (reference != null)
                                        str = reference.Power.ToString("F3");
                                    this.TestItems.Add(new ReferenceTestItem()
                                    {
                                        ItemID = Guid.NewGuid(),
                                        TestTypeID = this.TestTypes[1],
                                        ItemName = string.Format("获取 IL (功率计 {0}, 波长 {1}) 归零值", (object)portName, (object)key),
                                        Wavelenght = key,
                                        Channel = simultaneityPort,
                                        ReferenceType = 1,
                                        ReferenceData = new List<TPointTestItem>(),
                                        LastValueString = str,
                                        ValueString = "",
                                        ReferenceResult = -1,
                                        OrderID = this.TestItems.Count + 1
                                    });
                                    if (!this.Wavelengths.Contains(key))
                                        this.Wavelengths.Add(key);
                                    if (!this.Channels.Contains(simultaneityPort))
                                        this.Channels.Add(simultaneityPort);
                                }
                            }
                        }
                    }
                }
            }
            List<IGrouping<int, WorkInfoSpecItem>> list5 = list2.GroupBy<WorkInfoSpecItem, int>((Func<WorkInfoSpecItem, int>)(q => q.PortSetting % 1000000)).ToList<IGrouping<int, WorkInfoSpecItem>>();
            for (int simultaneity = 0; simultaneity < Program.SystemData.Setting.Profile.SimultaneousNumber; ++simultaneity)
            {
                if (testChannel.Length <= simultaneity || testChannel[simultaneity])
                {
                    foreach (IGrouping<int, WorkInfoSpecItem> source in list5)
                    {
                        if (source.Key != 0)
                        {
                            List<WorkInfoSpecItem> list6 = source.ToList<WorkInfoSpecItem>();
                            if (list6.Count >= 1)
                            {
                                int simultaneityPort = MeasurementController.GetSimultaneityPort(simultaneity, source.Key);
                                string portName = MeasurementController.GetPortName(simultaneityPort);
                                foreach (IGrouping<double, WorkInfoSpecItem> grouping in list6.Where<WorkInfoSpecItem>((Func<WorkInfoSpecItem, bool>)(q => q.TestSetting.IsDouble())).GroupBy<WorkInfoSpecItem, double>((Func<WorkInfoSpecItem, double>)(q => q.TestSetting.CastTo<double>())))
                                {
                                    double key = grouping.Key;
                                    string str = "";
                                    Incht.MeasurementSystem.Framework.Calculate.TestData.PointTestItem reference = job.ReferenceData.GetReference(2, simultaneityPort, key);
                                    if (reference != null)
                                        str = reference.Power.ToString("F3");
                                    this.TestItems.Add(new ReferenceTestItem()
                                    {
                                        ItemID = Guid.NewGuid(),
                                        TestTypeID = this.TestTypes[2],
                                        ItemName = string.Format("获取 ({0},波长 {1}) 的系统回损", (object)portName, (object)key),
                                        Wavelenght = key,
                                        Channel = simultaneityPort,
                                        ReferenceType = 2,
                                        ReferenceData = new List<TPointTestItem>(),
                                        LastValueString = str,
                                        ValueString = "",
                                        ReferenceResult = -1,
                                        OrderID = this.TestItems.Count + 1
                                    });
                                    if (!this.Wavelengths.Contains(key))
                                        this.Wavelengths.Add(key);
                                    if (!this.Channels.Contains(simultaneityPort))
                                        this.Channels.Add(simultaneityPort);
                                }
                            }
                        }
                    }
                }
            }
            this.TestItems.Add(new ReferenceTestItem()
            {
                ItemID = Guid.NewGuid(),
                TestTypeID = this.TestTypes[this.TestTypes.Length - 1],
                ItemName = "保存数据",
                Wavelenght = 0.0,
                Channel = 0,
                ReferenceType = -1,
                ReferenceData = new List<TPointTestItem>(),
                LastValueString = "",
                ValueString = "",
                ReferenceResult = -1,
                OrderID = this.TestItems.Count + 1
            });
        }

        public void RegisterCallback(
          Form form,
          Action<Guid, string, string, int> testBack,
          Action<double, int> infoBack,
          Action<string> readingBack)
        {
            this.refForm = form;
            this.testResultCallback = testBack;
            this.testInfoCallback = infoBack;
            this.readingCallback = readingBack;
        }
    }
}
