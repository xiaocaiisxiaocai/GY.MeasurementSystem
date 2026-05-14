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
    public class WorkInfoRepository : BaseRepository<WorkInfo, Guid>, IRepository
    {
        public void SetManager(IDbManager manager)
        {
            dbManager = manager;
        }

        protected override IList<ISqlInstruction> CreateDeleteSql(Guid pWorkInfoID)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(new SqlDelete("WorkInfo").Where("WorkInfoID", pWorkInfoID));
            return sql;
        }

        protected override WorkInfo CreateEmptyData()
        {
            return new WorkInfo()
            {
                WorkInfoID = Guid.NewGuid(),
                WorkInfoOperator = string.Empty,
                WorkOrderID = string.Empty,
                ProductID = Guid.Empty,
                StationID = Guid.Empty,
                SpecID = Guid.Empty,
                ClientName = string.Empty,
                WorkInfoData = string.Empty,
                LoginDateTime = DateTime.Now,
                LogoutDateTime = DateTime.Now
            };
        }

        protected override IList<ISqlInstruction> CreateInsertSql(WorkInfo pData)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(
                new SqlInsert("WorkInfo")
                        .InColumnValue("WorkInfoID", pData.WorkInfoID)
                        .InColumnValue("WorkInfoOperator", pData.WorkInfoOperator)
                        .InColumnValue("WorkOrderID", pData.WorkOrderID)
                        .InColumnValue("ProductID", pData.ProductID)
                        .InColumnValue("StationID", pData.StationID)
                        .InColumnValue("SpecID", pData.SpecID)
                        .InColumnValue("ClientName", pData.ClientName)
                        .InColumnValue("WorkInfoData", pData.WorkInfoData)
                        .InColumnValue("LoginDateTime", pData.LoginDateTime)
                        .InColumnValue("LogoutDateTime", pData.LogoutDateTime)
                );
            return sql;
        }

        protected override ISqlInstruction CreateQuerySql(Guid pWorkInfoID)
        {
            return new SqlQuery("WorkInfo")
                 .Select("WorkInfoID")
                 .Select("WorkInfoOperator")
                 .Select("WorkOrderID")
                 .Select("ProductID")
                 .Select("StationID")
                 .Select("SpecID")
                 .Select("ClientName")
                 .Select("WorkInfoData")
                 .Select("LoginDateTime")
                 .Select("LogoutDateTime")
                 .Where("WorkInfoID", pWorkInfoID);
        }

        protected override IList<ISqlInstruction> CreateUpdateSql(WorkInfo newData, WorkInfo oldData)
        {
            var sql = new List<ISqlInstruction>();
            if (newData.WorkInfoID != oldData.WorkInfoID)
                return sql;

            var updateColumnCount = 0;
            var updateSql = new SqlUpdate("WorkInfo").Where("WorkInfoID", newData.WorkInfoID);
            if (newData.WorkInfoOperator != oldData.WorkInfoOperator)
            {
                updateSql.Set("WorkInfoOperator", newData.WorkInfoOperator);
                updateColumnCount++;
            }
            if (newData.WorkOrderID != oldData.WorkOrderID)
            {
                updateSql.Set("WorkOrderID", newData.WorkOrderID);
                updateColumnCount++;
            }
            if (newData.ProductID != oldData.ProductID)
            {
                updateSql.Set("ProductID", newData.ProductID);
                updateColumnCount++;
            }
            if (newData.StationID != oldData.StationID)
            {
                updateSql.Set("StationID", newData.StationID);
                updateColumnCount++;
            }
            if (newData.SpecID != oldData.SpecID)
            {
                updateSql.Set("SpecID", newData.SpecID);
                updateColumnCount++;
            }
            if (newData.ClientName != oldData.ClientName)
            {
                updateSql.Set("ClientName", newData.ClientName);
                updateColumnCount++;
            }
            if (newData.WorkInfoData != oldData.WorkInfoData)
            {
                updateSql.Set("WorkInfoData", newData.WorkInfoData);
                updateColumnCount++;
            }
            if (newData.LoginDateTime != oldData.LoginDateTime)
            {
                updateSql.Set("LoginDateTime", newData.LoginDateTime);
                updateColumnCount++;
            }
            if (newData.LogoutDateTime != oldData.LogoutDateTime)
            {
                updateSql.Set("LogoutDateTime", newData.LogoutDateTime);
                updateColumnCount++;
            }
            if (updateColumnCount > 0)
                sql.Add(updateSql);
            return sql;
        }

        protected override Converter<IDataRecord, WorkInfo> GetConverter()
        {
            return (record) =>
            {
                return new WorkInfo()
                {
                    WorkInfoID = record["WorkInfoID"].CastTo<Guid>(),
                    WorkInfoOperator = record["WorkInfoOperator"].ToString(),
                    WorkOrderID = record["WorkOrderID"].ToString(),
                    ProductID = record["ProductID"].CastTo<Guid>(),
                    StationID = record["StationID"].CastTo<Guid>(),
                    SpecID = record["SpecID"].CastTo<Guid>(),
                    ClientName = record["ClientName"].ToString(),
                    WorkInfoData = record["WorkInfoData"].ToString(),
                    LoginDateTime = record["LoginDateTime"].CastTo<DateTime>(),
                    LogoutDateTime = record["LogoutDateTime"].CastTo<DateTime>()
                };
            };
        }

        protected override bool IsKeyEmpty(Guid pWorkInfoID)
        {
            return pWorkInfoID == null || pWorkInfoID == Guid.Empty;
        }

        public bool Logout(Guid workID)
        {
            try
            {
                var qty = dbManager.ExecuteScalar<int>(
                     new SqlQuery("TestInfo")
                     .Select("Count(TestID)")
                     .Where("WorkInfoID", workID));
                if (qty > 0)
                {
                    return dbManager.ExecuteNonQuery(new SqlUpdate("WorkInfo")
                        .Set("LogoutDateTime", DateTime.Now)
                        .Where("WorkInfoID", workID)) > 0;
                }
                else
                {
                    return dbManager.ExecuteNonQuery(new SqlDelete("WorkInfo")
                        .Where("WorkInfoID", workID)) > 0;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
