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
    public class ProductTypeRepository : BaseRepository<ProductType, Guid>, IRepository
    {
        public void SetManager(IDbManager manager)
        {
            dbManager = manager;
        }

        protected override IList<ISqlInstruction> CreateDeleteSql(Guid pProductTypeID)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(new SqlDelete("ProductType").Where("ProductTypeID", pProductTypeID));
            return sql;
        }

        protected override ProductType CreateEmptyData()
        {
            return new ProductType()
            {
                ProductTypeID = Guid.NewGuid(),
                ProductTypeName = string.Empty
            };
        }

        protected override IList<ISqlInstruction> CreateInsertSql(ProductType pData)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(
                new SqlInsert("ProductType")
                        .InColumnValue("ProductTypeID", pData.ProductTypeID)
                        .InColumnValue("ProductTypeName", pData.ProductTypeName)
                );
            return sql;
        }

        protected override ISqlInstruction CreateQuerySql(Guid pProductTypeID)
        {
            return new SqlQuery("ProductType")
                 .Select("ProductTypeID")
                 .Select("ProductTypeName")
                 .Where("ProductTypeID", pProductTypeID);
        }

        protected override IList<ISqlInstruction> CreateUpdateSql(ProductType newData, ProductType oldData)
        {
            var sql = new List<ISqlInstruction>();
            if (newData.ProductTypeID != oldData.ProductTypeID)
                return sql;

            var updateColumnCount = 0;
            var updateSql = new SqlUpdate("ProductType").Where("ProductTypeID", newData.ProductTypeID);
            if (newData.ProductTypeName != oldData.ProductTypeName)
            {
                updateSql.Set("ProductTypeName", newData.ProductTypeName);
                updateColumnCount++;
            }
            if (updateColumnCount > 0)
                sql.Add(updateSql);
            return sql;
        }

        protected override Converter<IDataRecord, ProductType> GetConverter()
        {
            return (record) =>
            {
                return new ProductType()
                {
                    ProductTypeID = record["ProductTypeID"].CastTo<Guid>(),
                    ProductTypeName = record["ProductTypeName"].ToString()
                };
            };
        }

        protected override bool IsKeyEmpty(Guid pProductTypeID)
        {
            return pProductTypeID == null || pProductTypeID == Guid.Empty;
        }

        public List<KeyValuePair<Guid, string>> GetDataSource(Guid typeID)
        {
            var sql = new SqlQuery("ProductType")
                   .Select("ProductTypeID")
                   .Select("ProductTypeName");
            if (typeID != null && typeID != Guid.Empty)
                sql.Where("ProductTypeID", typeID);

            return dbManager.ExecuteList(
                sql,
                (reader) =>
                {
                    return new KeyValuePair<Guid, string>(
                        reader["ProductTypeID"].CastTo<Guid>(),
                        reader["ProductTypeName"].ToString());
                });
        }

        public List<KeyValuePair<Guid, string>> GetDataSourceByProductID(Guid productID)
        {
            var sql = new SqlQuery("ProductType")
                  .Select("ProductType.ProductTypeID, ProductType.ProductTypeName")
                  .LeftOuterJoin("ProductInfo", new SqlExp("ProductType.ProductTypeID = ProductInfo.ProductTypeID"))
                  .GroupBy("ProductType.ProductTypeID", "ProductType.ProductTypeName");

            if (productID != null && productID != Guid.Empty)
                sql.Where("ProductInfo.ProductID", productID);

            return dbManager.ExecuteList(
                sql,
                (reader) =>
                {
                    return new KeyValuePair<Guid, string>(
                        reader["ProductTypeID"].CastTo<Guid>(),
                        reader["ProductTypeName"].ToString());
                });
        }
    }
}
