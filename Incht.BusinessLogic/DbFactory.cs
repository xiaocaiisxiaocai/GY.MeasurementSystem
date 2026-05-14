using Incht.BusinessLogic.Repository;
using Incht.BusinessLogic.Setting;
using Incht.Common.Utility;
using Incht.Data;
using Incht.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic
{
    public class DbFactory
    {
        public static FtpSetting FTPSetting { private set; get; }
        public static bool Initialization(DbClientType type, string providerName, string connectionString)
        {
            var dbID = type.ToString();
            try
            {
                DbRegistry.RegisterDatabase(dbID, providerName, connectionString);
            }
            catch (Exception ex)
            {
                AppFramework.WriteLog(ex);
                return false;
            }
            return true;
        }
        public static void SetFtpSetting(string server, int port, string userID, string password)
        {
            FTPSetting = new FtpSetting()
            {
                Server = server,
                Port = port,
                UserID = userID,
                Password = password
            };
        }

        public static T Repository<T>(bool isStatic = true, IDbManager dbManage = null) where T : class, IRepository, new()
        {
            if (dbManage == null)
                dbManage = MsSql;

            if (!isStatic)
            {
                var repository = new T();
                repository.SetManager(dbManage);
                return repository;
            }

            lock (typeof(T))
            {
                if (Singleton<T>.Instance == null)
                {
                    Singleton<T>.Instance = new T();
                    Singleton<T>.Instance.SetManager(dbManage);
                }
            }
            return Singleton<T>.Instance;
        }

        public static IDbManager MySql
        {
            get
            {
                return GetDbManager(DbClientType.MySql.ToString(), true);
            }
        }

        public static IDbManager Sqlite
        {
            get
            {
                return GetDbManager(DbClientType.Sqlite.ToString(), true);
            }
        }

        public static IDbManager MsSql
        {
            get
            {
                return GetDbManager(DbClientType.MsSql.ToString(), true);
            }
        }
        
        private static IDbManager GetDbManager(string databaseId, bool shared)
        {
            if (!shared)
                return new DbManager(databaseId, shared);

            if (!DisposableItems.Instance.ContainsKey(databaseId))
            {
                DisposableItems.Instance[databaseId] = new DbManager(databaseId, shared);
            }
            return DisposableItems.Instance[databaseId] as DbManager;
        }

    }
}
