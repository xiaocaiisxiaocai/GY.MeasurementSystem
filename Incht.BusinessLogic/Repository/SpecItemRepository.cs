using Incht.BusinessLogic.DomainModel;
using Incht.Common.Extensions;
using Incht.Data.Sql;
using Incht.Data.Sql.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Incht.Common.Utility;
using Incht.Data;

namespace Incht.BusinessLogic.Repository
{
    public class SpecItemRepository : BaseRepository<SpecItem, Guid>, IRepository
    {
        public void SetManager(IDbManager manager)
        {
            dbManager = manager;
        }

        protected override IList<ISqlInstruction> CreateDeleteSql(Guid pSpecItemID)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(new SqlDelete("SpecItem").Where("SpecItemID",  pSpecItemID));
            return sql;
        }

        protected override SpecItem CreateEmptyData()
        {
            return new SpecItem()
            {
                    SpecItemID = Guid.NewGuid(),
                    SeqID = Guid.Empty,
                    SystemID = Guid.Empty,
                    ItemName = string.Empty,
                    TestTemp = string.Empty,
                    TestInfo = string.Empty,
                    ComputeSetting = string.Empty,
                    OrderID = 0
            };
        }

        protected override IList<ISqlInstruction> CreateInsertSql(SpecItem pData)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(
                new SqlInsert("SpecItem")
                        .InColumnValue("SpecItemID", pData.SpecItemID)
                        .InColumnValue("SeqID", pData.SeqID)
                        .InColumnValue("SystemID", pData.SystemID)
                        .InColumnValue("ItemName", pData.ItemName)
                        .InColumnValue("TestTemp", pData.TestTemp)
                        .InColumnValue("TestInfo", pData.TestInfo)
                        .InColumnValue("ComputeSetting", pData.ComputeSetting)
                        .InColumnValue("OrderID", pData.OrderID)
                );
            return sql;
        }

        protected override ISqlInstruction CreateQuerySql(Guid pSpecItemID)
        {
            return new SqlQuery("SpecItem")
                 .Select("SpecItemID")
                 .Select("SeqID")
                 .Select("SystemID")
                 .Select("ItemName")
                 .Select("TestTemp")
                 .Select("TestInfo")
                 .Select("ComputeSetting")
                 .Select("OrderID")
                 .Where("SpecItemID", pSpecItemID);
        }

        protected override IList<ISqlInstruction> CreateUpdateSql(SpecItem newData, SpecItem oldData)
        {
            var sql = new List<ISqlInstruction>();
            if (newData.SpecItemID != oldData.SpecItemID)
                return sql;

            var updateColumnCount = 0;
            var updateSql = new SqlUpdate("SpecItem").Where("SpecItemID", newData.SpecItemID);
            if (newData.SeqID != oldData.SeqID)
            {
                updateSql.Set("SeqID", newData.SeqID);
                updateColumnCount++;
            }
            if (newData.SystemID != oldData.SystemID)
            {
                updateSql.Set("SystemID", newData.SystemID);
                updateColumnCount++;
            }
            if (newData.ItemName != oldData.ItemName)
            {
                updateSql.Set("ItemName", newData.ItemName);
                updateColumnCount++;
            }
            if (newData.TestTemp != oldData.TestTemp)
            {
                updateSql.Set("TestTemp", newData.TestTemp);
                updateColumnCount++;
            }
            if (newData.TestInfo != oldData.TestInfo)
            {
                updateSql.Set("TestInfo", newData.TestInfo);
                updateColumnCount++;
            }
            if (newData.ComputeSetting != oldData.ComputeSetting)
            {
                updateSql.Set("ComputeSetting", newData.ComputeSetting);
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

        protected override Converter<IDataRecord, SpecItem> GetConverter()
        {
            return (record) =>
            {
                return new SpecItem()
                {
                    SpecItemID = record["SpecItemID"].CastTo<Guid>(),
                    SeqID = record["SeqID"].CastTo<Guid>(),
                    SystemID = record["SystemID"].CastTo<Guid>(),
                    ItemName = record["ItemName"].ToString(),
                    TestTemp = record["TestTemp"].ToString(),
                    TestInfo = record["TestInfo"].ToString(),
                    ComputeSetting = record["ComputeSetting"].ToString(),
                    OrderID = record["OrderID"].CastTo<int>()
                };
            };
        }

        protected override bool IsKeyEmpty(Guid pSpecItemID)
        {
            return pSpecItemID == null || pSpecItemID == Guid.Empty;
       }
    }
}
