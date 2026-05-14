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
    public class TemplateInfoRepository : BaseRepository<TemplateInfo, Guid>, IRepository
    {
        public void SetManager(IDbManager manager)
        {
            dbManager = manager;
        }

        protected override IList<ISqlInstruction> CreateDeleteSql(Guid pTemplateID)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(new SqlDelete("TemplateInfo").Where("TemplateID",  pTemplateID));
            return sql;
        }

        protected override TemplateInfo CreateEmptyData()
        {
            return new TemplateInfo()
            {
                    TemplateID = Guid.NewGuid(),
                    TemplateName = string.Empty,
                    TemplateType = 0,
                    StationID = Guid.Empty,
                    ProductID = Guid.Empty,
                    TemplateFile = string.Empty,
                    ExportName = string.Empty,
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now
            };
        }

        protected override IList<ISqlInstruction> CreateInsertSql(TemplateInfo pData)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(
                new SqlInsert("TemplateInfo")
                        .InColumnValue("TemplateID", pData.TemplateID)
                        .InColumnValue("TemplateName", pData.TemplateName)
                        .InColumnValue("TemplateType", pData.TemplateType)
                        .InColumnValue("StationID", pData.StationID)
                        .InColumnValue("ProductID", pData.ProductID)
                        .InColumnValue("TemplateFile", pData.TemplateFile)
                        .InColumnValue("ExportName", pData.ExportName)
                        .InColumnValue("CreateTime", pData.CreateTime)
                        .InColumnValue("UpdateTime", pData.UpdateTime)
                );
            return sql;
        }

        protected override ISqlInstruction CreateQuerySql(Guid pTemplateID)
        {
            return new SqlQuery("TemplateInfo")
                 .Select("TemplateID")
                 .Select("TemplateName")
                 .Select("TemplateType")
                 .Select("StationID")
                 .Select("ProductID")
                 .Select("TemplateFile")
                 .Select("ExportName")
                 .Select("CreateTime")
                 .Select("UpdateTime")
                 .Where("TemplateID", pTemplateID);
        }

        protected override IList<ISqlInstruction> CreateUpdateSql(TemplateInfo newData, TemplateInfo oldData)
        {
            var sql = new List<ISqlInstruction>();
            if (newData.TemplateID != oldData.TemplateID)
                return sql;

            var updateColumnCount = 0;
            var updateSql = new SqlUpdate("TemplateInfo").Where("TemplateID", newData.TemplateID);
            if (newData.TemplateName != oldData.TemplateName)
            {
                updateSql.Set("TemplateName", newData.TemplateName);
                updateColumnCount++;
            }
            if (newData.TemplateType != oldData.TemplateType)
            {
                updateSql.Set("TemplateType", newData.TemplateType);
                updateColumnCount++;
            }
            if (newData.StationID != oldData.StationID)
            {
                updateSql.Set("StationID", newData.StationID);
                updateColumnCount++;
            }
            if (newData.ProductID != oldData.ProductID)
            {
                updateSql.Set("ProductID", newData.ProductID);
                updateColumnCount++;
            }
            if (newData.TemplateFile != oldData.TemplateFile)
            {
                updateSql.Set("TemplateFile", newData.TemplateFile);
                updateColumnCount++;
            }
            if (newData.ExportName != oldData.ExportName)
            {
                updateSql.Set("ExportName", newData.ExportName);
                updateColumnCount++;
            }
            if (newData.CreateTime != oldData.CreateTime)
            {
                updateSql.Set("CreateTime", newData.CreateTime);
                updateColumnCount++;
            }
            if (newData.UpdateTime != oldData.UpdateTime)
            {
                updateSql.Set("UpdateTime", newData.UpdateTime);
                updateColumnCount++;
            }
            if (updateColumnCount > 0)
                sql.Add(updateSql);
            return sql;
        }

        protected override Converter<IDataRecord, TemplateInfo> GetConverter()
        {
            return (record) =>
            {
                return new TemplateInfo()
                {
                    TemplateID = record["TemplateID"].CastTo<Guid>(),
                    TemplateName = record["TemplateName"].ToString(),
                    TemplateType = record["TemplateType"].CastTo<int>(),
                    StationID = record["StationID"].CastTo<Guid>(),
                    ProductID = record["ProductID"].CastTo<Guid>(),
                    TemplateFile = record["TemplateFile"].ToString(),
                    ExportName = record["ExportName"].ToString(),
                    CreateTime = record["CreateTime"].CastTo<DateTime>(),
                    UpdateTime = record["UpdateTime"].CastTo<DateTime>()
                };
            };
        }

        protected override bool IsKeyEmpty(Guid pTemplateID)
        {
            return pTemplateID == null || pTemplateID == Guid.Empty;
       }
    }
}
