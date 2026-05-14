using Incht.BusinessLogic.Controller;
using Incht.BusinessLogic.DomainModel;
using Incht.BusinessLogic.Model;
using Incht.Common.Extensions;
using Incht.MeasurementSystem.Framework.BaseSettings;
using Incht.MeasurementSystem.Framework.Calculate.Measuring;
using Incht.MeasurementSystem.Framework.Calculate.TestData;
using Incht.MeasurementSystem.Framework.WorkTask;
using Incht.MeasurementSystem.Instruments;
using Incht.Windows;
using Incht.Windows.Controller;
using Incht.WinForm.Framework;
using Incht.WinForm.MeasurementSystem;
using Incht.WinForm.PrintReportSystem;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Incht.WinForm.PointTestSystem
{
    internal class MeasurementProcess : ProcessBase
    {
        private Action<DateTime, int, int, string, Guid, string, string, int> testCallback;
        private Action<int, int, string, int> tipCallback;
        private Action<string> statusCallback;
        private Action<double, int, string> testInfoCallback;
        private Action<string, string, string> readingCallback;
        private DateTime startTime;
        private DateTime stopTime;
        private bool autoTest;
        private int intervalTime;
        private readonly Stopwatch stopwatch;
        private int currentTempOrder = -1;
        private Guid currentSystemGroup = Guid.Empty;
        private double currentWavelength = double.MinValue;
        private int currentChannel = int.MinValue;
        private string currentUnit = "dB";
        private int lastGroupResult = int.MaxValue;

        public IMeasurementTask MeasurementTask { private set; get; }
        private PrintProcessCopy printProcess;
        private Guid _productID = Guid.Empty;
        private Guid _stationID = Guid.Empty;
        private readonly List<string> _sn;
        private string savePath = "";
        private string _operatiorID = "";

        public MeasurementController MeasurementController { private set; get; }

        public MeasurementJobInformation MeasurementJob { private set; get; }

        public List<IMeasurementTask> MeasurementTasks { private set; get; }

        public int TestCount { private set; get; }

        public Guid BatchID { private set; get; }

        public int PassCount { private set; get; }

        public int FailCount { private set; get; }

        public bool OnlySave { set; get; }

        public MeasurementProcess()
        {
            this.printProcess = new PrintProcessCopy();
            this._sn = new List<string>();
            this.savePath = string.Format("{0}\\printdata\\{1}", (object)Directory.GetCurrentDirectory(), (object)DateTime.Now.ToString("yyyyMMdd"));

            this.MeasurementTasks = new List<IMeasurementTask>();
            this.stopwatch = Stopwatch.StartNew();
            this.ProcessItems.Add(new ProcessBase.TestItemSetting()
            {
                ItemID = Guid.NewGuid(),
                ItemName = "连接仪器",
                ItemAction = new Action(this.ConnectAction)
            });
            this.ProcessItems.Add(new ProcessBase.TestItemSetting()
            {
                ItemID = Guid.NewGuid(),
                ItemName = "测试",
                ItemAction = new Action(this.TestAction)
            });
            this.ProcessItems.Add(new ProcessBase.TestItemSetting()
            {
                ItemID = Guid.NewGuid(),
                ItemName = "保存Reference",
                ItemAction = new Action(this.SaveAction)
            });
        }

        private void TestAction()
        {
            if (this.IsStop)
                return;
            if (this.autoTest)
            {
                Action<string> statusCallback = this.statusCallback;
                if (statusCallback != null)
                    statusCallback(string.Format("正在进行{0}次测试", (object)this.TestCount));
            }
            else
            {
                Action<string> statusCallback = this.statusCallback;
                if (statusCallback != null)
                    statusCallback("正在测试产品...");
            }
            foreach (WorkInfoSpecItem workInfoSpecItem in this.MeasurementJob.SpecData.WorkInfoSpecItems)
            {
                for (int index = 0; index < this.MeasurementTasks.Count; ++index)
                {
                    Action<DateTime, int, int, string, Guid, string, string, int> testCallback = this.testCallback;
                    if (testCallback != null)
                        testCallback(this.MeasurementTasks[index].StartTime, this.MeasurementTasks[index].TestOrderID, -1, "", workInfoSpecItem.SpecItemID, "", "", 0);
                }
            }
            this.stopwatch.Restart();
            this.currentTempOrder = -1;
            this.currentSystemGroup = Guid.Empty;
            this.EachTestList();
        }

        private void EachTestList()
        {
            if (this.IsStop)
                return;
            foreach (Dictionary<int, Dictionary<Guid, List<Guid>>> testList in this.MeasurementJob.SpecData.TestLists)
                this.EachTempGroups(testList);
        }

        private void EachTempGroups(
          Dictionary<int, Dictionary<Guid, List<Guid>>> testList)
        {
            if (this.IsStop)
                return;
            foreach (KeyValuePair<int, Dictionary<Guid, List<Guid>>> test in testList)
                this.EachTestGroups(test.Key, test.Value);
        }

        private void EachTestGroups(int tempIndex, Dictionary<Guid, List<Guid>> tempGroup)
        {
            if (this.IsStop)
                return;
            string tempString = this.MeasurementJob.SpecData.TempSetting[tempIndex];
            if (tempIndex > 0 && this.lastGroupResult >= BaseSettingsManager.Get<ResultSettings>().FakeResult)
            {
                foreach (IMeasurementTask measurementTask in this.MeasurementTasks)
                {
                    Action<int, int, string, int> tipCallback = this.tipCallback;
                    if (tipCallback != null)
                        tipCallback(measurementTask.TestOrderID, 3, "正在生成温度" + tempString + "数据", 0);
                }
                foreach (KeyValuePair<Guid, List<Guid>> keyValuePair in tempGroup)
                {
                    this.MeasurementJob.SpecData.GetTestGroup(keyValuePair.Key);
                    foreach (Guid specID in keyValuePair.Value)
                    {
                        foreach (IMeasurementTask measurementTask in this.MeasurementTasks)
                        {
                            WorkInfoSpecItem workInfoSpecItem = this.MeasurementJob.SpecData.GetWorkInfoSpecItem(specID);
                            Action<DateTime, int, int, string, Guid, string, string, int> testCallback = this.testCallback;
                            if (testCallback != null)
                                testCallback(measurementTask.StartTime, measurementTask.TestOrderID, workInfoSpecItem.PortSetting, workInfoSpecItem.SystemTypeID, workInfoSpecItem.SpecItemID, "-", "-", 1);
                        }
                    }
                }
            }
            else
            {
                foreach (KeyValuePair<Guid, List<Guid>> keyValuePair in tempGroup)
                {
                    TestSystemGroup testGroup = this.MeasurementJob.SpecData.GetTestGroup(keyValuePair.Key);
                    this.EachSpecItems(tempIndex, tempString, testGroup, keyValuePair.Value);
                }
            }
        }

        private void EachSpecItems(
          int tempIndex,
          string tempString,
          TestSystemGroup systemGroup,
          List<Guid> specItems)
        {
            if (this.IsStop)
                return;
            this.lastGroupResult = int.MaxValue;
            foreach (Guid specItem in specItems)
            {
                if (this.IsStop)
                    break;
                WorkInfoSpecItem workInfoSpecItem = this.MeasurementJob.SpecData.GetWorkInfoSpecItem(specItem);
                foreach (IMeasurementTask measurementTask in this.MeasurementTasks)
                {
                    Action<int, int, string, int> tipCallback = this.tipCallback;
                    if (tipCallback != null)
                        tipCallback(measurementTask.TestOrderID, 3, "准备测试" + workInfoSpecItem.ItemName, 0);
                }
                if (this.currentSystemGroup != systemGroup.TestGroupID)
                {
                    this.currentSystemGroup = systemGroup.TestGroupID;
                    if (systemGroup.TestGroupSetting == "1")
                    {
                        for (int index = 0; index < this.MeasurementTasks.Count; ++index)
                        {
                            IMeasurementTask measurementTask = this.MeasurementTasks[index];
                            Action<DateTime, int, int, string, Guid, string, string, int> testCallback = this.testCallback;
                            if (testCallback != null)
                                testCallback(measurementTask.StartTime, measurementTask.TestOrderID, -1, "", workInfoSpecItem.SpecItemID, "正在测试", "", 3);
                        }
                        if (workInfoSpecItem.PortSetting != 0)
                            this.currentChannel = workInfoSpecItem.PortSetting;
                        this.currentWavelength = workInfoSpecItem.TestSetting.CastTo<double>(1550.0);
                        int num = this.ShowMessage(0, systemGroup.TestGroupText.ExtendReplace("<t>", tempString, false), "正在测试");
                        for (int index = 0; index < this.MeasurementTasks.Count; ++index)
                        {
                            IMeasurementTask measurementTask = this.MeasurementTasks[index];
                            if (this.IsStop)
                            {
                                Action<DateTime, int, int, string, Guid, string, string, int> testCallback = this.testCallback;
                                if (testCallback != null)
                                    testCallback(measurementTask.StartTime, measurementTask.TestOrderID, -1, "", workInfoSpecItem.SpecItemID, "停止测试", "", 2);
                            }
                        }
                        if (num != 1)
                            break;
                    }
                }
                else if (systemGroup.TestGroupTestType != "RL" && systemGroup.TestGroupTestType != "Manual" && systemGroup.TestGroupTestType != "None" && this.currentTempOrder != -1 && this.currentTempOrder != tempIndex)
                {
                    for (int index = 0; index < this.MeasurementTasks.Count; ++index)
                    {
                        IMeasurementTask measurementTask = this.MeasurementTasks[index];
                        Action<DateTime, int, int, string, Guid, string, string, int> testCallback = this.testCallback;
                        if (testCallback != null)
                            testCallback(measurementTask.StartTime, measurementTask.TestOrderID, -1, "", workInfoSpecItem.SpecItemID, "正在测试", "", 3);
                    }
                    int num = this.ShowMessage(0, "正在切换到温度" + tempString + "℃,\r\n确认无误后点击[确定按钮]继续测试", "正在测试");
                    for (int index = 0; index < this.MeasurementTasks.Count; ++index)
                    {
                        IMeasurementTask measurementTask = this.MeasurementTasks[index];
                        if (this.IsStop)
                        {
                            Action<DateTime, int, int, string, Guid, string, string, int> testCallback = this.testCallback;
                            if (testCallback != null)
                                testCallback(measurementTask.StartTime, measurementTask.TestOrderID, -1, "", workInfoSpecItem.SpecItemID, "停止测试", "", 2);
                        }
                    }
                    if (num != 1)
                        break;
                }
                if (this.currentTempOrder != tempIndex)
                {
                    if (systemGroup.TestGroupTestType != "RL" && systemGroup.TestGroupTestType != "Manual" && systemGroup.TestGroupTestType != "None" && this.currentTempOrder != -1 && this.ChangeTemp(tempIndex, tempString) != 1)
                        break;
                    this.currentTempOrder = tempIndex;
                }
                foreach (IMeasurementTask measurementTask in this.MeasurementTasks)
                {
                    Action<int, int, string, int> tipCallback = this.tipCallback;
                    if (tipCallback != null)
                        tipCallback(measurementTask.TestOrderID, 3, "正在测试" + workInfoSpecItem.ItemName, 0);
                }
                for (int index = 0; index < this.MeasurementTasks.Count; ++index)
                    this.TestSpecItem(this.MeasurementTasks[index], tempString, systemGroup, workInfoSpecItem);
            }
        }

        private void TestSpecItem(
          IMeasurementTask testTask,
          string temp,
          TestSystemGroup systemGroup,
          WorkInfoSpecItem item,
          bool testAgain = false)
        {
            if (this.IsStop)
                return;
            Action<DateTime, int, int, string, Guid, string, string, int> testCallback1 = this.testCallback;
            if (testCallback1 != null)
                testCallback1(testTask.StartTime, testTask.TestOrderID, -1, "", item.SpecItemID, "正在测试", "", 3);
            try
            {
                switch (systemGroup.TestGroupTestType)
                {
                    case "Swept":
                        throw new Exception("系统禁用了扫描功能");
                    case "PDLSwept":
                        throw new Exception("系统禁用了扫描功能");
                    case "RL":
                        this.GetPointRLTestData(testTask, temp, systemGroup, item, testAgain);
                        break;
                    case "Point":
                        this.GetPointTestData(testTask, temp, systemGroup, item, testAgain);
                        break;
                    case "PointPDL":
                        this.GetPointPDLTestData(testTask, temp, systemGroup, item, testAgain);
                        break;
                }
            }
            catch (Exception ex)
            {
                this.lastGroupResult = -1;
                Action<DateTime, int, int, string, Guid, string, string, int> testCallback2 = this.testCallback;
                if (testCallback2 != null)
                    testCallback2(testTask.StartTime, testTask.TestOrderID, -1, "", item.SpecItemID, ex.Message, "", 2);
                this.IsStop = true;
                return;
            }
            if (this.IsStop)
            {
                Action<DateTime, int, int, string, Guid, string, string, int> testCallback3 = this.testCallback;
                if (testCallback3 == null)
                    return;
                testCallback3(testTask.StartTime, testTask.TestOrderID, -1, "", item.SpecItemID, "停止测试", "", 2);
            }
            else
            {
                string str1 = "";
                MeasurementTestResult measurementTestResult = testTask.MeasurementTest(item.SpecItemID);
                List<string> values = new List<string>();
                this.lastGroupResult = Math.Min(this.lastGroupResult, measurementTestResult.Result);
                string str2;
                if (measurementTestResult.Result < 1)
                {
                    values.Add(item.ItemName);
                    str2 = measurementTestResult.Result < 0 ? "-" : measurementTestResult.Data.ToString("F2");
                }
                else
                    str2 = measurementTestResult.Data.ToString("F2");
                Action<DateTime, int, int, string, Guid, string, string, int> testCallback4 = this.testCallback;
                if (testCallback4 != null)
                    testCallback4(testTask.StartTime, testTask.TestOrderID, item.PortSetting, item.SystemTypeID, item.SpecItemID, str2, str1, measurementTestResult.Result > 0 ? 1 : 2);
                if (values.Count <= 0 || Program.SystemData.Setting.Profile.TestFailTreatmentType <= 0)
                    return;
                if (Program.SystemData.Setting.Profile.TestFailTreatmentType == 2)
                    this.IsStop = true;
                else
                    this.ShowFailMessage(testTask, temp, systemGroup, item, measurementTestResult.Message, "项目测试结果失败: \r\n" + string.Join("\r\n", (IEnumerable<string>)values));
            }
        }

        private int ShowFailMessage(
          IMeasurementTask testTask,
          string temp,
          TestSystemGroup systemGroup,
          WorkInfoSpecItem item,
          string tipMsg,
          string showMsg)
        {
            Action<int, int, string, int> tipCallback = this.tipCallback;
            if (tipCallback != null)
                tipCallback(testTask.TestOrderID, 2, tipMsg, 0);
            int num = this.ShowMessage(2, showMsg + "\r\n按[重新测试]对项目重新测试，按[继续测试]进行下一测试。", "测试失败");
            if (num == 3)
                this.TestSpecItem(testTask, temp, systemGroup, item, true);
            return num;
        }

        private void WaitTestStart(bool pdlTest, double wl, Action acton)
        {
            if (!this.MeasurementController.StartTest(wl, pdlTest))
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
                if (acton == null)
                    return;
                acton();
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

        private void GetPointRLTestData(
          IMeasurementTask testTask,
          string temp,
          TestSystemGroup systemGroup,
          WorkInfoSpecItem item,
          bool testAgain)
        {
            if (!item.TestSetting.IsDouble())
                return;
            double dataID = item.TestSetting.CastTo<double>(1550.0);
            string type = "RL";
            if (!testAgain && testTask.ContainsTestData(type, temp, item.PortSetting, dataID))
                return;
            this.currentChannel = 1;
            this.currentWavelength = dataID;
            Action<double, int, string> testInfoCallback = this.testInfoCallback;
            if (testInfoCallback != null)
                testInfoCallback(this.currentWavelength, this.currentChannel, this.currentUnit);
            List<double> pw = new List<double>();
            this.WaitTestStart(false, this.currentWavelength, (Action)(() => pw = this.GetMeterPowers(1, Program.SystemData.Setting.Profile.RetrunLosssTime)));
            if (pw.Count < 1)
                throw new Exception("读取功率失败");
            this.AddPointRLTestData(testTask, type, temp, item.PortSetting, this.currentWavelength, pw);
        }

        private void AddPointRLTestData(
          IMeasurementTask testTask,
          string type,
          string temp,
          int ch,
          double wl,
          List<double> pws)
        {
            SortedList<double, Incht.MeasurementSystem.Framework.Calculate.TestData.PointTestItem> data = new SortedList<double, Incht.MeasurementSystem.Framework.Calculate.TestData.PointTestItem>();
            double max = Math.Round(pws.Max(), 3);
            double min = Math.Round(pws.Min(), 3);
            double avg = Math.Round(pws.Average(), 3);
            double pdl = Math.Round(max - min, 3);
            double p = min;
            double il = Math.Round(p - (this.MeasurementJob.ReferenceData.GetReference(1, ch % 1000000, wl) ?? throw new Exception("找不到归零值")).Power, 3);
            double losssCompensation = Program.SystemData.Setting.Profile.RetrunLosssCompensation;
            data[wl] = new Incht.MeasurementSystem.Framework.Calculate.TestData.PointTestItem(wl, 0.0, p, il, pdl, max, min, avg, new double[1]
            {
        losssCompensation
            });
            testTask.AddTestData(type, temp, ch, data);
        }

        private void GetPointPDLTestData(
          IMeasurementTask testTask,
          string temp,
          TestSystemGroup systemGroup,
          WorkInfoSpecItem item,
          bool testAgain)
        {
            if (!item.TestSetting.IsDouble())
                return;
            double dataID = item.TestSetting.CastTo<double>(1550.0);
            if (item.PortSetting == 0)
                return;
            string type = "PointPDL";
            if (!testAgain && testTask.ContainsTestData(type, temp, item.PortSetting, dataID))
                return;
            this.currentChannel = MeasurementController.GetSimultaneityPort(testTask.TestOrderID, item.PortSetting);
            this.currentWavelength = dataID;
            Action<double, int, string> testInfoCallback = this.testInfoCallback;
            if (testInfoCallback != null)
                testInfoCallback(this.currentWavelength, this.currentChannel, this.currentUnit);
            Dictionary<int, List<double>> pws = (Dictionary<int, List<double>>)null;
            this.WaitTestStart(true, this.currentWavelength, (Action)(() =>
            {
                int readTime = this.MeasurementController.pdlTestTime;
                TestPortSetting testPortSetting = TestPortSetting.Get(this.currentChannel);
                IPowerMeterMaxMinAble pm = this.MeasurementController.GetMeterIsMaxMin(testPortSetting.DeviceID);
                if (pm != null)
                    this.TryAction((Func<bool>)(() =>
                    {
                        pws = this.GetMinMaxPower(pm, (double)readTime);
                        return pws.Count >= 1;
                    }), 10);
                else
                    pws = this.GetAllChannelMeterPowers(testPortSetting.DeviceID, testPortSetting.SwitchID, (double)readTime);
            }));
            if (pws == null || pws.Count < 1)
                throw new Exception("读取功率失败," + this.MeasurementController.ErrorString);
            foreach (WorkInfoSpecItem workInfoSpecItem in this.MeasurementJob.SpecData.GetTestGroupWorkInfoSpecItems(systemGroup.TestGroupID))
            {
                List<double> pws1 = (List<double>)null;
                int channelId = TestPortSetting.Get(workInfoSpecItem.PortSetting).ChannelID;
                if (pws.TryGetValue(channelId, out pws1))
                {
                    if (pws1.Count < 2)
                        throw new Exception("读取功率失败," + this.MeasurementController.ErrorString);
                    this.AddPointPDLTestData(testTask, type, temp, workInfoSpecItem.PortSetting, this.currentWavelength, pws1);
                }
            }
        }

        private void AddPointPDLTestData(
          IMeasurementTask testTask,
          string type,
          string temp,
          int ch,
          double wl,
          List<double> pws)
        {
            SortedList<double, Incht.MeasurementSystem.Framework.Calculate.TestData.PointTestItem> data = new SortedList<double, Incht.MeasurementSystem.Framework.Calculate.TestData.PointTestItem>();
            double max = Math.Round(pws.Max(), 3);
            double min = Math.Round(pws.Min(), 3);
            double avg = Math.Round(pws.Average(), 3);
            double pdl = Math.Round(max - min, 3);
            double p = max;
            if (Program.SystemData.Setting.Profile.CalculateILType > 0)
            {
                switch (Program.SystemData.Setting.Profile.CalculateILType)
                {
                    case 1:
                        p = max;
                        break;
                    case 2:
                        p = min;
                        break;
                    case 3:
                        p = avg;
                        break;
                }
            }
            double il = Math.Round(p - (this.MeasurementJob.ReferenceData.GetReference(1, ch % 1000000, wl) ?? throw new Exception("找不到归零值")).Power, 3);
            data[wl] = new Incht.MeasurementSystem.Framework.Calculate.TestData.PointTestItem(wl, 0.0, p, il, pdl, max, min, avg, new double[0]);
            testTask.AddTestData(type, temp, ch, data);
        }

        private void GetPointTestData(
          IMeasurementTask testTask,
          string temp,
          TestSystemGroup systemGroup,
          WorkInfoSpecItem item,
          bool testAgain)
        {
            if (!item.TestSetting.IsDouble())
                return;
            double num = item.TestSetting.CastTo<double>(1550.0);
            if (item.PortSetting == 0)
                return;
            string type = "Point";
            if (!testAgain && testTask.ContainsTestData(type, temp, item.PortSetting, num))
            {
                if (!item.ItemName.Contains("WDL"))
                    return;
                Incht.MeasurementSystem.Framework.Calculate.TestData.PointTestItem dataItem = testTask.TestData.GetTestData(type).GetDataItem(temp, item.PortSetting, num);
                double power = dataItem.Power;
                double il = dataItem.IL;
                testTask.AddTestData(type, temp, item.PortSetting, new SortedList<double, Incht.MeasurementSystem.Framework.Calculate.TestData.PointTestItem>()
                {
                    [num] = new Incht.MeasurementSystem.Framework.Calculate.TestData.PointTestItem(num, 0.0, power, il, 999.0, power, power, power, new double[0])
                });
            }
            else
            {
                this.currentChannel = MeasurementController.GetSimultaneityPort(testTask.TestOrderID, item.PortSetting);
                this.currentWavelength = num;
                Action<double, int, string> testInfoCallback = this.testInfoCallback;
                if (testInfoCallback != null)
                    testInfoCallback(this.currentWavelength, this.currentChannel, this.currentUnit);
                Dictionary<int, double> pws = (Dictionary<int, double>)null;
                this.WaitTestStart(false, this.currentWavelength, (Action)(() =>
                {
                    TestPortSetting testPortSetting = TestPortSetting.Get(this.currentChannel);
                    pws = this.MeasurementController.GetMeterAllChannelPower(testPortSetting.DeviceID, testPortSetting.SwitchID);
                }));
                if (pws == null || pws.Count < 1)
                    throw new Exception("读取功率失败," + this.MeasurementController.ErrorString);
                foreach (WorkInfoSpecItem workInfoSpecItem in this.MeasurementJob.SpecData.GetTestGroupWorkInfoSpecItems(systemGroup.TestGroupID))
                {
                    double pw = 0.0;
                    int channelId = TestPortSetting.Get(workInfoSpecItem.PortSetting).ChannelID;
                    if (pws.TryGetValue(channelId, out pw))
                    {
                        if (pw == double.MinValue)
                            throw new Exception("读取功率失败," + this.MeasurementController.ErrorString);
                        this.AddPointTestData(testTask, type, temp, workInfoSpecItem.PortSetting, this.currentWavelength, pw);
                    }
                }
            }
        }

        private void AddPointTestData(
          IMeasurementTask testTask,
          string type,
          string temp,
          int ch,
          double wl,
          double pw)
        {
            SortedList<double, Incht.MeasurementSystem.Framework.Calculate.TestData.PointTestItem> data = new SortedList<double, Incht.MeasurementSystem.Framework.Calculate.TestData.PointTestItem>();
            Incht.MeasurementSystem.Framework.Calculate.TestData.PointTestItem reference = this.MeasurementJob.ReferenceData.GetReference(1, ch % 1000000, wl);
            if (reference == null)
                throw new Exception("找不到归零值");
            double il = pw - reference.Power;
            if (Program.SystemData.Setting.Profile.CheckInsertionLoss && il < Program.SystemData.Setting.Profile.InsertionLossThreshold)
            {
                AppFramework.Context.MainForm.Invoke(new Action(() =>
                {
                    AppFramework.Context.ShowError("光源可能已经跑零");
                }));

            }
            data[wl] = new Incht.MeasurementSystem.Framework.Calculate.TestData.PointTestItem(wl, 0.0, pw, il, 0.0, pw, pw, pw, new double[0]);
            testTask.AddTestData(type, temp, ch, data);
        }

        private List<double> GetMeterPowers(int channel, double time)
        {
            List<double> source = new List<double>();
            Stopwatch stopwatch = Stopwatch.StartNew();
            double num;
            while (!this.IsStop)
            {
                double meterPower = this.MeasurementController.GetMeterPower(channel);
                if (meterPower != double.MinValue)
                {
                    source.Add(meterPower);
                    Action<string, string, string> readingCallback = this.readingCallback;
                    if (readingCallback != null)
                    {
                        num = source.Max();
                        string str1 = num.ToString("F3");
                        num = source.Min();
                        string str2 = num.ToString("F3");
                        readingCallback("-", str1, str2);
                    }
                    if ((double)stopwatch.ElapsedMilliseconds > time * 1000.0)
                    {
                        stopwatch.Stop();
                        break;
                    }
                }
            }
            Action<string, string, string> readingCallback1 = this.readingCallback;
            if (readingCallback1 != null)
            {
                num = source.Max();
                string str3 = num.ToString("F3");
                num = source.Min();
                string str4 = num.ToString("F3");
                readingCallback1("-", str3, str4);
            }
            return source;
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

        private Dictionary<int, List<double>> GetMinMaxPower(IPowerMeterMaxMinAble pm, double time)
        {
            Dictionary<int, List<double>> minMaxPower = new Dictionary<int, List<double>>();
            if (pm == null)
                return minMaxPower;
            for (int i = 1; i <= 2; i++)
            {
                if (!this.TryAction((Func<bool>)(() => pm.SetPowerMaxMin(0, i, 1)), 10))
                    return new Dictionary<int, List<double>>();
            }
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
            double pw = double.MinValue;
            for (int i = 1; i <= 2; i++)
            {
                if (!this.TryAction((Func<bool>)(() => pm.SetPowerMaxMin(0, i, 0)), 10))
                    return new Dictionary<int, List<double>>();
            }
            for (int i = 1; i <= 2; i++)
            {
                minMaxPower[i] = new List<double>();
                if (!this.TryAction((Func<bool>)(() => pm.GetMaxPower(0, i, out pw) && pw != double.MinValue), 10))
                    return new Dictionary<int, List<double>>();
                if (pw == 0.0)
                    return new Dictionary<int, List<double>>();
                if (pw != double.MinValue)
                    minMaxPower[i].Add(pw);
                if (!this.TryAction((Func<bool>)(() => pm.GetMinPower(0, i, out pw) && pw != double.MinValue), 10))
                    return new Dictionary<int, List<double>>();
                if (pw != double.MinValue)
                    minMaxPower[i].Add(pw);
            }
            return minMaxPower;
        }

        private Dictionary<int, List<double>> GetAllChannelMeterPowers(int id, int sww, double time)
        {
            Dictionary<int, List<double>> channelMeterPowers = new Dictionary<int, List<double>>();
            Stopwatch stopwatch = Stopwatch.StartNew();
            while (!this.IsStop)
            {
                Dictionary<int, double> meterAllChannelPower = this.MeasurementController.GetMeterAllChannelPower(id, sww);
                if (meterAllChannelPower.Count >= 1)
                {
                    StringBuilder stringBuilder1 = new StringBuilder();
                    StringBuilder stringBuilder2 = new StringBuilder();
                    foreach (KeyValuePair<int, double> keyValuePair in meterAllChannelPower)
                    {
                        if (!channelMeterPowers.ContainsKey(keyValuePair.Key))
                            channelMeterPowers[keyValuePair.Key] = new List<double>();
                        if (keyValuePair.Value != double.MinValue)
                            channelMeterPowers[keyValuePair.Key].Add(keyValuePair.Value);
                        double num1 = channelMeterPowers[keyValuePair.Key].Max();
                        double num2 = channelMeterPowers[keyValuePair.Key].Min();
                        if (num1 == double.MinValue || num2 == double.MinValue)
                        {
                            stringBuilder1.Append(string.Format("{0}: -\r\n", (object)keyValuePair.Key));
                            stringBuilder2.Append("-\r\n");
                        }
                        else
                        {
                            stringBuilder1.Append(string.Format("{0}: {1:F3}\r\n", (object)keyValuePair.Key, (object)num1));
                            stringBuilder2.Append(string.Format("{0:F3}\r\n", (object)num2));
                        }
                    }
                    Action<string, string, string> readingCallback = this.readingCallback;
                    if (readingCallback != null)
                        readingCallback("-", stringBuilder1.ToString(), stringBuilder2.ToString());
                    if ((double)stopwatch.ElapsedMilliseconds > time * 1000.0)
                    {
                        stopwatch.Stop();
                        break;
                    }
                }
            }
            return channelMeterPowers;
        }

        private int ChangeTemp(int temp, string strTemp)
        {
            if (this.currentChannel == int.MinValue)
                this.currentChannel = 1;
            if (this.currentWavelength == double.MinValue)
                this.currentWavelength = this.MeasurementJob.SpecData.WorkInfoSpecItems.FirstOrDefault<WorkInfoSpecItem>().TestSetting.CastTo<double>(1550.0);
            Action<double, int, string> testInfoCallback = this.testInfoCallback;
            if (testInfoCallback != null)
                testInfoCallback(this.currentWavelength, this.currentChannel, this.currentUnit);
            int[] numArray = Program.SystemData.Setting.Profile.TemperatureSetting;
            if (numArray.Length < 3)
                numArray = new int[3]
                {
          numArray[0],
          numArray[0],
          numArray[0]
                };
            double num1 = (double)numArray[temp] * 1000.0;
            Stopwatch stopwatch = Stopwatch.StartNew();
            while (!this.IsStop && (double)stopwatch.ElapsedMilliseconds <= num1)
            {
                double num2 = (num1 - (double)stopwatch.ElapsedMilliseconds) / 1000.0;
                foreach (IMeasurementTask measurementTask in this.MeasurementTasks)
                {
                    Action<int, int, string, int> tipCallback = this.tipCallback;
                    if (tipCallback != null)
                        tipCallback(measurementTask.TestOrderID, 3, string.Format("更换温度，还需等待{0:F0}秒...", (object)num2), 0);
                }
                this.GetPower();
                Thread.Sleep(50);
            }
            Action<string, string, string> readingCallback = this.readingCallback;
            if (readingCallback != null)
                readingCallback("-", "-", "-");
            return this.IsStop ? 2 : 1;
        }

        public void MonitoringPower() => this.GetPower();

        private void GetPower()
        {
            Dictionary<int, double> meterAllChannelPower = this.MeasurementController.GetMeterAllChannelPower(0, 0);
            string str = "";
            if (meterAllChannelPower.Count < 1)
                str = "-";
            foreach (KeyValuePair<int, double> keyValuePair in meterAllChannelPower)
            {
                int key = keyValuePair.Key;
                double num = keyValuePair.Value;
                if (num == double.MinValue)
                {
                    str = "-";
                    break;
                }
                if (this.currentUnit == "dB")
                {
                    Incht.MeasurementSystem.Framework.Calculate.TestData.PointTestItem reference = this.MeasurementJob.ReferenceData.GetReference(1, this.currentChannel, this.currentWavelength);
                    if (reference == null)
                        this.currentUnit = "dBm";
                    else
                        num = Math.Abs(reference.Power - num);
                }
                str += string.Format("{0:F2}{1}\r\n", (object)num, (object)this.currentUnit);
            }
            Action<string, string, string> readingCallback = this.readingCallback;
            if (readingCallback == null)
                return;
            readingCallback(str, "-", "-");
        }

        private int ShowMessage(int type, string msg, string title = "产品测试")
        {
            if (this.currentChannel == int.MinValue)
                this.currentChannel = 1;
            if (this.currentWavelength == double.MinValue)
                this.currentWavelength = this.MeasurementJob.SpecData.WorkInfoSpecItems.FirstOrDefault<WorkInfoSpecItem>().TestSetting.CastTo<double>(1550.0);
            Action<double, int, string> testInfoCallback = this.testInfoCallback;
            if (testInfoCallback != null)
                testInfoCallback(this.currentWavelength, this.currentChannel, this.currentUnit);
            FormMessageBox.SetShow((Form)null, title, msg, type);
            while (FormMessageBox.MessageBoxResult == 0)
            {
                if (this.IsStop)
                {
                    FormMessageBox.SetClose(2);
                    break;
                }
                this.GetPower();
                Thread.Sleep(50);
            }
            Action<string, string, string> readingCallback = this.readingCallback;
            if (readingCallback != null)
                readingCallback("-", "-", "-");
            if (FormMessageBox.MessageBoxResult == 2)
                this.IsStop = true;
            return FormMessageBox.MessageBoxResult;
        }

        public void SetReadingInfo(double wl, int ch, string unit)
        {
            if (wl == double.MinValue || ch == int.MinValue || string.IsNullOrEmpty(unit))
                return;
            if (wl != this.currentWavelength)
                this.currentWavelength = wl;
            this.currentChannel = ch;
            this.currentUnit = unit;
        }

        private void SaveAction()
        {
            Dictionary<int, string> testSNs = new Dictionary<int, string>();
            int num1 = int.MinValue;
            bool flag = true;
            this._sn.Clear();
            for (int index = 0; index < this.MeasurementTasks.Count; ++index)
            {
                testSNs[this.MeasurementTasks[index].TestOrderID] = this.MeasurementTasks[index].TestSN;
                this._sn.Add(this.MeasurementTasks[index].TestSN);
                if (!this.MeasurementTasks[index].Save())
                {
                    this.ShowMessage(3, "保存" + this.MeasurementTasks[index].TestSN + "数据失败");
                    flag = false;
                }
                int testResult = this.MeasurementTasks[index].TestResult;
                if (testResult > 0)
                    ++this.PassCount;
                else
                    ++this.FailCount;
                num1 = Math.Max(num1, testResult);
                ResultSetting resultSetting = BaseSettingsManager.Get<ResultSettings>()[num1];
                string str1 = this.IsStop ? "手动停止测试" : resultSetting.ResultText;
                if (!flag)
                {
                    string str2 = str1 + ", 保存数据失败";
                    Action<int, int, string, int> tipCallback = this.tipCallback;
                    if (tipCallback != null)
                        tipCallback(index, 2, str2, 0);
                }
                else
                {
                    Action<int, int, string, int> tipCallback = this.tipCallback;
                    if (tipCallback != null)
                        tipCallback(index, num1 > 0 ? 1 : 2, str1, 0);
                }
            }
            //if (!this.printProcess.Setting(this._productID, this._stationID, "", this._operatiorID, this.savePath))
            //    return;
            ////this.printProcess.OnlySave = this.OnlySave;
            //////this.printProcess.PrintAction(this._sn, this._productID);
            /////

            //printProcess.Print(_sn, OnlySave, false, false, exdata.ToDictionary(k => k.Key, v => v.Value));
            Print();

            if (!this.autoTest || this.IsStop || DateTime.Now > this.stopTime)
                return;
            double num2 = (double)(this.intervalTime * 60);
            TimeSpan elapsed = this.stopwatch.Elapsed;
            double totalSeconds1 = elapsed.TotalSeconds;
            double num3;
            double totalSeconds2;
            for (double num4 = num2 - totalSeconds1; num4 >= 0.0; num4 = num3 - totalSeconds2)
            {
                if (this.IsStop)
                    return;
                Action<string> statusCallback = this.statusCallback;
                if (statusCallback != null)
                    statusCallback(string.Format("等待{0}分后测试", (object)Math.Ceiling(num4 / 60.0)));
                Thread.Sleep(1000);
                num3 = (double)(this.intervalTime * 60);
                elapsed = this.stopwatch.Elapsed;
                totalSeconds2 = elapsed.TotalSeconds;
            }
            Action<string> statusCallback1 = this.statusCallback;
            if (statusCallback1 != null)
                statusCallback1("准备下一次测试");
            if (this.IsStop)
                return;
            this.CreateTesk(testSNs);
            this.ProcessIndex = 0;
            ++this.TestCount;
        }

        private BindingList<KeyValuePair<string, string>> exdata = new BindingList<KeyValuePair<string, string>>();

        public void Print()
        {
            if (!this.printProcess.Setting(this._productID, this._stationID, "", this._operatiorID, this.savePath))
                return;
            this.printProcess.OnlySave = this.OnlySave;

            //this.printProcess.PrintAction(this._sn, this._productID);
            printProcess.Print(_sn, OnlySave, true, false, exdata.ToDictionary(k => k.Key, v => v.Value));
        }

        private void CreateTesk(Dictionary<int, string> testSNs)
        {
            this.MeasurementTasks.Clear();
            foreach (KeyValuePair<int, string> testSn in testSNs)
            {
                string sn = testSn.Value;
                if (!string.IsNullOrEmpty(sn))
                    this.MeasurementTasks.Add((IMeasurementTask)this.MeasurementJob.CreateTask<GeneralMeasurementTask>(this.BatchID, sn, testSn.Key, (int)Program.SystemData.SecretData.DataType));
                this.MeasurementTask = this.MeasurementTasks[0];
            }

            this._productID = this.MeasurementTask.MeasurementJob.ProductInfo.ProductID;
            this._stationID = this.MeasurementTask.MeasurementJob.StationInfo.StationID;
            this._operatiorID = this.MeasurementTask.MeasurementJob.WorkInfo.WorkInfoOperator;
        }

        private void ConnectAction()
        {
            if (this.MeasurementTasks.Count < 1)
            {
                FormMessageBox.SetShow((Form)null, "测试错误", "请至少选择一个产品测试", 4);
                while (!this.IsStop && FormMessageBox.MessageBoxResult == 0)
                    Thread.Sleep(500);
                this.IsStop = true;
            }
            else
            {
                if (Program.SystemData.Setting.Profile.DuplicationCheckType > 0)
                {
                    ModifyTestInfo modifyTestInfo = new ModifyTestInfo();
                    foreach (IMeasurementTask measurementTask in this.MeasurementTasks)
                    {
                        ActionResult<Guid> lastTestInfo = modifyTestInfo.GetLastTestInfo(this.MeasurementJob.ProductInfo.ProductID, this.MeasurementJob.StationInfo.StationID, measurementTask.TestSN, true);
                        if (lastTestInfo.Status)
                        {
                            Guid data = lastTestInfo.Data;
                            if (lastTestInfo.Data != Guid.Empty)
                            {
                                Action<int, int, string, int> tipCallback = this.tipCallback;
                                if (tipCallback != null)
                                    tipCallback(measurementTask.TestOrderID, 2, measurementTask.TestSN + "重复测试", 0);
                                FormMessageBox.SetShow((Form)null, "重复测试", "系统检查到 " + measurementTask.TestSN + " 已经测试\r\n请确认SN号码是否重号或者产品多次测试。", 3);
                                while (!this.IsStop && FormMessageBox.MessageBoxResult == 0)
                                    Thread.Sleep(500);
                                if (FormMessageBox.MessageBoxResult != 1)
                                {
                                    this.IsStop = true;
                                    return;
                                }
                            }
                        }
                    }
                }
                if (this.MeasurementController.Connect())
                    return;
                FormMessageBox.SetShow((Form)null, "仪器错误", "连接仪器失败\r\n" + this.MeasurementController.ErrorString, 4);
                while (!this.IsStop && FormMessageBox.MessageBoxResult == 0)
                    Thread.Sleep(500);
                this.IsStop = true;
            }
        }

        public override bool RunProcess()
        {
            if (this.MeasurementController != null && this.MeasurementJob != null && this.testCallback != null && this.statusCallback != null)
                return base.RunProcess();
            AppFramework.Context.ShowError("系统未初始化完成，无法进行测试", "开始测试");
            return false;
        }

        public void SetMeasurementSetting(
          bool auto,
          DateTime endTime,
          int interval,
          Dictionary<int, string> sns)
        {
            this.autoTest = auto;
            this.stopTime = endTime;
            this.intervalTime = interval;
            this.startTime = DateTime.Now;
            this.TestCount = 1;
            this.BatchID = Guid.NewGuid();
            this.CreateTesk(sns);
        }

        public void Register(MeasurementController measurement, MeasurementJobInformation task)
        {
            this.MeasurementController = measurement;
            this.MeasurementJob = task;
        }

        public void RegisterCallback(
          Action<DateTime, int, int, string, Guid, string, string, int> testBack,
          Action<string> statusBack,
          Action<int, int, string, int> msgBack,
          Action<double, int, string> infoBack,
          Action<string, string, string> readingBack)
        {
            this.testCallback = testBack;
            this.statusCallback = statusBack;
            this.tipCallback = msgBack;
            this.testInfoCallback = infoBack;
            this.readingCallback = readingBack;
        }
    }
}