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
    public class UserInfoRepository : BaseRepository<UserInfo, Guid>, IRepository
    {
        public void SetManager(IDbManager manager)
        {
            dbManager = manager;
        }

        public override UserInfo GetData(Guid id, bool getDataOnly = false)
        {
            var data = base.GetData(id, getDataOnly);
            if (IsKeyEmpty(id))
                return data;

            var list = dbManager.ExecuteList(new SqlQuery("UserPurview")
                 .Select("PurviewID")
                 .Select("UserID")
                 .Select("RoleID")
                .Where("UserID", data.UserID), (recordItem) =>
                {
                    return new UserPurview()
                    {
                        PurviewID = recordItem["PurviewID"].CastTo<Guid>(),
                        UserID = recordItem["UserID"].CastTo<Guid>(),
                        RoleID = recordItem["RoleID"].CastTo<Guid>()
                    };
                });
            data.Purview.AddRange(list);
            return data;
        }

        protected override IList<ISqlInstruction> CreateDeleteSql(Guid pUserID)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(new SqlDelete("UserInfo").Where("UserID", pUserID));
            sql.Add(new SqlDelete("UserPurview").Where("UserID", pUserID));
            return sql;
        }

        protected override UserInfo CreateEmptyData()
        {
            return new UserInfo()
            {
                UserID = Guid.NewGuid(),
                UserName = string.Empty,
                Password = string.Empty,
                TrueName = string.Empty,
                Remark = string.Empty,
                LastLogin = DateTime.Now,
                CreateTime = DateTime.Now,
                Purview = new List<UserPurview>(),
            };
        }

        protected override IList<ISqlInstruction> CreateInsertSql(UserInfo pData)
        {
            var sql = new List<ISqlInstruction>();
            sql.Add(
                new SqlInsert("UserInfo")
                        .InColumnValue("UserID", pData.UserID)
                        .InColumnValue("UserName", pData.UserName)
                        .InColumnValue("Password", pData.Password)
                        .InColumnValue("TrueName", pData.TrueName)
                        .InColumnValue("Remark", pData.Remark)
                        .InColumnValue("LastLogin", pData.LastLogin)
                        .InColumnValue("CreateTime", pData.CreateTime)
                );

            foreach (var item in pData.Purview)
            {
                sql.Add(
                new SqlInsert("UserPurview")
                        .InColumnValue("PurviewID", item.PurviewID)
                        .InColumnValue("UserID", item.UserID)
                        .InColumnValue("RoleID", item.RoleID)
               );
            }
            return sql;
        }

        protected override ISqlInstruction CreateQuerySql(Guid pUserID)
        {
            return new SqlQuery("UserInfo")
                 .Select("UserID")
                 .Select("UserName")
                 .Select("Password")
                 .Select("TrueName")
                 .Select("Remark")
                 .Select("LastLogin")
                 .Select("CreateTime")
                 .Where("UserID", pUserID);
        }

        protected override IList<ISqlInstruction> CreateUpdateSql(UserInfo newData, UserInfo oldData)
        {
            var sql = new List<ISqlInstruction>();
            if (newData.UserID != oldData.UserID)
                return sql;

            sql.Add(new SqlDelete("UserPurview").Where("UserID", newData.UserID));
            foreach (var item in newData.Purview)
            {
                sql.Add(
                new SqlInsert("UserPurview")
                        .InColumnValue("PurviewID", item.PurviewID)
                        .InColumnValue("UserID", item.UserID)
                        .InColumnValue("RoleID", item.RoleID)
               );
            }

            var updateColumnCount = 0;
            var updateSql = new SqlUpdate("UserInfo").Where("UserID", newData.UserID);
            if (newData.UserName != oldData.UserName)
            {
                updateSql.Set("UserName", newData.UserName);
                updateColumnCount++;
            }
            if (!string.IsNullOrEmpty(newData.Password) && newData.Password != oldData.Password)
            {
                updateSql.Set("Password", newData.Password);
                updateColumnCount++;
            }
            if (newData.TrueName != oldData.TrueName)
            {
                updateSql.Set("TrueName", newData.TrueName);
                updateColumnCount++;
            }
            if (newData.Remark != oldData.Remark)
            {
                updateSql.Set("Remark", newData.Remark);
                updateColumnCount++;
            }
            /*
            if (newData.LastLogin != oldData.LastLogin)
            {
                updateSql.Set("LastLogin", newData.LastLogin);
                updateColumnCount++;
            }
            if (newData.CreateTime != oldData.CreateTime)
            {
                updateSql.Set("CreateTime", newData.CreateTime);
                updateColumnCount++;
            }*/
            if (updateColumnCount > 0)
                sql.Add(updateSql);

            return sql;
        }

        protected override Converter<IDataRecord, UserInfo> GetConverter()
        {
            return (record) =>
            {
                return new UserInfo()
                {
                    UserID = record["UserID"].CastTo<Guid>(),
                    UserName = record["UserName"].ToString(),
                    Password = record["Password"].ToString(),
                    TrueName = record["TrueName"].ToString(),
                    Remark = record["Remark"].ToString(),
                    LastLogin = record["LastLogin"].CastTo<DateTime>(),
                    CreateTime = record["CreateTime"].CastTo<DateTime>(),
                    Purview = new List<UserPurview>()
                };
            };
        }

        protected override bool IsKeyEmpty(Guid pUserID)
        {
            return pUserID == null || pUserID == Guid.Empty;
        }

        public UserInfo GetUser(string userName)
        {
            var data = dbManager.ExecuteList(new SqlQuery("UserInfo")
                 .Select("UserID")
                 .Select("UserName")
                 .Select("Password")
                 .Select("TrueName")
                 .Select("Remark")
                 .Select("LastLogin")
                 .Select("CreateTime")
                 .Where("UserName", userName), GetConverter()).FirstOrDefault();

            if (data == null)
                return data;

            var list = dbManager.ExecuteList(new SqlQuery("UserPurview")
                 .Select("PurviewID")
                 .Select("UserID")
                 .Select("RoleID")
                .Where("UserID", data.UserID), (recordItem) =>
                {
                    return new UserPurview()
                    {
                        PurviewID = recordItem["PurviewID"].CastTo<Guid>(),
                        UserID = recordItem["UserID"].CastTo<Guid>(),
                        RoleID = recordItem["RoleID"].CastTo<Guid>()
                    };
                });
            data.Purview.AddRange(list);
            return data;
        }

        public void Login(Guid userID)
        {
            var updateSql = new SqlUpdate("UserInfo").
                Set("LastLogin", DateTime.Now).Where("UserID", userID);
            dbManager.ExecuteNonQuery(updateSql);
        }

        public bool UpdatePassword(Guid userID, string password)
        {
            var updateSql = new SqlUpdate("UserInfo").
             Set("Password", password).Where("UserID", userID);
            return dbManager.ExecuteNonQuery(updateSql) > 0;
        }

        public Guid GetUserID(string userName)
        {
            return dbManager.ExecuteScalar<Guid>(new SqlQuery("UserInfo")
                 .Select("UserID").Where("UserName", userName));
        }
    }
}
