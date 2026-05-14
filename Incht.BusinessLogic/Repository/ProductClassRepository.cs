using Incht.BusinessLogic.DomainModel;
using Incht.Common.Extensions;
using Incht.Data;
using Incht.Data.Sql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.Repository
{
    public class ProductClassRepository : BaseRepository<ProductClass, Guid>, IRepository
    {
        public void SetManager(IDbManager manager)
        {
            dbManager = manager;
        }

        protected override IList<ISqlInstruction> CreateDeleteSql(Guid pProductClassID)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(new SqlDelete("ProductClass").Where("ProductClassID", pProductClassID));
            return sql;
        }

        protected override ProductClass CreateEmptyData()
        {
            return new ProductClass()
            {
                ProductClassID = Guid.NewGuid(),
                ProductTypeID = Guid.Empty,
                ProductClassName = string.Empty,
                OrderID = 0
            };
        }

        protected override IList<ISqlInstruction> CreateInsertSql(ProductClass pData)
        {
            var sql = new List<ISqlInstruction>();
            if (pData.OrderID == 0)
            {
                pData.OrderID = dbManager.ExecuteScalar<int>(@"
SELECT ISNULL(MAX(OrderID), 0) + 1 AS Expr1
FROM ProductClass
WHERE (ProductTypeID = @p0)", pData.ProductTypeID);
            }
            sql.Add(
                new SqlInsert("ProductClass")
                        .InColumnValue("ProductClassID", pData.ProductClassID)
                        .InColumnValue("ProductTypeID", pData.ProductTypeID)
                        .InColumnValue("ProductClassName", pData.ProductClassName)
                        .InColumnValue("OrderID", pData.OrderID)
                );
            return sql;
        }

        protected override ISqlInstruction CreateQuerySql(Guid pStationID)
        {
            return new SqlQuery("ProductClass")
                 .Select("ProductClassID")
                 .Select("ProductTypeID")
                 .Select("ProductClassName")
                 .Select("OrderID")
                 .Where("ProductClassID", pStationID);
        }

        protected override IList<ISqlInstruction> CreateUpdateSql(ProductClass newData, ProductClass oldData)
        {
            var sql = new List<ISqlInstruction>();
            if (newData.ProductClassID != oldData.ProductClassID)
                return sql;

            var updateColumnCount = 0;
            var updateSql = new SqlUpdate("ProductClass").Where("ProductClassID", newData.ProductClassID);
            if (newData.ProductTypeID != oldData.ProductTypeID)
            {
                updateSql.Set("ProductTypeID", newData.ProductTypeID);
                updateColumnCount++;
            }
            if (newData.ProductClassName != oldData.ProductClassName)
            {
                updateSql.Set("ProductClassName", newData.ProductClassName);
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

        protected override Converter<IDataRecord, ProductClass> GetConverter()
        {
            return (record) =>
            {
                return new ProductClass()
                {
                    ProductClassID = record["ProductClassID"].CastTo<Guid>(),
                    ProductTypeID = record["ProductTypeID"].CastTo<Guid>(),
                    ProductClassName = record["ProductClassName"].ToString(),
                    OrderID = record["OrderID"].CastTo<int>()
                };
            };
        }

        protected override bool IsKeyEmpty(Guid pProductClassID)
        {
            return pProductClassID == null || pProductClassID == Guid.Empty;
        }

        public List<KeyValuePair<Guid, string>> GetDataSource(Guid typeID, Guid productClassID)
        {
            var sql = new SqlQuery("ProductClass")
                   .Select("ProductClassID")
                   .Select("ProductClassName")
                   .OrderBy("OrderID", true);

            if (typeID != null && typeID != Guid.Empty)
                sql.Where("ProductTypeID", typeID);

            if (productClassID != null && productClassID != Guid.Empty)
                sql.Where("ProductClassID", productClassID);

            return dbManager.ExecuteList(
                sql,
                (reader) =>
                {
                    return new KeyValuePair<Guid, string>(
                        reader["ProductClassID"].CastTo<Guid>(),
                        reader["ProductClassName"].ToString());

                });
        }
    }
}
