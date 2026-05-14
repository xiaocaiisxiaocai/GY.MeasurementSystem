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
    public class RoleInfoRepository : BaseRepository<RoleInfo, Guid>, IRepository
    {
        public void SetManager(IDbManager manager)
        {
            dbManager = manager;
        }

        protected override IList<ISqlInstruction> CreateDeleteSql(Guid pRoleID)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(new SqlDelete("RoleInfo").Where("RoleID", pRoleID));
            return sql;
        }

        protected override RoleInfo CreateEmptyData()
        {
            return new RoleInfo()
            {
                RoleID = Guid.NewGuid(),
                RoleCode = string.Empty,
                RoleName = string.Empty,
                RoleOrder = 0
            };
        }

        protected override IList<ISqlInstruction> CreateInsertSql(RoleInfo pData)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(
                new SqlInsert("RoleInfo")
                        .InColumnValue("RoleID", pData.RoleID)
                        .InColumnValue("RoleCode", pData.RoleCode)
                        .InColumnValue("RoleName", pData.RoleName)
                        .InColumnValue("RoleOrder", pData.RoleOrder)
                );
            return sql;
        }

        protected override ISqlInstruction CreateQuerySql(Guid pRoleID)
        {
            return new SqlQuery("RoleInfo")
                 .Select("RoleID")
                 .Select("RoleCode")
                 .Select("RoleName")
                 .Select("RoleOrder")
                 .Where("RoleID", pRoleID);
        }

        protected override IList<ISqlInstruction> CreateUpdateSql(RoleInfo newData, RoleInfo oldData)
        {
            var sql = new List<ISqlInstruction>();
            if (newData.RoleID != oldData.RoleID)
                return sql;

            var updateColumnCount = 0;
            var updateSql = new SqlUpdate("RoleInfo").Where("RoleID", newData.RoleID);
            if (newData.RoleCode != oldData.RoleCode)
            {
                updateSql.Set("RoleCode", newData.RoleCode);
                updateColumnCount++;
            }
            if (newData.RoleName != oldData.RoleName)
            {
                updateSql.Set("RoleName", newData.RoleName);
                updateColumnCount++;
            }
            if (newData.RoleOrder != oldData.RoleOrder)
            {
                updateSql.Set("RoleOrder", newData.RoleOrder);
                updateColumnCount++;
            }
            if (updateColumnCount > 0)
                sql.Add(updateSql);
            return sql;
        }

        protected override Converter<IDataRecord, RoleInfo> GetConverter()
        {
            return (record) =>
            {
                return new RoleInfo()
                {
                    RoleID = record["RoleID"].CastTo<Guid>(),
                    RoleCode = record["RoleCode"].ToString(),
                    RoleName = record["RoleName"].ToString(),
                    RoleOrder = record["RoleOrder"].CastTo<int>()
                };
            };
        }

        protected override bool IsKeyEmpty(Guid pRoleID)
        {
            return pRoleID == null || pRoleID == Guid.Empty;
        }

        public List<RoleInfo> GetList()
        {
            var sql = new SqlQuery("RoleInfo")
                 .Select("RoleID")
                 .Select("RoleCode")
                 .Select("RoleName")
                 .Select("RoleOrder")
                 .OrderBy("RoleOrder", true);

            return dbManager.ExecuteList(sql, GetConverter());
        }
    }
}
