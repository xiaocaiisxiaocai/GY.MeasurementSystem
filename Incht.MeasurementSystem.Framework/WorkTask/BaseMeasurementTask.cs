using Incht.BusinessLogic;
using Incht.BusinessLogic.DomainModel;
using Incht.BusinessLogic.Model;
using Incht.BusinessLogic.Repository;
using Incht.Common.Extensions;
using Incht.MeasurementSystem.Framework.BaseSettings;
using Incht.MeasurementSystem.Framework.Calculate;
using Incht.MeasurementSystem.Framework.Calculate.Measuring;
using Incht.MeasurementSystem.Framework.Calculate.TestData;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Framework.WorkTask
{
    public abstract class BaseMeasurementTask : IMeasurementTask
    {
        public MeasurementJobInformation MeasurementJob { private set; get; }

        public Guid TestID
        {
            get
            {
                return testInfo.TestID;
            }
        }

        public string TestSN
        {
            get
            {
                return testInfo.SN;
            }
        }

        public int TestResult
        {
            get
            {
                return testInfo.TestResult;
            }
        }

        public int TestOrderID { private set; get; }

        public TestDataCollection TestData { private set; get; }

        public DateTime StartTime
        {
            get
            {
                return testInfo.StartTestDateTime;
            }
        }

        private readonly TestInfoRepository testInfoRepository;
        protected readonly TestInfo testInfo;

        public BaseMeasurementTask()
        {
            testInfoRepository = DbFactory.Repository<TestInfoRepository>(false);
            testInfo = testInfoRepository.GetData(Guid.Empty);
        }

        public virtual bool Start(
            MeasurementJobInformation job,
            Guid batchID,
            string sn,
            int order,
            int saveType)
        {
            MeasurementJob = job;
            TestOrderID = order;

            TestData = new TestDataCollection(
                job.SpecData.TestSystemGroups.Where(q => job.SpecData.WorkInfoSpecItems.Any(a => a.TestGroupID == q.TestGroupID)).Select(q => q.TestGroupTestType).ToArray(),
                job.SpecData.TempSetting,
                job.SpecData.Ports);

            testInfo.WorkInfoID = job.WorkInfo.WorkInfoID;
            testInfo.SN = sn;
            testInfo.TestItemSetting = batchID.ToString();
            testInfo.TempSetting = string.Join(",", job.SpecData.TempSetting);
            testInfo.TestSaveType = saveType;
            testInfo.StartTestDateTime = DateTime.Now;
            testInfo.TestResult = -1;
            return true;
        }

        public virtual bool Save(IList<Func<TestInfo, bool>> saveActions = null)
        {
            if (testInfo.TestItems.Count < 1)
                return false;
            testInfo.EndTestDateTime = DateTime.Now;
            testInfo.TestResult = testInfo.TestItems.Min(q => q.ItemResult);
            if (testInfo.TestItems.Count != MeasurementJob.SpecData.WorkInfoSpecItems.Count)
            {
                testInfo.TestResult = -1;
            }

            if (!SaveToDataBase())
                return false;

            if (saveActions == null)
                return true;

            foreach (var action in saveActions)
            {
                try
                {
                    if (!action(testInfo))
                        return false;
                }
                catch (Exception)
                {
                    return false;
                }
            }
            return true;
        }


        private bool SaveToDataBase()
        {
            StringBuilder sbPath = new StringBuilder();
            AddPath(sbPath, "TestInfo");
            AddPath(sbPath, testInfo.StartTestDateTime.ToString("yyyyMM"));
            AddPath(sbPath, MeasurementJob.ProductInfo.ProductName);
            AddPath(sbPath, testInfo.SN);
            AddPath(sbPath, testInfo.StartTestDateTime.ToString("yyyyMMddHHmmss"));

            testInfo.TestSourceSetting = sbPath.ToString();

            var tsource = new Dictionary<string, string>();
            //归零值
            for (int i = 0; i < 3; i++)
            {
                tsource[$"Reference{i}"] = MeasurementJob.ReferenceData.ToSerializableData(i);
            }

            //源数据
            foreach (var item in BaseSettingsManager.Get<TestTypeSetting>())
            {
                if (item.TestDataType == null)
                    continue;

                var source = TestData.GetTestData(item.Name);
                if (source == null)
                    continue;
                tsource[$"Source_{item.Name}"] = source.GetTestData().ToJsonString();
            }

            return BusinessLogic.Controller.ModifyTestInfo.SaveTestInfo(testInfo, tsource);
        }

        private void AddPath(StringBuilder path, string strFileName)
        {
            var rBuilder = new StringBuilder(strFileName);
            foreach (char rInvalidChar in Path.GetInvalidFileNameChars())
            {
                rBuilder.Replace(rInvalidChar.ToString(), string.Empty);
            }
            rBuilder.Append("\\");
            path.Append(rBuilder.ToString());
        }

        public virtual bool ContainsTestData(string type, string temp, int port, double dataID)
        {
            if (!TestData.Contains(type, temp, port, dataID))
                return false;

            return true;
        }

        public virtual bool AddTestData(string type, string temp, int port, SortedList<double, PointTestItem> data)
        {
            return TestData.Add(type, temp, port, data);
        }


        public virtual MeasurementTestResult MeasurementTest(Guid specItemID)
        {
            var item = default(WorkInfoSpecItem);
            var testResult = Calculate(specItemID, out item);
            if (item == null)
                return testResult;

            testInfo.TestItems.RemoveAll(q => q.OrderID == item.OrderID);
            testInfo.TestItems.Add(
                new TestItem()
                {
                    TestItemID = Guid.NewGuid(),
                    TestID = testInfo.TestID,
                    SystemID = item.SystemID,
                    ItemName = item.ItemName,
                    TestTemp = item.TestTemp,
                    TestInfo = item.TestSetting,
                    ComputeSetting = item.ComputeSetting.ToJsonString(),
                    ItemValue = testResult.Data == double.MinValue ? "0" : testResult.Data.ToString(),
                    ItemResult = testResult.Result,
                    OrderID = item.OrderID
                });

            return testResult;
        }

        private MeasurementTestResult Calculate(Guid specItemID, out WorkInfoSpecItem item)
        {
            item = MeasurementJob.SpecData.WorkInfoSpecItems.FirstOrDefault(q => q.SpecItemID == specItemID);
            if (item == null)
            {
                return new MeasurementTestResult()
                {
                    Result = -1,
                    Message = "规格异常",
                    Data = 0D
                };
            }

            var testResult = MeasuringManager.Calculate(
                    MeasurementJob.ReferenceData,
                    TestData,
                    item.SystemTypeID,
                    item.TestGroupTestType,
                    item.TestTemp,
                    item.PortSetting,
                    item.TestSetting
                    );
           
            if (testResult.Result < 1)
                return testResult;

            if (testResult.Data == double.MinValue)
            {
                testResult.Result = -1;
                testResult.Message = "计算结果出错";
                return testResult;
            }

            testResult.Result = 0;
            foreach (var resultSetting in BaseSettingsManager.Get<ResultSettings>().NeedSettingResult.OrderBy(q => q.ResultID))
            {
                ComputeSettingItem computeItem = default(ComputeSettingItem);
                if (!item.ComputeSetting.TryGetValue(resultSetting.ResultID, out computeItem))
                {
                    testResult.Result = -1;
                    testResult.Message = "规格判断标准设置错误";
                    return testResult;
                }
                if (string.IsNullOrEmpty(computeItem.ComputeValue))
                    continue;

                if (OperatorManager.GetOperator(computeItem.ComputeSign).GetComputeResult(computeItem.ComputeValue, testResult.Data))
                {
                    testResult.Result = resultSetting.ResultID;
                    testResult.Message = $"{item.ItemName} 通过";
                }
                else
                    testResult.Message = "结果不符合规格";
            }

            return testResult;
        }
    }
}
