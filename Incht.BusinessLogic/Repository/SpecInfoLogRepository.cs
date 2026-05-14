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
    public class SpecInfoLogRepository : BaseRepository<SpecInfoLog, Guid>, IRepository
    {
        public void SetManager(IDbManager manager)
        {
            dbManager = manager;
        }

        protected override IList<ISqlInstruction> CreateDeleteSql(Guid pLogID)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(new SqlDelete("SpecInfoLog").Where("LogID",  pLogID));
            return sql;
        }

        protected override SpecInfoLog CreateEmptyData()
        {
            return new SpecInfoLog()
            {
                    LogID = Guid.NewGuid(),
                    SeqID = Guid.Empty,
                    SeqVersion = 0,
                    UserID = Guid.Empty,
                    ApprovalUserID = Guid.Empty,
                    SeqInfo = string.Empty,
                    CreateTime = DateTime.Now,
                    ApprovalTime = DateTime.Now
            };
        }

        protected override IList<ISqlInstruction> CreateInsertSql(SpecInfoLog pData)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(
                new SqlInsert("SpecInfoLog")
                        .InColumnValue("LogID", pData.LogID)
                        .InColumnValue("SeqID", pData.SeqID)
                        .InColumnValue("SeqVersion", pData.SeqVersion)
                        .InColumnValue("UserID", pData.UserID)
                        .InColumnValue("ApprovalUserID", pData.ApprovalUserID)
                        .InColumnValue("SeqInfo", pData.SeqInfo)
                        .InColumnValue("CreateTime", pData.CreateTime)
                        .InColumnValue("ApprovalTime", pData.ApprovalTime)
                );
            return sql;
        }

        protected override ISqlInstruction CreateQuerySql(Guid pLogID)
        {
            return new SqlQuery("SpecInfoLog")
                 .Select("LogID")
                 .Select("SeqID")
                 .Select("SeqVersion")
                 .Select("UserID")
                 .Select("ApprovalUserID")
                 .Select("SeqInfo")
                 .Select("CreateTime")
                 .Select("ApprovalTime")
                 .Where("LogID", pLogID);
        }

        protected override IList<ISqlInstruction> CreateUpdateSql(SpecInfoLog newData, SpecInfoLog oldData)
        {
            var sql = new List<ISqlInstruction>();
            if (newData.LogID != oldData.LogID)
                return sql;

            var updateColumnCount = 0;
            var updateSql = new SqlUpdate("SpecInfoLog").Where("LogID", newData.LogID);
            if (newData.SeqID != oldData.SeqID)
            {
                updateSql.Set("SeqID", newData.SeqID);
                updateColumnCount++;
            }
            if (newData.SeqVersion != oldData.SeqVersion)
            {
                updateSql.Set("SeqVersion", newData.SeqVersion);
                updateColumnCount++;
            }
            if (newData.UserID != oldData.UserID)
            {
                updateSql.Set("UserID", newData.UserID);
                updateColumnCount++;
            }
            if (newData.ApprovalUserID != oldData.ApprovalUserID)
            {
                updateSql.Set("ApprovalUserID", newData.ApprovalUserID);
                updateColumnCount++;
            }
            if (newData.SeqInfo != oldData.SeqInfo)
            {
                updateSql.Set("SeqInfo", newData.SeqInfo);
                updateColumnCount++;
            }
            if (newData.CreateTime != oldData.CreateTime)
            {
                updateSql.Set("CreateTime", newData.CreateTime);
                updateColumnCount++;
            }
            if (newData.ApprovalTime != oldData.ApprovalTime)
            {
                updateSql.Set("ApprovalTime", newData.ApprovalTime);
                updateColumnCount++;
            }
            if (updateColumnCount > 0)
                sql.Add(updateSql);
            return sql;
        }

        protected override Converter<IDataRecord, SpecInfoLog> GetConverter()
        {
            return (record) =>
            {
                return new SpecInfoLog()
                {
                    LogID = record["LogID"].CastTo<Guid>(),
                    SeqID = record["SeqID"].CastTo<Guid>(),
                    SeqVersion = record["SeqVersion"].CastTo<int>(),
                    UserID = record["UserID"].CastTo<Guid>(),
                    ApprovalUserID = record["ApprovalUserID"].CastTo<Guid>(),
                    SeqInfo = record["SeqInfo"].ToString(),
                    CreateTime = record["CreateTime"].CastTo<DateTime>(),
                    ApprovalTime = record["ApprovalTime"].CastTo<DateTime>()
                };
            };
        }

        protected override bool IsKeyEmpty(Guid pLogID)
        {
            return pLogID == null || pLogID == Guid.Empty;
       }
    }
}
