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
    public class StationInfoRepository : BaseRepository<StationInfo, Guid>, IRepository
    {
        public void SetManager(IDbManager manager)
        {
            dbManager = manager;
        }

        protected override IList<ISqlInstruction> CreateDeleteSql(Guid pStationID)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(new SqlDelete("StationInfo").Where("StationID", pStationID));
            return sql;
        }

        protected override StationInfo CreateEmptyData()
        {
            return new StationInfo()
            {
                StationID = Guid.NewGuid(),
                ProductTypeID = Guid.Empty,
                StationCode = string.Empty,
                StationName = string.Empty,
                OrderID = 0,
                EnableStation = 0
            };
        }

        protected override IList<ISqlInstruction> CreateInsertSql(StationInfo pData)
        {
            var sql = new List<ISqlInstruction>();
            if (pData.OrderID == 0)
            {
                pData.OrderID = dbManager.ExecuteScalar<int>(@"
SELECT ISNULL(MAX(OrderID), 0) + 1 AS Expr1
FROM StationInfo
WHERE (ProductTypeID = @p0)", pData.ProductTypeID);
            }
            sql.Add(
                new SqlInsert("StationInfo")
                        .InColumnValue("StationID", pData.StationID)
                        .InColumnValue("ProductTypeID", pData.ProductTypeID)
                        .InColumnValue("StationCode", pData.StationCode)
                        .InColumnValue("StationName", pData.StationName)
                        .InColumnValue("OrderID", pData.OrderID)
                        .InColumnValue("EnableStation", pData.EnableStation)
                );
            return sql;
        }

        protected override ISqlInstruction CreateQuerySql(Guid pStationID)
        {
            return new SqlQuery("StationInfo")
                 .Select("StationID")
                 .Select("ProductTypeID")
                 .Select("StationCode")
                 .Select("StationName")
                 .Select("OrderID")
                 .Select("EnableStation")
                 .Where("StationID", pStationID);
        }

        protected override IList<ISqlInstruction> CreateUpdateSql(StationInfo newData, StationInfo oldData)
        {
            var sql = new List<ISqlInstruction>();
            if (newData.StationID != oldData.StationID)
                return sql;

            var updateColumnCount = 0;
            var updateSql = new SqlUpdate("StationInfo").Where("StationID", newData.StationID);
            if (newData.ProductTypeID != oldData.ProductTypeID)
            {
                updateSql.Set("ProductTypeID", newData.ProductTypeID);
                updateColumnCount++;
            }
            if (newData.StationCode != oldData.StationCode)
            {
                updateSql.Set("StationCode", newData.StationCode);
                updateColumnCount++;
            }
            if (newData.StationName != oldData.StationName)
            {
                updateSql.Set("StationName", newData.StationName);
                updateColumnCount++;
            }
            if (newData.OrderID != oldData.OrderID)
            {
                updateSql.Set("OrderID", newData.OrderID);
                updateColumnCount++;
            }
            if (newData.EnableStation != oldData.EnableStation)
            {
                updateSql.Set("EnableStation", newData.EnableStation);
                updateColumnCount++;
            }
            if (updateColumnCount > 0)
                sql.Add(updateSql);
            return sql;
        }

        protected override Converter<IDataRecord, StationInfo> GetConverter()
        {
            return (record) =>
            {
                return new StationInfo()
                {
                    StationID = record["StationID"].CastTo<Guid>(),
                    ProductTypeID = record["ProductTypeID"].CastTo<Guid>(),
                    StationCode = record["StationCode"].ToString(),
                    StationName = record["StationName"].ToString(),
                    OrderID = record["OrderID"].CastTo<int>(),
                    EnableStation = record["EnableStation"].CastTo<int>()
                };
            };
        }

        protected override bool IsKeyEmpty(Guid pStationID)
        {
            return pStationID == null || pStationID == Guid.Empty;
        }

        public List<KeyValuePair<Guid, string>> GetDataSource(Guid typeID, Guid stationID)
        {
            var sql = new SqlQuery("StationInfo")
                   .Select("StationID")
                   .Select("StationName");

            if (typeID != null && typeID != Guid.Empty)
                sql.Where("ProductTypeID", typeID);

            if (stationID != null && stationID != Guid.Empty)
                sql.Where("StationID", stationID);

            return  dbManager.ExecuteList(
                sql,
                (reader) =>
                {
                    return new KeyValuePair<Guid, string>(
                        reader["StationID"].CastTo<Guid>(),
                        reader["StationName"].ToString());

                });
        }
    }
}
