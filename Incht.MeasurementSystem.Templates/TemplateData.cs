using Incht.BusinessLogic.DomainModel;
using Incht.BusinessLogic.Model;
using Incht.Common.Extensions;
using Incht.Common.Log;
using Incht.MeasurementSystem.Framework.BaseSettings;
using Incht.MeasurementSystem.Framework.Calculate;
using Incht.MeasurementSystem.Framework.Calculate.Measuring;
using Incht.MeasurementSystem.Framework.Calculate.TestData;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Incht.MeasurementSystem.Templates
{
    public class TemplateData
    {
        private TestInfo testInfo;
        private TestDataCollection collection;
        private ReferenceData referenceData;
        private readonly Dictionary<string, string> fieldValues;
        private readonly Dictionary<string, string> exData;
        private string[] tempSetting;
        private Guid classID = Guid.Empty;

        public string ErrorString { private set; get; }

        public TemplateData()
        {
            this.ErrorString = "";
            this.fieldValues = new Dictionary<string, string>((IEqualityComparer<string>)StringComparer.OrdinalIgnoreCase);
            this.exData = new Dictionary<string, string>((IEqualityComparer<string>)StringComparer.OrdinalIgnoreCase);
        }

        public bool SetData(TestInfoData data1, Dictionary<string, string> data2)
        {
            if (data1 == null)
            {
                this.ErrorString = "测试数据为空";
                return false;
            }
            this.tempSetting = data1.TestInfo.TempSetting.Split(",");
            if (data2 != null)
            {
                foreach (KeyValuePair<string, string> keyValuePair in data2)
                    this.exData.Add(keyValuePair.Key, keyValuePair.Value);
            }
            this.testInfo = data1.TestInfo;
            this.classID = data1.ProductInfo.ProductClassID;
            int[] ports = BaseSettingsManager.Get<SystemGroupSetting>().GetPorts(this.classID);
            List<string> stringList = new List<string>();
            foreach (TestSource testSource in data1.TestSources)
            {
                string sourceType = testSource.SourceType;
                if (BaseSettingsManager.Get<TestTypeSetting>().ContainsType(sourceType))
                    stringList.Add(sourceType);
            }
            this.collection = new TestDataCollection(stringList.ToArray(), this.tempSetting, ports);
            foreach (TestSource testSource in data1.TestSources)
            {
                string sourceType = testSource.SourceType;
                if (stringList.Contains(sourceType))
                {
                    foreach (KeyValuePair<string, Dictionary<int, SortedList<double, TPointTestItem>>> keyValuePair1 in testSource.SourceData)
                    {
                        string key1 = keyValuePair1.Key;
                        foreach (KeyValuePair<int, SortedList<double, TPointTestItem>> keyValuePair2 in keyValuePair1.Value)
                        {
                            int key2 = keyValuePair2.Key;
                            SortedList<double, PointTestItem> data = new SortedList<double, PointTestItem>();
                            foreach (KeyValuePair<double, TPointTestItem> keyValuePair3 in keyValuePair2.Value)
                            {
                                double key3 = keyValuePair3.Key;
                                TPointTestItem d = keyValuePair3.Value;
                                data.Add(key3, new PointTestItem(d));
                            }
                            this.collection.Add(sourceType, key1, key2, data);
                        }
                    }
                }
            }
            this.referenceData = new ReferenceData(Guid.Empty, false);
            for (int index = 0; index < data1.ReferenceData.Count; ++index)
            {
                foreach (KeyValuePair<int, SortedList<double, TPointTestItem>> keyValuePair4 in data1.ReferenceData[index])
                {
                    int key = keyValuePair4.Key;
                    foreach (KeyValuePair<double, TPointTestItem> keyValuePair5 in keyValuePair4.Value)
                    {
                        PointTestItem data = new PointTestItem(keyValuePair5.Value);
                        this.referenceData.AddReference(index, key, data);
                    }
                }
            }
            this.exData["sn"] = data1.TestInfo.SN;
            this.exData["csn"] = data1.CustomerSN;
            this.exData["workorder"] = data1.WorkInfo.WorkOrderID;
            this.exData["id"] = data1.WorkInfo.WorkOrderID;
            this.exData["workorderid"] = data1.WorkInfo.WorkOrderID;
            this.exData["productcode"] = data1.ProductInfo.ProductCode;
            this.exData["productname"] = data1.ProductInfo.ProductName;
            this.exData["stationname"] = data1.StationInfo.StationName;
            this.exData["operator"] = data1.WorkInfo.WorkInfoOperator;
            this.exData["room"] = this.tempSetting.Length != 0 ? this.tempSetting[0] : "";
            this.exData["low"] = this.tempSetting.Length > 1 ? this.tempSetting[1] : "";
            this.exData["high"] = this.tempSetting.Length > 2 ? this.tempSetting[2] : "";
            this.exData["productremark"] = data1.ProductInfo.ProductRemark;
            string[] strArray = data1.ProductInfo.ProductRemark.Split("\r\n");
            for (int index = 0; index < strArray.Length; ++index)
                this.exData[string.Format("productremark[{0}]", (object)index)] = strArray[index];
            return true;
        }

        public bool InitializeFields(List<string> fieldTag)
        {
            if (this.testInfo == null)
            {
                this.ErrorString = "请先设置测试数据";
                return false;
            }
            this.fieldValues.Clear();
            foreach (string str1 in fieldTag)
            {
                string str2;
                if (this.exData.ContainsKey(str1))
                    str2 = this.exData[str1];
                else if (this.StartsWithOrdinalIgnoreCase(str1, "testdate"))
                {
                    string[] strArray = str1.Split(':');
                    str2 = strArray.Length <= 1 ? this.testInfo.StartTestDateTime.ToString("yyyy-MM-dd") : this.testInfo.StartTestDateTime.ToString(strArray[1]);
                }
                else if (this.StartsWithOrdinalIgnoreCase(str1, "date"))
                {
                    DateTime now = DateTime.Now;
                    string[] strArray = str1.Split(':');
                    str2 = strArray.Length <= 1 ? now.ToString("yyyy-MM-dd") : now.ToString(strArray[1]);
                }
                else
                    str2 = this.GetTagValue(str1);
                this.fieldValues[str1] = str2;
            }
            return true;
        }

        public Dictionary<string, string> GetFields() => this.fieldValues;

        private string GetTagValue(string tag)
        {
            int temp = 0;
            int round = -1;
            int port = int.MinValue;
            int type = 0;
            string tagString = tag;
            string stringTemp = "";
            tagString = this.GetRound(tagString, out round);
            tagString = this.GetTemperature(tagString, out temp);
            tagString = this.GetPort(tagString, out port);
            tagString = this.GetDataType(tagString, out type);
            if (type == int.MinValue)
                return tagString;
            if (temp > this.tempSetting.Length)
                return "";
            if (temp >= 0)
                stringTemp = this.tempSetting[temp];
            List<TestItem> list1 = this.testInfo.TestItems.Where<TestItem>((Func<TestItem, bool>)(q =>
            {
                if (!(q.ItemName == tagString) || !string.IsNullOrEmpty(stringTemp) && !(q.TestTemp == stringTemp))
                    return false;
                return port == int.MinValue || BaseSettingsManager.Get<SystemGroupSetting>().GetTestSystemItem(q.SystemID).PortSetting == port;
            })).ToList<TestItem>();
            if (list1.Count > 0)
                return this.GetTestValue(list1, type, round);
            string setting = "";
            string setting1 = this.GetSetting(tagString, out setting);
            TestSystem testSystem = BaseSettingsManager.Get<SystemGroupSetting>().GetTestSystemItem(this.classID, setting1, port);
            if (testSystem == null)
                return "";
            List<TestItem> list2 = this.testInfo.TestItems.Where<TestItem>((Func<TestItem, bool>)(q =>
            {
                if (!(q.SystemID == testSystem.SystemID) || !string.IsNullOrEmpty(setting) && !(q.TestInfo == setting))
                    return false;
                return string.IsNullOrEmpty(stringTemp) || q.TestTemp == stringTemp;
            })).ToList<TestItem>();
            if (list2 != null)
                return this.GetTestValue(list2, type, round);
            try
            {
                TestSystemGroup testSystemGroup = BaseSettingsManager.Get<SystemGroupSetting>().GetTestSystemGroup(testSystem.TestGroupID);
                if (testSystemGroup == null)
                    return "";
                MeasurementTestResult measurementTestResult = MeasuringManager.Calculate(this.referenceData, this.collection, testSystem.SystemTypeID, testSystemGroup.TestGroupTestType, stringTemp, testSystem.PortSetting, setting);
                if (measurementTestResult.Result > -1 && measurementTestResult.Data != double.MinValue)
                    return round < 0 ? measurementTestResult.Data.ToString() : Math.Round(measurementTestResult.Data, round).ToString();
            }
            catch (Exception ex)
            {
                LogHelper.WriteLog(nameof(TemplateData), ex);
            }
            return "";
        }

        public string GetTestValue(List<TestItem> items, int type, int round)
        {
            if (items.Count < 1)
                return "";
            string format = "F3";
            if (round > -1)
                format = string.Format("F{0}", (object)round);
            double num = type <= 0 ? (type >= 0 ? items.FirstOrDefault<TestItem>().ItemValue.CastTo<double>(double.MinValue) : items.Min<TestItem>((Func<TestItem, double>)(q => q.ItemValue.CastTo<double>(double.MinValue)))) : items.Max<TestItem>((Func<TestItem, double>)(q => q.ItemValue.CastTo<double>(double.MinValue)));
            return num == double.MinValue ? "" : num.ToString(format);
        }

        private string GetDataType(string data, out int type)
        {
            string dataType = data;
            type = 0;
            if (dataType.StartsWith(">>"))
            {
                type = 1;
                dataType = dataType.Substring(2, dataType.Length - 2);
            }
            else if (dataType.StartsWith("<<"))
            {
                type = -1;
                dataType = dataType.Substring(2, dataType.Length - 2);
            }
            else if (dataType.StartsWith("^^"))
            {
                type = int.MinValue;
                dataType = dataType.Substring(2, dataType.Length - 2);
            }
            return dataType;
        }

        private string GetSetting(string data, out string setting)
        {
            string[] strArray = data.Split("@");
            setting = "";
            if (strArray.Length < 2)
                return data;
            setting = strArray[1];
            return strArray[0];
        }

        private string GetPort(string data, out int port)
        {
            string[] strArray = data.Split("#");
            port = int.MinValue;
            if (strArray.Length < 2)
                return data;
            port = strArray[1].CastTo<int>(int.MinValue);
            return strArray[0];
        }

        private string GetTemperature(string data, out int temp)
        {
            string[] strArray = data.Split(":");
            temp = 0;
            if (strArray.Length < 2)
                return data;
            string tag = strArray[1];
            if (this.EqualsOrdinalIgnoreCase(tag, "A"))
                temp = -1;
            else if (this.EqualsOrdinalIgnoreCase(tag, "N") || this.EqualsOrdinalIgnoreCase(tag, "0"))
                temp = 0;
            else if (this.EqualsOrdinalIgnoreCase(tag, "L") || this.EqualsOrdinalIgnoreCase(tag, "1"))
                temp = 2;
            else if (this.EqualsOrdinalIgnoreCase(tag, "H") || this.EqualsOrdinalIgnoreCase(tag, "2"))
                temp = 1;
            else if (tag.Contains(tag) && !string.IsNullOrEmpty(tag))
                temp = Array.IndexOf<string>(this.tempSetting, tag);
            return strArray[0];
        }

        private string GetRound(string data, out int round)
        {
            string[] strArray = data.Split("$");
            round = -1;
            if (strArray.Length < 2)
                return data;
            round = strArray[1].ExtendToInt(-1);
            return strArray[0];
        }

        private bool StartsWithOrdinalIgnoreCase(string tag, string value)
        {
            return tag.StartsWith(value, StringComparison.OrdinalIgnoreCase);
        }

        private bool EqualsOrdinalIgnoreCase(string tag, string value)
        {
            return tag.Equals(value, StringComparison.OrdinalIgnoreCase);
        }
    }
}
