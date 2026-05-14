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
    public class TestSystemGroupRepository : BaseRepository<TestSystemGroup, Guid>, IRepository
    {
        public void SetManager(IDbManager manager)
        {
            dbManager = manager;
        }

        protected override IList<ISqlInstruction> CreateDeleteSql(Guid pTestGroupID)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(new SqlDelete("TestSystemGroup").Where("TestGroupID", pTestGroupID));
            return sql;
        }

        protected override TestSystemGroup CreateEmptyData()
        {
            return new TestSystemGroup()
            {
                TestGroupID = Guid.NewGuid(),
                TestGroupName = string.Empty,
                TestGroupText = string.Empty,
                TestGroupSetting = string.Empty,
                TestGroupTestType = string.Empty,
                ProductClassID = Guid.Empty,
                OrderID = 0
            };
        }

        protected override IList<ISqlInstruction> CreateInsertSql(TestSystemGroup pData)
        {
            var sql = new List<ISqlInstruction>();
            if (pData.OrderID == 0)
            {
                pData.OrderID = dbManager.ExecuteScalar<int>(@"
SELECT ISNULL(MAX(OrderID), 0) + 1 AS Expr1
FROM TestSystemGroup
WHERE (ProductClassID = @p0)", pData.ProductClassID);
            }
            sql.Add(
                new SqlInsert("TestSystemGroup")
                        .InColumnValue("TestGroupID", pData.TestGroupID)
                        .InColumnValue("TestGroupName", pData.TestGroupName)
                        .InColumnValue("TestGroupText", pData.TestGroupText)
                        .InColumnValue("TestGroupSetting", pData.TestGroupSetting)
                        .InColumnValue("TestGroupTestType", pData.TestGroupTestType)
                        .InColumnValue("ProductClassID", pData.ProductClassID)
                        .InColumnValue("OrderID", pData.OrderID)
                );
            return sql;
        }

        protected override ISqlInstruction CreateQuerySql(Guid pTestGroupID)
        {
            return new SqlQuery("TestSystemGroup")
                 .Select("TestGroupID")
                 .Select("TestGroupName")
                 .Select("TestGroupText")
                 .Select("TestGroupSetting")
                 .Select("TestGroupTestType")
                 .Select("ProductClassID")
                 .Select("OrderID")
                 .Where("TestGroupID", pTestGroupID);
        }

        protected override IList<ISqlInstruction> CreateUpdateSql(TestSystemGroup newData, TestSystemGroup oldData)
        {
            var sql = new List<ISqlInstruction>();
            if (newData.TestGroupID != oldData.TestGroupID)
                return sql;

            var updateColumnCount = 0;
            var updateSql = new SqlUpdate("TestSystemGroup").Where("TestGroupID", newData.TestGroupID);
            if (newData.TestGroupName != oldData.TestGroupName)
            {
                updateSql.Set("TestGroupName", newData.TestGroupName);
                updateColumnCount++;
            }
            if (newData.TestGroupText != oldData.TestGroupText)
            {
                updateSql.Set("TestGroupText", newData.TestGroupText);
                updateColumnCount++;
            }
            if (newData.TestGroupSetting != oldData.TestGroupSetting)
            {
                updateSql.Set("TestGroupSetting", newData.TestGroupSetting);
                updateColumnCount++;
            }
            if (newData.TestGroupTestType != oldData.TestGroupTestType)
            {
                updateSql.Set("TestGroupTestType", newData.TestGroupTestType);
                updateColumnCount++;
            }
            if (newData.ProductClassID != oldData.ProductClassID)
            {
                updateSql.Set("ProductClassID", newData.ProductClassID);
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

        protected override Converter<IDataRecord, TestSystemGroup> GetConverter()
        {
            return (record) =>
            {
                return new TestSystemGroup()
                {
                    TestGroupID = record["TestGroupID"].CastTo<Guid>(),
                    TestGroupName = record["TestGroupName"].ToString(),
                    TestGroupText = record["TestGroupText"].ToString(),
                    TestGroupSetting = record["TestGroupSetting"].ToString(),
                    TestGroupTestType = record["TestGroupTestType"].ToString(),
                    ProductClassID = record["ProductClassID"].CastTo<Guid>(),
                    OrderID = record["OrderID"].CastTo<int>()
                };
            };
        }

        protected override bool IsKeyEmpty(Guid pTestGroupID)
        {
            return pTestGroupID == null || pTestGroupID == Guid.Empty;
        }

        public List<KeyValuePair<Guid, string>> GetrDataSource(Guid testGroupID)
        {
            var sql = new SqlQuery("TestSystemGroup")
                     .Select("TestGroupID")
                     .Select("TestGroupName");
            if (testGroupID != null && testGroupID != Guid.Empty)
                sql.Where("TestGroupID", testGroupID);

            return dbManager.ExecuteList(
                sql,
                (reader) =>
                {
                    return new KeyValuePair<Guid, string>(
                        reader["TestGroupID"].CastTo<Guid>(),
                        reader["TestGroupName"].ToString());

                });
        }


        public List<TestSystemGroup> GetList()
        {
            return dbManager.ExecuteList(new SqlQuery("TestSystemGroup")
                 .Select("TestGroupID")
                 .Select("TestGroupName")
                 .Select("TestGroupText")
                 .Select("TestGroupSetting")
                 .Select("TestGroupTestType")
                 .Select("ProductClassID")
                 .Select("OrderID"), GetConverter());
        }
    }
}
