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
    public class UserPurviewRepository : BaseRepository<UserPurview, Guid>, IRepository
    {
        public void SetManager(IDbManager manager)
        {
            dbManager = manager;
        }

        protected override IList<ISqlInstruction> CreateDeleteSql(Guid pPurviewID)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(new SqlDelete("UserPurview").Where("PurviewID",  pPurviewID));
            return sql;
        }

        protected override UserPurview CreateEmptyData()
        {
            return new UserPurview()
            {
                    PurviewID = Guid.NewGuid(),
                    UserID = Guid.Empty,
                    RoleID = Guid.Empty,
            };
        }

        protected override IList<ISqlInstruction> CreateInsertSql(UserPurview pData)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(
                new SqlInsert("UserPurview")
                        .InColumnValue("PurviewID", pData.PurviewID)
                        .InColumnValue("UserID", pData.UserID)
                        .InColumnValue("RoleID", pData.RoleID)
                );
            return sql;
        }

        protected override ISqlInstruction CreateQuerySql(Guid pPurviewID)
        {
            return new SqlQuery("UserPurview")
                 .Select("PurviewID")
                 .Select("UserID")
                 .Select("RoleID")
                 .Where("PurviewID", pPurviewID);
        }

        protected override IList<ISqlInstruction> CreateUpdateSql(UserPurview newData, UserPurview oldData)
        {
            var sql = new List<ISqlInstruction>();
            if (newData.PurviewID != oldData.PurviewID)
                return sql;

            var updateColumnCount = 0;
            var updateSql = new SqlUpdate("UserPurview").Where("PurviewID", newData.PurviewID);
            if (newData.UserID != oldData.UserID)
            {
                updateSql.Set("UserID", newData.UserID);
                updateColumnCount++;
            }
            if (newData.RoleID != oldData.RoleID)
            {
                updateSql.Set("RoleID", newData.RoleID);
                updateColumnCount++;
            }
            if (updateColumnCount > 0)
                sql.Add(updateSql);
            return sql;
        }

        protected override Converter<IDataRecord, UserPurview> GetConverter()
        {
            return (record) =>
            {
                return new UserPurview()
                {
                    PurviewID = record["PurviewID"].CastTo<Guid>(),
                    UserID = record["UserID"].CastTo<Guid>(),
                    RoleID = record["RoleID"].CastTo<Guid>()
                };
            };
        }

        protected override bool IsKeyEmpty(Guid pPurviewID)
        {
            return pPurviewID == null || pPurviewID == Guid.Empty;
       }
    }
}
