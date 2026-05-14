using Incht.Common.Extensions;
using Incht.MeasurementSystem.Framework.BaseSettings;
using Incht.MeasurementSystem.Framework.Calculate.Measuring;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Framework.Calculate.TestData
{
    /// <summary>
    /// 测试原始数据集合
    /// </summary>
    public class TestDataCollection
    {
        private readonly Dictionary<string, ITestData> testData;
        private readonly static TestTypeSetting typeSetting = BaseSettingsManager.Get<TestTypeSetting>();
        private readonly Dictionary<string, double> tempData;

        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="types">类型</param>
        /// <param name="temps">文档</param>
        /// <param name="ports">端口</param>
        public TestDataCollection(string[] types, string[] temps, int[] ports)
        {
            tempData = new Dictionary<string, double>();
            testData = new Dictionary<string, ITestData>();
            foreach (var type in types)
            {
                var typeItem = typeSetting[type];
                if (typeItem == null || typeItem.TestDataType == null)
                    continue;
                var data = typeItem.CreatTestData(temps, ports);
                if (data == null)
                    continue;

                testData[typeItem.ID] = data;
            }
        }

        public void SetTempData(string key, double value)
        {
            tempData[key] = value;
        }

        public bool TryGetTempData(string key, out double value)
        {
            return tempData.TryGetValue(key, out value);
        }

        public bool Contains(string type, string temp, int port, double dataID)
        {
            var testType = typeSetting[type];
            if (testType == null)
                return false;

            return testType.ContainsData(testData, temp, port, dataID);
        }

        public bool Add(string type, string temp, int port, SortedList<double, PointTestItem> data)
        {
            var testType = typeSetting[type];
            if (testType == null)
                return false;

            return testType.AddData(testData, temp, port, data);
        }


        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="types"></param>
        /// <returns></returns>
        public ITestData GetTestData(params string[] types)
        {
            foreach (var type in types)
            {
                if (testData.ContainsKey(type))
                    return testData[type] as ITestData;
            }

            return default(ITestData);
        }
    }
}
