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
    public class ProductInfoRepository : BaseRepository<ProductInfo, Guid>, IRepository
    {
        public void SetManager(IDbManager manager)
        {
            dbManager = manager;
        }

        protected override IList<ISqlInstruction> CreateDeleteSql(Guid pProductID)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(new SqlDelete("ProductInfo").Where("ProductID", pProductID));
            return sql;
        }

        protected override ProductInfo CreateEmptyData()
        {
            return new ProductInfo()
            {
                ProductID = Guid.NewGuid(),
                ProductTypeID = Guid.Empty,
                ProductClassID = Guid.Empty,
                ProductCode = string.Empty,
                ProductName = string.Empty,
                ProductRemark = string.Empty,
                ProductTagCurve = string.Empty
            };
        }

        protected override IList<ISqlInstruction> CreateInsertSql(ProductInfo pData)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(
                new SqlInsert("ProductInfo")
                        .InColumnValue("ProductID", pData.ProductID)
                        .InColumnValue("ProductTypeID", pData.ProductTypeID)
                        .InColumnValue("ProductClassID", pData.ProductClassID)
                        .InColumnValue("ProductCode", pData.ProductCode)
                        .InColumnValue("ProductName", pData.ProductName)
                        .InColumnValue("ProductRemark", pData.ProductRemark)
                        .InColumnValue("ProductTagCurve", pData.ProductTagCurve)
                );
            return sql;
        }

        protected override ISqlInstruction CreateQuerySql(Guid pProductID)
        {
            return new SqlQuery("ProductInfo")
                 .Select("ProductID")
                 .Select("ProductTypeID")
                 .Select("ProductClassID")
                 .Select("ProductCode")
                 .Select("ProductName")
                 .Select("ProductRemark")
                 .Select("ProductTagCurve")
                 .Where("ProductID", pProductID);
        }

        protected override IList<ISqlInstruction> CreateUpdateSql(ProductInfo newData, ProductInfo oldData)
        {
            var sql = new List<ISqlInstruction>();
            if (newData.ProductID != oldData.ProductID)
                return sql;

            var updateColumnCount = 0;
            var updateSql = new SqlUpdate("ProductInfo").Where("ProductID", newData.ProductID);
            if (newData.ProductTypeID != oldData.ProductTypeID)
            {
                updateSql.Set("ProductTypeID", newData.ProductTypeID);
                updateColumnCount++;
            }
            if (newData.ProductClassID != oldData.ProductClassID)
            {
                updateSql.Set("ProductClassID", newData.ProductClassID);
                updateColumnCount++;
            }
            if (newData.ProductCode != oldData.ProductCode)
            {
                updateSql.Set("ProductCode", newData.ProductCode);
                updateColumnCount++;
            }
            if (newData.ProductName != oldData.ProductName)
            {
                updateSql.Set("ProductName", newData.ProductName);
                updateColumnCount++;
            }
            if (newData.ProductRemark != oldData.ProductRemark)
            {
                updateSql.Set("ProductRemark", newData.ProductRemark);
                updateColumnCount++;
            }
            if (newData.ProductTagCurve != oldData.ProductTagCurve)
            {
                updateSql.Set("ProductTagCurve", newData.ProductTagCurve);
                updateColumnCount++;
            }
            if (updateColumnCount > 0)
                sql.Add(updateSql);
            return sql;
        }

        protected override Converter<IDataRecord, ProductInfo> GetConverter()
        {
            return (record) =>
            {
                return new ProductInfo()
                {
                    ProductID = record["ProductID"].CastTo<Guid>(),
                    ProductTypeID = record["ProductTypeID"].CastTo<Guid>(),
                    ProductClassID = record["ProductClassID"].CastTo<Guid>(),
                    ProductCode = record["ProductCode"].ToString(),
                    ProductName = record["ProductName"].ToString(),
                    ProductRemark = record["ProductRemark"].ToString(),
                    ProductTagCurve = record["ProductTagCurve"].ToString()
                };
            };
        }

        protected override bool IsKeyEmpty(Guid pProductID)
        {
            return pProductID == null || pProductID == Guid.Empty;
        }

        public List<ProductInfo> GetList(Guid productType, Guid productClass, Guid productID)
        {
            var sql = new SqlQuery("ProductInfo")
                .Select("ProductID")
                .Select("ProductTypeID")
                .Select("ProductClassID")
                .Select("ProductCode")
                .Select("ProductName")
                .Select("ProductRemark")
                .Select("ProductTagCurve");

            if (productType != null && productType != Guid.Empty)
            {
                sql.Where("ProductTypeID", productType);
            }
            if (productClass != null && productClass != Guid.Empty)
            {
                sql.Where(Exp.Eq("ProductClassID", productClass) | Exp.Eq("ProductClassID", Guid.Empty));
            }
            if (productID != null && productID != Guid.Empty)
            {
                sql.Where("ProductID", productID);
            }
            return dbManager.ExecuteList(
                sql, GetConverter());
        }

        public List<KeyValuePair<Guid, string>> GetDataSource(Guid productType, Guid productClass)
        {

            var sql = new SqlQuery("ProductInfo")
                .Select("ProductID")
                .Select("ProductCode")
                .Where("ProductTypeID", productType);
            
            if (productClass != null && productClass != Guid.Empty)
            {
                sql.Where(Exp.Eq("ProductClassID", productClass) | Exp.Eq("ProductClassID", Guid.Empty));
            }
            //else
            //{
            //    sql.Where("ProductClassID", Guid.Empty);
            //}

            return dbManager.ExecuteList(
                sql,
                (reader) =>
                {
                    return new KeyValuePair<Guid, string>(
                        reader["ProductID"].CastTo<Guid>(),
                        reader["ProductCode"].ToString());

                });
        }
    }
}
