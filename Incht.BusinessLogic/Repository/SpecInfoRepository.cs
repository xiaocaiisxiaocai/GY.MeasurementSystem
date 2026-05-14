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
    public class SpecInfoRepository : BaseRepository<SpecInfo, Guid>, IRepository
    {
        public void SetManager(IDbManager manager)
        {
            dbManager = manager;
        }

        public override SpecInfo GetData(Guid id, bool getDataOnly = false)
        {
            var data = base.GetData(id, getDataOnly);
            if (IsKeyEmpty(id))
                return data;

            var list = dbManager.ExecuteList(new SqlQuery("SpecItem")
                .Select("SpecItemID")
                .Select("SeqID")
                .Select("SystemID")
                .Select("ItemName")
                .Select("TestTemp")
                .Select("TestInfo")
                .Select("ComputeSetting")
                .Select("OrderID")
                .OrderBy("OrderID",true)
                .Where("SeqID", data.SeqID), (recordItem) =>
                {
                    return new SpecItem()
                    {
                        SpecItemID = recordItem["SpecItemID"].CastTo<Guid>(),
                        SeqID = recordItem["SeqID"].CastTo<Guid>(),
                        SystemID = recordItem["SystemID"].CastTo<Guid>(),
                        ItemName = recordItem["ItemName"].ToString(),
                        TestTemp = recordItem["TestTemp"].ToString(),
                        TestInfo = recordItem["TestInfo"].ToString(),
                        ComputeSetting = recordItem["ComputeSetting"].ToString(),
                        OrderID = recordItem["OrderID"].CastTo<int>()
                    };
                });
            data.SpecItems.AddRange(list);
            return data;
        }

        protected override IList<ISqlInstruction> CreateDeleteSql(Guid pSeqID)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(new SqlDelete("SpecInfo").Where("SeqID", pSeqID));
            sql.Add(new SqlDelete("SpecItem").Where("SeqID", pSeqID));
            return sql;
        }

        protected override SpecInfo CreateEmptyData()
        {
            return new SpecInfo()
            {
                SeqID = Guid.NewGuid(),
                SeqName = string.Empty,
                StationID = Guid.Empty,
                ProductID = Guid.Empty,
                CenterWavelenghs = "",
                WavelenghStart = 0.0D,
                WavelenghEnd = 0.0D,
                WavelenghStep = 0.0D,
                TempSetting = string.Empty,
                SeqData = string.Empty,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now,
                SeqVersion = 0,
                SeqStatus = 0,
                SpecItems = new List<SpecItem>()
            };
        }

        protected override IList<ISqlInstruction> CreateInsertSql(SpecInfo pData)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(
                new SqlInsert("SpecInfo")
                        .InColumnValue("SeqID", pData.SeqID)
                        .InColumnValue("SeqName", pData.SeqName)
                        .InColumnValue("StationID", pData.StationID)
                        .InColumnValue("ProductID", pData.ProductID)
                        .InColumnValue("CenterWavelenghs", pData.CenterWavelenghs)
                        .InColumnValue("WavelenghStart", pData.WavelenghStart)
                        .InColumnValue("WavelenghEnd", pData.WavelenghEnd)
                        .InColumnValue("WavelenghStep", pData.WavelenghStep)
                        .InColumnValue("TempSetting", pData.TempSetting)
                        .InColumnValue("SeqData", pData.SeqData)
                        .InColumnValue("CreateTime", pData.CreateTime)
                        .InColumnValue("UpdateTime", pData.UpdateTime)
                        .InColumnValue("SeqVersion", pData.SeqVersion)
                        .InColumnValue("SeqStatus", pData.SeqStatus)
                );
            
            AddSpecItems(sql, pData);
            return sql;
        }

        protected override ISqlInstruction CreateQuerySql(Guid pSeqID)
        {
            return new SqlQuery("SpecInfo")
                 .Select("SeqID")
                 .Select("SeqName")
                 .Select("StationID")
                 .Select("ProductID")
                 .Select("CenterWavelenghs")
                 .Select("WavelenghStart")
                 .Select("WavelenghEnd")
                 .Select("WavelenghStep")
                 .Select("TempSetting")
                 .Select("SeqData")
                 .Select("CreateTime")
                 .Select("UpdateTime")
                 .Select("SeqVersion")
                 .Select("SeqStatus")
                 .Where("SeqID", pSeqID);
        }

        protected override IList<ISqlInstruction> CreateUpdateSql(SpecInfo newData, SpecInfo oldData)
        {
            var sql = new List<ISqlInstruction>();
            if (newData.SeqID != oldData.SeqID)
                return sql;

            sql.Add(new SqlDelete("SpecItem").Where("SeqID", newData.SeqID));

            AddSpecItems(sql, newData);

            var updateColumnCount = 0;
            var updateSql = new SqlUpdate("SpecInfo").Where("SeqID", newData.SeqID);
            if (newData.SeqName != oldData.SeqName)
            {
                updateSql.Set("SeqName", newData.SeqName);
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
            if (newData.CenterWavelenghs != oldData.CenterWavelenghs)
            {
                updateSql.Set("CenterWavelenghs", newData.CenterWavelenghs);
                updateColumnCount++;
            }
            if (newData.WavelenghStart != oldData.WavelenghStart)
            {
                updateSql.Set("WavelenghStart", newData.WavelenghStart);
                updateColumnCount++;
            }
            if (newData.WavelenghEnd != oldData.WavelenghEnd)
            {
                updateSql.Set("WavelenghEnd", newData.WavelenghEnd);
                updateColumnCount++;
            }
            if (newData.WavelenghStep != oldData.WavelenghStep)
            {
                updateSql.Set("WavelenghStep", newData.WavelenghStep);
                updateColumnCount++;
            }
            if (newData.TempSetting != oldData.TempSetting)
            {
                updateSql.Set("TempSetting", newData.TempSetting);
                updateColumnCount++;
            }
            if (newData.SeqData != oldData.SeqData)
            {
                updateSql.Set("SeqData", newData.SeqData);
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
            if (newData.SeqVersion != oldData.SeqVersion)
            {
                updateSql.Set("SeqVersion", newData.SeqVersion);
                updateColumnCount++;
            }
            if (newData.SeqStatus != oldData.SeqStatus)
            {
                updateSql.Set("SeqStatus", newData.SeqStatus);
                updateColumnCount++;
            }
            if (updateColumnCount > 0)
                sql.Add(updateSql);
            return sql;
        }

        private void AddSpecItems(List<ISqlInstruction> sql, SpecInfo newData)
        {
            var sqlCount = 0;
            var sbSql = new StringBuilder();
            foreach (var item in newData.SpecItems)
            {
                if (sqlCount < 1)
                {
                    sbSql.Append("insert into SpecItem (SpecItemID,SeqID,SystemID,ItemName,TestTemp,TestInfo,ComputeSetting,OrderID) values ");
                }
                else
                {
                    sbSql.Append(", ");
                }
                sbSql.Append($"('{item.SpecItemID}','{newData.SeqID}','{item.SystemID}','{item.ItemName}','{item.TestTemp}','{item.TestInfo}','{item.ComputeSetting}',{item.OrderID})");

                sqlCount++;
            }
            sql.Add(new SqlExp(sbSql.ToString()));

            /*
            foreach (var item in newData.SpecItems)
            {
                sql.Add(
                 new SqlInsert("SpecItem")
                       .InColumnValue("SpecItemID", item.SpecItemID)
                       .InColumnValue("SeqID", newData.SeqID)
                       .InColumnValue("SystemID", item.SystemID)
                       .InColumnValue("ItemName", item.ItemName)
                       .InColumnValue("TestTemp", item.TestTemp)
                       .InColumnValue("TestInfo", item.TestInfo)
                       .InColumnValue("ComputeSetting", item.ComputeSetting)
                       .InColumnValue("OrderID", item.OrderID)
               );
            }
            */
        }

        protected override Converter<IDataRecord, SpecInfo> GetConverter()
        {
            return (record) =>
            {
                return new SpecInfo()
                {
                    SeqID = record["SeqID"].CastTo<Guid>(),
                    SeqName = record["SeqName"].ToString(),
                    StationID = record["StationID"].CastTo<Guid>(),
                    ProductID = record["ProductID"].CastTo<Guid>(),
                    CenterWavelenghs = record["CenterWavelenghs"].ToString(),
                    WavelenghStart = record["WavelenghStart"].CastTo<double>(),
                    WavelenghEnd = record["WavelenghEnd"].CastTo<double>(),
                    WavelenghStep = record["WavelenghStep"].CastTo<double>(),
                    TempSetting = record["TempSetting"].ToString(),
                    SeqData = record["SeqData"].ToString(),
                    CreateTime = record["CreateTime"].CastTo<DateTime>(),
                    UpdateTime = record["UpdateTime"].CastTo<DateTime>(),
                    SeqVersion = record["SeqVersion"].CastTo<int>(),
                    SeqStatus = record["SeqStatus"].CastTo<int>(),
                    SpecItems = new List<SpecItem>()
                };
            };
        }

        protected override bool IsKeyEmpty(Guid pSeqID)
        {
            return pSeqID == null || pSeqID == Guid.Empty;
        }

        public List<KeyValuePair<Guid, string>> GetDataSource(Guid productID, Guid stationID, bool showAll)
        {
            var sql = new SqlQuery("SpecInfo")
                .Select("SeqID")
                .Select("SeqName");
            if (productID != null && productID != Guid.Empty)
                sql.Where("ProductID", productID);
            if (stationID != null && stationID != Guid.Empty)
                sql.Where("StationID", stationID);

            if (!showAll)
                sql.Where("SeqStatus", 1);

            return dbManager.ExecuteList(sql,
                (reader) =>
                {
                    return new KeyValuePair<Guid, string>(
                        reader["SeqID"].CastTo<Guid>(),
                        reader["SeqName"].ToString());
                });
        }

        public bool SetStatus(Guid pSeqID, int status)
        {
            var sql = new SqlUpdate("SpecInfo")
                .Set("SeqStatus", status)
                .Where("SeqID", pSeqID);

            return dbManager.ExecuteNonQuery(sql) > 0;
        }
    }
}
