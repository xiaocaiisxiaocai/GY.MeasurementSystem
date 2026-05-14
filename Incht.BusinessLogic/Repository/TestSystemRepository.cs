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
    public class TestSystemRepository : BaseRepository<TestSystem, Guid>, IRepository
    {
        public void SetManager(IDbManager manager)
        {
            dbManager = manager;
        }

        protected override IList<ISqlInstruction> CreateDeleteSql(Guid pSystemID)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(new SqlDelete("TestSystem").Where("SystemID", pSystemID));
            return sql;
        }

        protected override TestSystem CreateEmptyData()
        {
            return new TestSystem()
            {
                SystemID = Guid.NewGuid(),
                TestGroupID = Guid.Empty,
                SystemName = string.Empty,
                DisplayName = string.Empty,
                SystemTypeID = string.Empty,
                DefaultSetting = string.Empty,
                DefaultComputeSign = string.Empty,
                TemperatureSetting = 0,
                PortSetting = 0,
                OrderID = 0
            };
        }

        protected override IList<ISqlInstruction> CreateInsertSql(TestSystem pData)
        {
            var sql = new List<ISqlInstruction>();
            if (pData.OrderID == 0)
            {
                pData.OrderID = dbManager.ExecuteScalar<int>(@"
SELECT ISNULL(MAX(OrderID), 0) + 1 AS Expr1
FROM TestSystem
WHERE (TestGroupID = @p0)", pData.TestGroupID);
            }

            sql.Add(
                new SqlInsert("TestSystem")
                        .InColumnValue("SystemID", pData.SystemID)
                        .InColumnValue("TestGroupID", pData.TestGroupID)
                        .InColumnValue("SystemName", pData.SystemName)
                        .InColumnValue("DisplayName", pData.DisplayName)
                        .InColumnValue("SystemTypeID", pData.SystemTypeID)
                        .InColumnValue("DefaultSetting", pData.DefaultSetting)
                        .InColumnValue("DefaultComputeSign", pData.DefaultComputeSign)
                        .InColumnValue("TemperatureSetting", pData.TemperatureSetting)
                        .InColumnValue("PortSetting", pData.PortSetting)
                        .InColumnValue("OrderID", pData.OrderID)
                );
            return sql;
        }

        protected override ISqlInstruction CreateQuerySql(Guid pSystemID)
        {
            return new SqlQuery("TestSystem")
                 .Select("SystemID")
                 .Select("TestGroupID")
                 .Select("SystemName")
                 .Select("DisplayName")
                 .Select("SystemTypeID")
                 .Select("DefaultSetting")
                 .Select("DefaultComputeSign")
                 .Select("TemperatureSetting")
                 .Select("PortSetting")
                 .Select("OrderID")
                 .Where("SystemID", pSystemID);
        }

        protected override IList<ISqlInstruction> CreateUpdateSql(TestSystem newData, TestSystem oldData)
        {
            var sql = new List<ISqlInstruction>();
            if (newData.SystemID != oldData.SystemID)
                return sql;

            var updateColumnCount = 0;
            var updateSql = new SqlUpdate("TestSystem").Where("SystemID", newData.SystemID);
            if (newData.TestGroupID != oldData.TestGroupID)
            {
                updateSql.Set("TestGroupID", newData.TestGroupID);
                updateColumnCount++;
            }
            if (newData.SystemName != oldData.SystemName)
            {
                updateSql.Set("SystemName", newData.SystemName);
                updateColumnCount++;
            }
            if (newData.DisplayName != oldData.DisplayName)
            {
                updateSql.Set("DisplayName", newData.DisplayName);
                updateColumnCount++;
            }
            if (newData.SystemTypeID != oldData.SystemTypeID)
            {
                updateSql.Set("SystemTypeID", newData.SystemTypeID);
                updateColumnCount++;
            }
            if (newData.DefaultSetting != oldData.DefaultSetting)
            {
                updateSql.Set("DefaultSetting", newData.DefaultSetting);
                updateColumnCount++;
            }
            if (newData.DefaultComputeSign != oldData.DefaultComputeSign)
            {
                updateSql.Set("DefaultComputeSign", newData.DefaultComputeSign);
                updateColumnCount++;
            }
            if (newData.TemperatureSetting != oldData.TemperatureSetting)
            {
                updateSql.Set("TemperatureSetting", newData.TemperatureSetting);
                updateColumnCount++;
            }
            if (newData.PortSetting != oldData.PortSetting)
            {
                updateSql.Set("PortSetting", newData.PortSetting);
                updateColumnCount++;
            }
            if (newData.OrderID != oldData.OrderID)
            {
                updateSql.Set("OrderID", newData.OrderID);
                updateColumnCount++;
            }
            if (updateColumnCount > 0)
                sql.Add(updateSql);
            return sql;
        }

        protected override Converter<IDataRecord, TestSystem> GetConverter()
        {
            return (record) =>
            {
                return new TestSystem()
                {
                    SystemID = record["SystemID"].CastTo<Guid>(),
                    TestGroupID = record["TestGroupID"].CastTo<Guid>(),
                    SystemName = record["SystemName"].ToString(),
                    DisplayName = record["DisplayName"].ToString(),
                    SystemTypeID = record["SystemTypeID"].ToString(),
                    DefaultSetting = record["DefaultSetting"].ToString(),
                    DefaultComputeSign = record["DefaultComputeSign"].ToString(),
                    TemperatureSetting = record["TemperatureSetting"].CastTo<int>(),
                    PortSetting = record["PortSetting"].CastTo<int>(),
                    OrderID = record["OrderID"].CastTo<int>()
                };
            };
        }

        protected override bool IsKeyEmpty(Guid pSystemID)
        {
            return pSystemID == null || pSystemID == Guid.Empty;
        }

        public List<TestSystem> GetList()
        {
            return dbManager.ExecuteList(new SqlQuery("TestSystem")
                 .Select("SystemID")
                 .Select("TestGroupID")
                 .Select("SystemName")
                 .Select("DisplayName")
                 .Select("SystemTypeID")
                 .Select("DefaultSetting")
                 .Select("DefaultComputeSign")
                 .Select("TemperatureSetting")
                 .Select("PortSetting")
                 .Select("OrderID")
                 .OrderBy("TestGroupID", true)
                 .OrderBy("OrderID", true), GetConverter());
        }
    }
}
