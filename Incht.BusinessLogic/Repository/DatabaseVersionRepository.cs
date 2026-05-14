using Incht.BusinessLogic.DomainModel;
using Incht.Common.Extensions;
using Incht.Data;
using Incht.Data.Sql;
using Incht.Data.Sql.Expressions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.Repository
{
    public class DatabaseVersionRepository : BaseRepository<DatabaseVersion, string>, IRepository
    {
        public void SetManager(IDbManager manager) 
        {
            dbManager = manager;
        }

        protected override IList<ISqlInstruction> CreateDeleteSql(string pVersion)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(new SqlDelete("DatabaseVersion").Where("Version",  pVersion));
            return sql;
        }

        protected override DatabaseVersion CreateEmptyData()
        {
            return new DatabaseVersion()
            {
                    Version = string.Empty,
                    VersionDate = DateTime.Now,
                    ModifyDate = DateTime.Now
            };
        }

        protected override IList<ISqlInstruction> CreateInsertSql(DatabaseVersion pData)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(
                new SqlInsert("DatabaseVersion")
                        .InColumnValue("Version", pData.Version)
                        .InColumnValue("VersionDate", pData.VersionDate)
                        .InColumnValue("ModifyDate", pData.ModifyDate)
                );
            return sql;
        }

        protected override ISqlInstruction CreateQuerySql(string pVersion)
        {
            return new SqlQuery("DatabaseVersion")
                 .Select("Version")
                 .Select("VersionDate")
                 .Select("ModifyDate")
                 .Where("Version", pVersion);
        }

        protected override IList<ISqlInstruction> CreateUpdateSql(DatabaseVersion newData, DatabaseVersion oldData)
        {
            var sql = new List<ISqlInstruction>();
            if (newData.Version != oldData.Version)
                return sql;

            var updateColumnCount = 0;
            var updateSql = new SqlUpdate("DatabaseVersion").Where("Version", newData.Version);
            if (newData.VersionDate != oldData.VersionDate)
            {
                updateSql.Set("VersionDate", newData.VersionDate);
                updateColumnCount++;
            }
            if (newData.ModifyDate != oldData.ModifyDate)
            {
                updateSql.Set("ModifyDate", newData.ModifyDate);
                updateColumnCount++;
            }
            if (updateColumnCount > 0)
                sql.Add(updateSql);
            return sql;
        }

        protected override Converter<IDataRecord, DatabaseVersion> GetConverter()
        {
            return (record) =>
            {
                return new DatabaseVersion()
                {
                    Version = record["Version"].ToString(),
                    VersionDate = record["VersionDate"].CastTo<DateTime>(),
                    ModifyDate = record["ModifyDate"].CastTo<DateTime>()
                };
            };
        }

        protected override bool IsKeyEmpty(string pVersion)
        {
            return string.IsNullOrEmpty(pVersion);
       }
    }
}
