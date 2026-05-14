using Incht.BusinessLogic.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;
using Incht.MeasurementSystem.Framework.Calculate.TestData;
using Incht.MeasurementSystem.Framework.Calculate;
using Incht.Common.Extensions;

namespace Incht.MeasurementSystem.Framework.BaseSettings
{
    public static class TestTypeItemExtensions
    {
        public static bool AddData(this TestTypeItem item, Dictionary<string, ITestData> testDatas, string temp, int port, SortedList<double, PointTestItem> data)
        {
            if (!testDatas.ContainsKey(item.ID))
                return false;
            var testData = testDatas[item.ID];
            switch (item.ID)
            {
                case "None":
                    break;
                case "Swept":
                case "SweptPDL":
                    return testData.SetData(temp, port, data);
                case "Point":
                case "PointPDL":
                case "RL":
                case "Manual":
                    return testData.AddDataRange(temp, port, data);
                default:
                    return false;
            }

            return true;
        }

        public static bool ContainsData(this TestTypeItem item, Dictionary<string, ITestData> testDatas, string temp, int port, double dataID)
        {
            if (!testDatas.ContainsKey(item.ID))
                return false;
            var testData = testDatas[item.ID];
            switch (item.ID)
            {
                case "None":
                    return true;
                case "Swept":
                case "SweptPDL":
                    return testData.ContainsDataItem(temp, port, -1D);
                case "Point":
                case "PointPDL":
                case "RL":
                case "Manual":
                    return testData.ContainsDataItem(temp, port, dataID);
                default:
                    return false;
            }
        }

        public static ITestData CreatTestData(this TestTypeItem item, string[] temps, int[] ports)
        {
            var data = default(ITestData);
            if (item.TestDataType == null)
                return data;

            data = Activator.CreateInstance(item.TestDataType) as ITestData;
            if (data == null)
                return data;

            data.CreateDataStruct(temps, ports);

            return data;
        }
    }

    public class TestTypeSetting : IEnumerable<TestTypeItem>, IBaseSetting
    {
        private readonly List<TestTypeItem> testTypes;

        public TestTypeSetting()
        {
            testTypes = new List<TestTypeItem>();

            testTypes.Add(
                new TestTypeItem()
                {
                    ID = "None",
                    Name = "None",
                    Description = "已有数据计算",
                    TestDataType = null
                });

            /*
            testTypes.Add(
                new TestTypeItem()
                {
                    ID = "Swept",
                    Name = "Swept",
                    Description = "扫描测试",
                    TestDataType = typeof(GeneralTestData)
                });
            testTypes.Add(
                new TestTypeItem()
                {
                    ID = "SweptPDL",
                    Name = "SweptPDL",
                    Description = "PDL扫描测试",
                    TestDataType = typeof(GeneralTestData)
                });
            */
            testTypes.Add(
                new TestTypeItem()
                {
                    ID = "Point",
                    Name = "Point",
                    Description = "单点测试",
                    TestDataType = typeof(GeneralTestData)
                });
            testTypes.Add(
                new TestTypeItem()
                {
                    ID = "PointPDL",
                    Name = "PointPDL",
                    Description = "PDL单点测试",
                    TestDataType = typeof(GeneralTestData)
                });
            testTypes.Add(
                new TestTypeItem()
                {
                    ID = "RL",
                    Name = "RL",
                    Description = "单点回损测试",
                    TestDataType = typeof(GeneralTestData)
                });
            /*
            testTypes.Add(
                new TestTypeItem()
                {
                    ID = "Manual",
                    Name = "Manual",
                    Description = "手动测试数据",
                    TestDataType = typeof(GeneralTestData)
                });
               */

        }

        public bool ContainsType(string id)
        {
            return testTypes.Any(q => q.ID.Equals(id, StringComparison.OrdinalIgnoreCase));
        }

        public TestTypeItem this[string id]
        {
            get
            {
                return testTypes.FirstOrDefault(q => q.ID.Equals(id, StringComparison.OrdinalIgnoreCase));
            }
        }



        public List<KeyValuePair<string, string>> GetDataSource()
        {
            return testTypes.Select(q => new KeyValuePair<string, string>(q.ID, q.Description)).ToList();
        }

        public IEnumerator<TestTypeItem> GetEnumerator()
        {
            return testTypes.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return testTypes.GetEnumerator();
        }
    }
}
