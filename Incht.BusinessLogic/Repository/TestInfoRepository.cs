using Incht.BusinessLogic.DomainModel;
using Incht.Common.Extensions;
using Incht.Data.Sql;
using Incht.Data.Sql.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Incht.Data;

namespace Incht.BusinessLogic.Repository
{
    public class TestInfoRepository : BaseRepository<TestInfo, Guid>, IRepository
    {
        private const int TestItemQueryBatchSize = 1000;

        public void SetManager(IDbManager manager)
        {
            dbManager = manager;
        }

        public override TestInfo GetData(Guid id, bool getDataOnly = false)
        {
            var data = base.GetData(id, getDataOnly);
            if (IsKeyEmpty(id))
                return data;

            var sql = new SqlQuery("TestItem")
                 .Select("TestItemID")
                 .Select("TestID")
                 .Select("SystemID")
                 .Select("ItemName")
                 .Select("TestTemp")
                 .Select("TestInfo")
                 .Select("ComputeSetting")
                 .Select("ItemValue")
                 .Select("ItemResult")
                 .Select("OrderID").OrderBy("OrderID", true)
                .Where("TestID", data.TestID);

            var list = dbManager.ExecuteList(new SqlQuery("TestItem")
                 .Select("TestItemID")
                 .Select("TestID")
                 .Select("SystemID")
                 .Select("ItemName")
                 .Select("TestTemp")
                 .Select("TestInfo")
                 .Select("ComputeSetting")
                 .Select("ItemValue")
                 .Select("ItemResult")
                 .Select("OrderID").OrderBy("OrderID", true)
                .Where("TestID", data.TestID), (record) =>
                {
                    return new TestItem()
                    {
                        TestItemID = record["TestItemID"].CastTo<Guid>(),
                        TestID = record["TestID"].CastTo<Guid>(),
                        SystemID = record["SystemID"].CastTo<Guid>(),
                        ItemName = record["ItemName"].ToString(),
                        TestTemp = record["TestTemp"].ToString(),
                        TestInfo = record["TestInfo"].ToString(),
                        ComputeSetting = record["ComputeSetting"].ToString(),
                        ItemValue = record["ItemValue"].ToString(),
                        ItemResult = record["ItemResult"].CastTo<int>(),
                        OrderID = record["OrderID"].CastTo<int>()
                    };
                });
            data.TestItems.AddRange(list);
            return data;
        }

        protected override IList<ISqlInstruction> CreateDeleteSql(Guid pTestID)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(new SqlDelete("TestInfo").Where("TestID", pTestID));
            return sql;
        }

        protected override TestInfo CreateEmptyData()
        {
            return new TestInfo()
            {
                TestID = Guid.NewGuid(),
                WorkInfoID = Guid.Empty,
                SN = string.Empty,
                TempSetting = string.Empty,
                TestSaveType = 0,
                TestItemSetting = string.Empty,
                TestSourceSetting = string.Empty,
                TestResult = 0,
                StartTestDateTime = DateTime.Now,
                EndTestDateTime = DateTime.Now,
                TestItems = new List<TestItem>()
            };
        }

        protected override IList<ISqlInstruction> CreateInsertSql(TestInfo pData)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(
                new SqlInsert("TestInfo")
                        .InColumnValue("TestID", pData.TestID)
                        .InColumnValue("WorkInfoID", pData.WorkInfoID)
                        .InColumnValue("SN", pData.SN)
                        .InColumnValue("TempSetting", pData.TempSetting)
                        .InColumnValue("TestSaveType", pData.TestSaveType)
                        .InColumnValue("TestItemSetting", pData.TestItemSetting)
                        .InColumnValue("TestSourceSetting", pData.TestSourceSetting)
                        .InColumnValue("TestResult", pData.TestResult)
                        .InColumnValue("StartTestDateTime", pData.StartTestDateTime)
                        .InColumnValue("EndTestDateTime", pData.EndTestDateTime)
                );

            AddTestItems(sql, pData);
            return sql;
        }

        protected override ISqlInstruction CreateQuerySql(Guid pTestID)
        {
            return new SqlQuery("TestInfo")
                 .Select("TestID")
                 .Select("WorkInfoID")
                 .Select("SN")
                 .Select("TempSetting")
                 .Select("TestSaveType")
                 .Select("TestItemSetting")
                 .Select("TestSourceSetting")
                 .Select("TestResult")
                 .Select("StartTestDateTime")
                 .Select("EndTestDateTime")
                 .Where("TestID", pTestID);
        }

        protected override IList<ISqlInstruction> CreateUpdateSql(TestInfo newData, TestInfo oldData)
        {
            var sql = new List<ISqlInstruction>();
            if (newData.TestID != oldData.TestID)
                return sql;


            sql.Add(new SqlDelete("TestItem").Where("TestID", newData.TestID));
            
            AddTestItems(sql, newData);

            var updateColumnCount = 0;
            var updateSql = new SqlUpdate("TestInfo").Where("TestID", newData.TestID);
            if (newData.WorkInfoID != oldData.WorkInfoID)
            {
                updateSql.Set("WorkInfoID", newData.WorkInfoID);
                updateColumnCount++;
            }
            if (newData.SN != oldData.SN)
            {
                updateSql.Set("SN", newData.SN);
                updateColumnCount++;
            }
            if (newData.TempSetting != oldData.TempSetting)
            {
                updateSql.Set("TempSetting", newData.TempSetting);
                updateColumnCount++;
            }
            if (newData.TestSaveType != oldData.TestSaveType)
            {
                updateSql.Set("TestSaveType", newData.TestSaveType);
                updateColumnCount++;
            }
            if (newData.TestItemSetting != oldData.TestItemSetting)
            {
                updateSql.Set("TestItemSetting", newData.TestItemSetting);
                updateColumnCount++;
            }
            if (newData.TestSourceSetting != oldData.TestSourceSetting)
            {
                updateSql.Set("TestSourceSetting", newData.TestSourceSetting);
                updateColumnCount++;
            }
            if (newData.TestResult != oldData.TestResult)
            {
                updateSql.Set("TestResult", newData.TestResult);
                updateColumnCount++;
            }
            if (newData.StartTestDateTime != oldData.StartTestDateTime)
            {
                updateSql.Set("StartTestDateTime", newData.StartTestDateTime);
                updateColumnCount++;
            }
            if (newData.EndTestDateTime != oldData.EndTestDateTime)
            {
                updateSql.Set("EndTestDateTime", newData.EndTestDateTime);
                updateColumnCount++;
            }
            if (updateColumnCount > 0)
                sql.Add(updateSql);
            return sql;
        }

        private void AddTestItems(IList<ISqlInstruction> sql, TestInfo newData)
        {
            var sqlCount = 0;
            var sbSql = new StringBuilder();
            foreach (var item in newData.TestItems)
            {
                if (sqlCount < 1)
                {
                    sbSql.Append("insert into TestItem (TestItemID,TestID,SystemID,ItemName,TestTemp,TestInfo,ComputeSetting,ItemValue,ItemResult,OrderID) values ");
                }
                else
                {
                    sbSql.Append(", ");
                }
                sbSql.Append($"('{item.TestItemID}','{newData.TestID}','{item.SystemID}','{item.ItemName}','{item.TestTemp}','{item.TestInfo}','{item.ComputeSetting}','{item.ItemValue}',{item.ItemResult},{item.OrderID})");

                sqlCount++;
            }
            sql.Add(new SqlExp(sbSql.ToString()));

            /*
            foreach (var item in newData.TestItems)
            {
                sql.Add(
                 new SqlInsert("TestItem")
                        .InColumnValue("TestItemID", item.TestItemID)
                        .InColumnValue("TestID", newData.TestID)
                        .InColumnValue("SystemID", item.SystemID)
                        .InColumnValue("ItemName", item.ItemName)
                        .InColumnValue("TestTemp", item.TestTemp)
                        .InColumnValue("TestInfo", item.TestInfo)
                        .InColumnValue("ComputeSetting", item.ComputeSetting)
                        .InColumnValue("ItemValue", item.ItemValue)
                        .InColumnValue("ItemResult", item.ItemResult)
                        .InColumnValue("OrderID", item.OrderID)
               );
            }*/
        }

        protected override Converter<IDataRecord, TestInfo> GetConverter()
        {
            return (record) =>
            {
                return new TestInfo()
                {
                    TestID = record["TestID"].CastTo<Guid>(),
                    WorkInfoID = record["WorkInfoID"].CastTo<Guid>(),
                    SN = record["SN"].ToString(),
                    TempSetting = record["TempSetting"].ToString(),
                    TestSaveType = record["TestSaveType"].CastTo<int>(),
                    TestItemSetting = record["TestItemSetting"].ToString(),
                    TestSourceSetting = record["TestSourceSetting"].ToString(),
                    TestResult = record["TestResult"].CastTo<int>(),
                    StartTestDateTime = record["StartTestDateTime"].CastTo<DateTime>(),
                    EndTestDateTime = record["EndTestDateTime"].CastTo<DateTime>(),
                    TestItems = new List<TestItem>()
                };
            };

        }

        protected override bool IsKeyEmpty(Guid pTestID)
        {
            return pTestID == null || pTestID == Guid.Empty;
        }

        public List<TestItem> GetTestItems(IEnumerable<Guid> testIDs)
        {
            var idList = testIDs?
                .Where(q => q != Guid.Empty)
                .Distinct()
                .ToList() ?? new List<Guid>();

            if (idList.Count < 1)
                return new List<TestItem>();

            if (idList.Count <= TestItemQueryBatchSize)
                return GetTestItemsBatch(idList);

            var result = new List<TestItem>();
            for (var i = 0; i < idList.Count; i += TestItemQueryBatchSize)
            {
                var batchIDs = idList.Skip(i).Take(TestItemQueryBatchSize).ToList();
                result.AddRange(GetTestItemsBatch(batchIDs));
            }

            return result;
        }

        private List<TestItem> GetTestItemsBatch(IList<Guid> idList)
        {
            var sql = new StringBuilder();
            sql.AppendLine("SELECT TestItemID, TestID, SystemID, ItemName, TestTemp, TestInfo, ComputeSetting, ItemValue, ItemResult, OrderID");
            sql.Append("FROM TestItem WHERE TestID IN (");

            var parameters = new object[idList.Count];
            for (var i = 0; i < idList.Count; i++)
            {
                if (i > 0)
                    sql.Append(", ");

                sql.Append($"@p{i}");
                parameters[i] = idList[i];
            }

            sql.AppendLine(")");
            sql.AppendLine("ORDER BY TestID ASC, OrderID ASC");

            return dbManager.ExecuteList(sql.ToString(), parameters)
                .Select(record => new TestItem()
                {
                    TestItemID = record[0].CastTo<Guid>(),
                    TestID = record[1].CastTo<Guid>(),
                    SystemID = record[2].CastTo<Guid>(),
                    ItemName = record[3].CastTo(""),
                    TestTemp = record[4].CastTo(""),
                    TestInfo = record[5].CastTo(""),
                    ComputeSetting = record[6].CastTo(""),
                    ItemValue = record[7].CastTo(""),
                    ItemResult = record[8].CastTo<int>(),
                    OrderID = record[9].CastTo<int>()
                })
                .ToList();
        }

        public List<Guid> GetTestIDs(string mid, string sn)
        {
            return dbManager.ExecuteList(@"SELECT TestID
FROM TestInfo
WHERE SN = @p0 AND TestItemSetting = @p1
ORDER BY StartTestDateTime ASC", sn, mid).Select(q => q[0].CastTo(Guid.Empty)).ToList();
        }

        public Guid GetTestID(Guid productID, Guid stationID, string SN, bool passed = true)
        {
            var sql = new SqlQuery("TestInfo")
                .SetMaxResults(1)
                .Select("TestInfo.TestID")
                .InnerJoin("WorkInfo", new SqlExp("TestInfo.WorkInfoID = WorkInfo.WorkInfoID"))
                .Where("WorkInfo.ProductID", productID)
                 .Where("WorkInfo.StationID", stationID)
                 .Where("TestInfo.SN", SN)
                 .OrderBy("TestInfo.EndTestDateTime", false);
            if (!passed)
                sql.Where(Exp.Ge("TestInfo.TestResult", 0));
            else
                sql.Where(Exp.Gt("TestInfo.TestResult", 0));

            return dbManager.ExecuteScalar<Guid>(sql);
        }

        public Dictionary<string, string> GetTestSource(Guid testID)
        {
            var sql = new SqlQuery("TestSource")
                  .Select("SourceType")
                  .Select("SourceData")
                  .Where("TestID", testID);

            return dbManager.ExecuteList(sql).ToDictionary(
                key => key[0].CastTo(""),
                value => value[1].CastTo(""));
        }

        public bool SaveTestSource(Guid testID, Dictionary<string, string> source)
        {
            var sql = new List<ISqlInstruction>();
            foreach (var item in source)
            {
                sql.Add(new SqlInsert("TestSource")
                .InColumnValue("SourceID", Guid.NewGuid())
                .InColumnValue("TestID", testID)
                .InColumnValue("SourceTypeD", item.Key)
                .InColumnValue("SourceDataD", item.Value));
            }
            return dbManager.ExecuteBatch(sql) > 0;
        }

        public Guid GetTestID(Guid productID, Guid stationID, Guid specID, string SN, bool passed = true)
        {
            var sql = new SqlQuery("TestInfo")
                .SetMaxResults(1)
                .Select("TestInfo.TestID")
                .InnerJoin("WorkInfo", new SqlExp("TestInfo.WorkInfoID = WorkInfo.WorkInfoID"))
                 .Where("TestInfo.SN", SN)
                 .OrderBy("TestInfo.EndTestDateTime", false);

            if (productID != Guid.Empty)
                sql.Where("WorkInfo.ProductID", productID);
            if (stationID != Guid.Empty)
                sql.Where("WorkInfo.StationID", stationID);
            if (specID != Guid.Empty)
                sql.Where("WorkInfo.SpecID", specID);

            if (passed)
                sql.Where(Exp.Gt("TestInfo.TestResult", 0));

            return dbManager.ExecuteScalar<Guid>(sql);
        }

    }
}
