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
    public class WorkOrderDetailRepository : BaseRepository<WorkOrderDetail, Guid>, IRepository
    {
        public void SetManager(IDbManager manager)
        {
            dbManager = manager;
        }

        protected override IList<ISqlInstruction> CreateDeleteSql(Guid pDetailID)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(new SqlDelete("WorkOrderDetail").Where("DetailID",  pDetailID));
            return sql;
        }

        protected override WorkOrderDetail CreateEmptyData()
        {
            return new WorkOrderDetail()
            {
                    DetailID = Guid.NewGuid(),
                    WorkOrderID = string.Empty,
                    SN = string.Empty,
                    CreateTime = DateTime.Now,
                    TestCount = 0
            };
        }

        protected override IList<ISqlInstruction> CreateInsertSql(WorkOrderDetail pData)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(
                new SqlInsert("WorkOrderDetail")
                        .InColumnValue("DetailID", pData.DetailID)
                        .InColumnValue("WorkOrderID", pData.WorkOrderID)
                        .InColumnValue("SN", pData.SN)
                        .InColumnValue("CreateTime", pData.CreateTime)
                        .InColumnValue("TestCount", pData.TestCount)
                );
            return sql;
        }

        protected override ISqlInstruction CreateQuerySql(Guid pDetailID)
        {
            return new SqlQuery("WorkOrderDetail")
                 .Select("DetailID")
                 .Select("WorkOrderID")
                 .Select("SN")
                 .Select("CreateTime")
                 .Select("TestCount")
                 .Where("DetailID", pDetailID);
        }

        protected override IList<ISqlInstruction> CreateUpdateSql(WorkOrderDetail newData, WorkOrderDetail oldData)
        {
            var sql = new List<ISqlInstruction>();
            if (newData.DetailID != oldData.DetailID)
                return sql;

            var updateColumnCount = 0;
            var updateSql = new SqlUpdate("WorkOrderDetail").Where("DetailID", newData.DetailID);
            if (newData.WorkOrderID != oldData.WorkOrderID)
            {
                updateSql.Set("WorkOrderID", newData.WorkOrderID);
                updateColumnCount++;
            }
            if (newData.SN != oldData.SN)
            {
                updateSql.Set("SN", newData.SN);
                updateColumnCount++;
            }
            if (newData.CreateTime != oldData.CreateTime)
            {
                updateSql.Set("CreateTime", newData.CreateTime);
                updateColumnCount++;
            }
            if (newData.TestCount != oldData.TestCount)
            {
                updateSql.Set("TestCount", newData.TestCount);
                updateColumnCount++;
            }
            if (updateColumnCount > 0)
                sql.Add(updateSql);
            return sql;
        }

        protected override Converter<IDataRecord, WorkOrderDetail> GetConverter()
        {
            return (record) =>
            {
                return new WorkOrderDetail()
                {
                    DetailID = record["DetailID"].CastTo<Guid>(),
                    WorkOrderID = record["WorkOrderID"].ToString(),
                    SN = record["SN"].ToString(),
                    CreateTime = record["CreateTime"].CastTo<DateTime>(),
                    TestCount = record["TestCount"].CastTo<int>()
                };
            };
        }

        protected override bool IsKeyEmpty(Guid pDetailID)
        {
            return pDetailID == null || pDetailID == Guid.Empty;
       }
    }
}
