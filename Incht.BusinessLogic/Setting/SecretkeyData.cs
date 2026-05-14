using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.Setting
{
    /// <summary>
    /// Ftp设置
    /// </summary>
    public struct FtpSetting
    {
        public string Server { set; get; }
        public int Port { set; get; }
        public string UserID { set; get; }
        public string Password { set; get; }
    }

    /// <summary>
    /// 数据库连接设置
    /// </summary>
    public struct DbConnectionSetting
    {
        public string Provider { set; get; }
        public string ConnectionString { set; get; }
    }

    public enum SaveDataType
    {
        Local = 0,
        DataBase = 1,
        FtpServer = 2
    }

    /// <summary>
    /// 密钥内容
    /// </summary>
    public class SecretkeyData
    {
        public FtpSetting Ftp { set; get; }
        public Dictionary<DbClientType, DbConnectionSetting> Database { set; get; }
        public Dictionary<string, string> ExtendSetting { set; get; }
        public SaveDataType DataType { set; get; }

        public DateTime LicensingDate { set; get; }
        public DateTime ExpirationDate { set; get; }
    }
}
