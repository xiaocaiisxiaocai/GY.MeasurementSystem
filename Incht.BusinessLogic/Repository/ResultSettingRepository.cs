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
    public class ResultSettingRepository : BaseRepository<ResultSetting, int>, IRepository
    {
        public void SetManager(IDbManager manager)
        {
            dbManager = manager;
        }

        protected override IList<ISqlInstruction> CreateDeleteSql(int pResultID)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(new SqlDelete("ResultSetting").Where("ResultID", pResultID));
            return sql;
        }

        protected override ResultSetting CreateEmptyData()
        {
            return new ResultSetting()
            {
                ResultID = 0,
                ResultType = 0,
                ResultName = string.Empty,
                ResultText = string.Empty
            };
        }

        protected override IList<ISqlInstruction> CreateInsertSql(ResultSetting pData)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(
                new SqlInsert("ResultSetting")
                        .InColumnValue("ResultID", pData.ResultID)
                        .InColumnValue("ResultType", pData.ResultType)
                        .InColumnValue("ResultName", pData.ResultName)
                        .InColumnValue("ResultText", pData.ResultText)
                );
            return sql;
        }

        protected override ISqlInstruction CreateQuerySql(int pResultID)
        {
            return new SqlQuery("ResultSetting")
                 .Select("ResultID")
                 .Select("ResultType")
                 .Select("ResultName")
                 .Select("ResultText")
                 .Where("ResultID", pResultID);
        }

        protected override IList<ISqlInstruction> CreateUpdateSql(ResultSetting newData, ResultSetting oldData)
        {
            var sql = new List<ISqlInstruction>();
            if (newData.ResultID != oldData.ResultID)
                return sql;

            var updateColumnCount = 0;
            var updateSql = new SqlUpdate("ResultSetting").Where("ResultID", newData.ResultID);
            if (newData.ResultType != oldData.ResultType)
            {
                updateSql.Set("ResultType", newData.ResultType);
                updateColumnCount++;
            }
            if (newData.ResultName != oldData.ResultName)
            {
                updateSql.Set("ResultName", newData.ResultName);
                updateColumnCount++;
            }
            if (newData.ResultText != oldData.ResultText)
            {
                updateSql.Set("ResultText", newData.ResultText);
                updateColumnCount++;
            }
            if (updateColumnCount > 0)
                sql.Add(updateSql);
            return sql;
        }

        protected override Converter<IDataRecord, ResultSetting> GetConverter()
        {
            return (record) =>
            {
                return new ResultSetting()
                {
                    ResultID = record["ResultID"].CastTo<int>(),
                    ResultType = record["ResultType"].CastTo<int>(),
                    ResultName = record["ResultName"].ToString(),
                    ResultText = record["ResultText"].ToString()
                };
            };
        }

        protected override bool IsKeyEmpty(int pResultID)
        {
            return pResultID == int.MaxValue || pResultID == int.MinValue;
        }

        public List<ResultSetting> GetList()
        {
            return dbManager.ExecuteList(new SqlQuery("ResultSetting")
                 .Select("ResultID")
                 .Select("ResultType")
                 .Select("ResultName")
                 .Select("ResultText"), (record) =>
                 {
                     return new ResultSetting()
                     {
                         ResultID = record["ResultID"].CastTo<int>(),
                         ResultType = record["ResultType"].CastTo<int>(),
                         ResultName = record["ResultName"].ToString(),
                         ResultText = record["ResultText"].ToString()
                     };
                 });
        }
    }
}
