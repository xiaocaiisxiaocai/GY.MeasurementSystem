using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Framework.Calculate.TestData
{
    public interface ITestData
    {
        bool CreateDataStruct(string[] temps, int[] ports);

        string ToSerializableData();

        bool ContainsDataItem(string temp, int port, double dataID);
        bool AddDataItem(string temp, int port, double dataID, PointTestItem data);
        bool AddDataRange(string temp, int port, SortedList<double, PointTestItem> data);
        bool SetData(string temp, int port, SortedList<double, PointTestItem> data);
        SortedList<double, PointTestItem> GetData(string temp, int port);
        IList<PointTestItem> GetDataList(string temp, int port);
        Dictionary<string, Dictionary<int, SortedList<double, PointTestItem>>> GetTestData();
        PointTestItem GetDataItem(string temp, int port, double dataID);
    }
}
