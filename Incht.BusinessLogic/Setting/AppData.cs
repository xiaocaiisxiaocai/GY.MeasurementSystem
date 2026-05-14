using Incht.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.Setting
{
    public enum AuthorizeStatus
    {
        /// <summary>
        /// 没有授权
        /// </summary>
        NotAuthorized,
        /// <summary>
        /// 授权过期
        /// </summary>
        AuthorizeExpirationed,
        /// <summary>
        /// 数据库错误
        /// </summary>
        AuthorizeDatabaseError,
        /// <summary>
        /// 成功
        /// </summary>
        Succeeded
    }

    public class AppData
    {
        /// <summary>
        /// 令牌
        /// </summary>
        public Guid Token { private set; get; }
        /// <summary>
        /// 机器码
        /// </summary>
        public string MachineCode { private set; get; }
        /// <summary>
        /// 授权状态
        /// </summary>
        public AuthorizeStatus AuthorizeStatus { internal set; get; }
        /// <summary>
        /// 密钥信息
        /// </summary>
        public SecretkeyData SecretData { private set; get; }
        /// <summary>
        /// 基本设置
        /// </summary>
        public IniProfile<SystemSetting> Setting { private set; get; }
        /// <summary>
        /// 菜单
        /// </summary>
        public MainFormMenu Menu {private set; get; }
        internal AppData(Guid token, string mechineCode, SecretkeyData secretData, IniProfile<SystemSetting> setting, MainFormMenu menu)
        {
            Token = token;
            MachineCode = mechineCode;
            SecretData = secretData;
            Setting = setting;
            Menu = menu;
            AuthorizeStatus = AuthorizeStatus.NotAuthorized;
        }
    }
}
