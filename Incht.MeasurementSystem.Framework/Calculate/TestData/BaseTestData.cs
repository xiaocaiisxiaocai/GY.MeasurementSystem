using Incht.Common.Extensions;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Framework.Calculate.TestData
{
    public abstract class BaseTestData : ITestData
    {
        protected Dictionary<string, Dictionary<int, SortedList<double, PointTestItem>>> testData;

        public BaseTestData()
        {
           
        }

        public bool CreateDataStruct(string[] temps, int[] ports)
        {
            testData = new Dictionary<string, Dictionary<int, SortedList<double, PointTestItem>>>();
            foreach (var temp in temps)
            {
                if (string.IsNullOrEmpty(temp))
                    continue;

                testData[temp] = new Dictionary<int, SortedList<double, PointTestItem>>();
                foreach (var p in ports)
                {
                    testData[temp][p] = new SortedList<double, PointTestItem>();
                }
            }
            return true;
        }


        public virtual bool AddDataItem(string temp, int port, double dataID, PointTestItem data)
        {
            if (!testData.ContainsKey(temp))
                return false;

            if (!testData[temp].ContainsKey(port))
                return false;

            if (testData[temp][port].ContainsKey(dataID))
                testData[temp][port].Remove(dataID);

            testData[temp][port].Add(dataID, data);

            return true;
        }

        public virtual bool AddDataRange(string temp, int port, SortedList<double, PointTestItem> data)
        {

            if (!testData.ContainsKey(temp))
                return false;

            if (!testData[temp].ContainsKey(port))
                return false;

            foreach (var item in data)
            {
                if (testData[temp][port].ContainsKey(item.Key))
                    testData[temp][port].Remove(item.Key);

                testData[temp][port].Add(item.Key, item.Value);
            }

            return true;
        }

        public virtual bool SetData(string temp, int port, SortedList<double, PointTestItem> data)
        {
            if (!testData.ContainsKey(temp))
                return false;

            if (!testData[temp].ContainsKey(port))
                return false;

            testData[temp][port].Clear();
            foreach (var item in data)
            {
                if (testData[temp][port].ContainsKey(item.Key))
                    testData[temp][port].Remove(item.Key);

                testData[temp][port].Add(item.Key, item.Value);
            }

            return true;
        }
        
        public virtual bool ContainsDataItem(string temp, int port, double dataID)
        {
            if (!testData.ContainsKey(temp))
                return false;

            if (!testData[temp].ContainsKey(port))
                return false;

            if (dataID == -1)
                return testData[temp][port].Count > 0;

            return testData[temp][port].ContainsKey(dataID);
        }

        public virtual SortedList<double, PointTestItem> GetData(string temp, int port)
        {
            if (!testData.ContainsKey(temp))
                return new SortedList<double, PointTestItem>();

            if (!testData[temp].ContainsKey(port))
                return new SortedList<double, PointTestItem>();

            return  testData[temp][port];
        }

        public virtual IList<PointTestItem> GetDataList(string temp, int port)
        {
            if (!testData.ContainsKey(temp))
                return new List<PointTestItem>();

            if (!testData[temp].ContainsKey(port))
                return new List<PointTestItem>();

            return testData[temp][port].Values;
        }

        public virtual PointTestItem GetDataItem(string temp, int port, double dataID)
        {
            if (!testData.ContainsKey(temp))
                return default(PointTestItem);

            if (!testData[temp].ContainsKey(port))
                return default(PointTestItem);

            if(!testData[temp][port].ContainsKey(dataID))
                return default(PointTestItem);

            return testData[temp][port][dataID];
        }

        public virtual Dictionary<string, Dictionary<int, SortedList<double, PointTestItem>>> GetTestData()
        {
            return testData;
        }

        public string ToSerializableData()
        {
            return testData.ToJsonString();
        }
    }
}
