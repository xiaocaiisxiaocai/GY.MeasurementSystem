using Incht.BusinessLogic.DomainModel;
using Incht.MeasurementSystem.Framework.Calculate.Measuring;
using Incht.MeasurementSystem.Framework.Calculate.TestData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Framework.WorkTask
{
    public interface IMeasurementTask
    {
        /// <summary>
        /// 测试任务
        /// </summary>
        MeasurementJobInformation MeasurementJob { get; }

        /// <summary>
        /// 测试ID
        /// </summary>
        Guid TestID { get; }

        /// <summary>
        /// 测试SN
        /// </summary>
        string TestSN { get; }

        /// <summary>
        /// 测试项次
        /// </summary>
        int TestOrderID { get; }

        /// <summary>
        /// 开始时间
        /// </summary>
        DateTime StartTime {  get; }

        /// <summary>
        /// 测试原始数据
        /// </summary>
        TestDataCollection TestData { get; }

        /// <summary>
        /// 测试结果
        /// </summary>
        int TestResult { get; }

        /// <summary>
        /// 启动测试任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="batchID"></param>
        /// <param name="sn"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        bool Start(MeasurementJobInformation task, Guid batchID, string sn, int order, int saveType);

        /// <summary>
        /// 是否存在测试数据
        /// </summary>
        /// <param name="specItemID"></param>
        /// <returns></returns>
        bool ContainsTestData(string type, string temp, int port, double dataID);

        /// <summary>
        /// 添加扫描数据
        /// </summary>
        /// <param name="type"></param>
        /// <param name="temp"></param>
        /// <param name="port"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        bool AddTestData(string type, string temp, int port, SortedList<double, PointTestItem> data);

        /// <summary>
        /// 计算测试结果
        /// </summary>
        /// <param name="specItemID"></param>
        /// <returns></returns>
        MeasurementTestResult MeasurementTest(Guid specItemID);

        /// <summary>
        /// 停止并保存测试数据
        /// </summary>
        /// <param name="type">saveActions</param>
        /// <returns></returns>
        bool Save(IList<Func<TestInfo, bool>> saveActions = null);
    }
}
