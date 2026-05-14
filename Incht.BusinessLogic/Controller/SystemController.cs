using Incht.BusinessLogic.Model;
using Incht.BusinessLogic.Repository;
using Incht.BusinessLogic.Setting;
using Incht.BusinessLogic.ViewModel;
using Incht.Common.Extensions;
using Incht.Windows;
using Incht.Windows.Controller;
using Incht.Windows.Identity;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Incht.BusinessLogic.Controller
{
    /// <summary>
    /// 公共控制器
    /// </summary>
    [Controller("系统控制器", LifetimeStyle.Singleton, AssemblyGuid = "d51adc5a-d7a8-40fa-a9fd-b6b0973248be")]
    public class SystemController : SecurityController
    {
        private readonly bool dbMode = true;

        public SystemController()
        {
            AppID = "CPIT.2018.Gygd";
        }

        [Action("系统加载", Message = "正在加载中...")]
        public ActionResult<AppData> Initialization(string appid)
        {
            if (!appid.Equals(AppID))
                return ActionResult<AppData>.SetError("系统配置不正确");

            var errorMessage = "";
            var secretkeyData = GetSecretkeyData(out errorMessage);

            var menu = new MainFormMenu();
            var data = new AppData(SecurityToken, machineCode, secretkeyData, IniProfile<SystemSetting>.Instance, menu);

            if (secretkeyData == null)
            {
                data.AuthorizeStatus = AuthorizeStatus.NotAuthorized;
                return ActionResult<AppData>.SetError(errorMessage, data); //没有授权
            }

            var now = DateTime.Now;
            if (dbMode)
            {
                foreach (var dbConn in secretkeyData.Database)
                {
                    DbFactory.Initialization(
                            dbConn.Key,
                            dbConn.Value.Provider,
                            dbConn.Value.ConnectionString);

                    if (dbConn.Key == DbClientType.MsSql)
                    {
                        try
                        {
                            now = DbFactory.Repository<DatabaseRepository>().GetServerDate(DateTime.Now);
                            DbFactory.Repository<DatabaseRepository>().CheckDataBase();
                        }
                        catch (Exception ex)
                        {
                            data.AuthorizeStatus = AuthorizeStatus.AuthorizeDatabaseError;
                            return ActionResult<AppData>.SetError($"数据库连接失败,请网络和设置, {ex.Message}", data); //数据连接失败
                        }
                    }
                }
            }

            if (secretkeyData.LicensingDate == null || secretkeyData.ExpirationDate == null || secretkeyData.LicensingDate > now || secretkeyData.ExpirationDate < now)
            {
                secretkeyData.LicensingDate = now;
                SaveSecretkey(secretkeyData);
                data.AuthorizeStatus = AuthorizeStatus.AuthorizeExpirationed;
                return ActionResult<AppData>.SetError("授权过期", data); //授权过期
            }

            DbFactory.SetFtpSetting(
                secretkeyData.Ftp.Server,
                secretkeyData.Ftp.Port,
                secretkeyData.Ftp.UserID,
                secretkeyData.Ftp.Password);


            SetRoles();

            data.AuthorizeStatus = AuthorizeStatus.Succeeded;

            return ActionResult<AppData>.SetSuccess("初始化成功", data);
        }

        private void SetRoles()
        {
            var list = DbFactory.Repository<RoleInfoRepository>().GetList();
            if (list != null && list.Count > 0)
            {
                var roles = new List<RoleInfo>();
                roles.AddRange(list.Select(q => new RoleInfo(
                        q.RoleID,
                        q.RoleCode,
                        q.RoleName
                        )));
                foreach (var item in roles)
                {
                    RoleManager.AddRole(item);
                }
            }

            RoleManager.SetUserRole(RoleInfo.LoginedRole);
            RoleManager.SetGuestRole(RoleInfo.UnLoginRole);
        }

        [Action("保存授权", Message = "正在保存授权信息...")]
        public ActionResult<string> SaveLicense(Guid token, LicensingModel licensingData)
        {
            if (!token.Equals(SecurityToken) || licensingData == null)
                return ActionResult<string>.SetError("非法的调用", licensingData == null ? "提交数据不能为空" : "Token信息不正确");

            if (!licensingData.MachineCode.Equals(machineCode))
                return ActionResult<string>.SetError("非法的调用", "机器码不正确");

            var dataDecrypt = "";
            try
            {
                dataDecrypt = DecryptString(licensingData.License);
            }
            catch (Exception ex)
            {
                return ActionResult<string>.SetError("授权序号错误", ex.Message);
            }
            var expirationDate = dataDecrypt.CastTo(DateTime.MinValue);
            if (expirationDate < DateTime.Now)
                return ActionResult<string>.SetError("授权序号已经过期", licensingData.License);

            var secretkeyData = new SecretkeyData()
            {
                Ftp = new FtpSetting()
                {
                    Server = licensingData.FtpServer,
                    Port = licensingData.FtpPort,
                    UserID = licensingData.FtpUserName,
                    Password = licensingData.FtpPassword
                },
                Database = new Dictionary<DbClientType, DbConnectionSetting>()
                {
                    {
                        DbClientType.MsSql,
                        new DbConnectionSetting() {
                            Provider = licensingData.Provider,
                            ConnectionString = licensingData.ConnectionString
                        }
                    }
                },
                ExtendSetting = new Dictionary<string, string>(),
                DataType = (SaveDataType)licensingData.SaveDataType,
                LicensingDate = DateTime.Now,
                ExpirationDate = expirationDate
            };

            if (dbMode)
            {
                foreach (var dbConn in secretkeyData.Database)
                {
                    DbFactory.Initialization(
                            dbConn.Key,
                            dbConn.Value.Provider,
                            dbConn.Value.ConnectionString);


                    if (dbConn.Key == DbClientType.MsSql)
                    {
                        try
                        {
                            var now = DbFactory.Repository<DatabaseRepository>().GetServerDate(DateTime.Now);
                        }
                        catch (Exception ex)
                        {
                            return ActionResult<string>.SetError($"数据库连接失败,{ex.Message}", dbConn.Value.ConnectionString); //数据连接失败
                        }
                    }
                }
            }

            DbFactory.SetFtpSetting(
                secretkeyData.Ftp.Server,
                secretkeyData.Ftp.Port,
                secretkeyData.Ftp.UserID,
                secretkeyData.Ftp.Password);

            SaveSecretkey(secretkeyData);

            return ActionResult<string>.SetSuccess("", licensingData.License);
        }

        public ActionResult<string> SaveExpirationDate(Guid token, LicenseExpiredModel licensingData)
        {
            if (!token.Equals(SecurityToken) || licensingData == null)
                return ActionResult<string>.SetError("非法的调用", licensingData == null ? "提交数据不能为空" : "Token信息不正确");

            if (!licensingData.MachineCode.Equals(machineCode))
                return ActionResult<string>.SetError("非法的调用", "机器码不正确");

            var dataDecrypt = "";
            try
            {
                dataDecrypt = DecryptString(licensingData.License);
            }
            catch (Exception ex)
            {
#if DEBUG
                System.Diagnostics.Debug.WriteLine("调试授权码:" + EncryptString("2200-01-01"));
#endif
                return ActionResult<string>.SetError("授权序号错误", ex.Message);
            }
            var expirationDate = dataDecrypt.CastTo(DateTime.MinValue);
            if (expirationDate < DateTime.Now)
                return ActionResult<string>.SetError("授权序号已经过期", licensingData.License);

            var errorMessage = "";
            var secretkeyData = GetSecretkeyData(out errorMessage);

            secretkeyData.ExpirationDate = expirationDate;
            SaveSecretkey(secretkeyData);

            return ActionResult<string>.SetSuccess("", licensingData.License);
        }

        [Action("保存数据库设置", Message = "正在保存数据库设置...")]
        public ActionResult<string> SaveDatabase(Guid token, DatabaseModel licensingData)
        {
            if (!token.Equals(SecurityToken) || licensingData == null)
                return ActionResult<string>.SetError("非法的调用", licensingData == null ? "提交数据不能为空" : "Token信息不正确");

            var ftp = new FtpSetting()
            {
                Server = licensingData.FtpServer,
                Port = licensingData.FtpPort,
                UserID = licensingData.FtpUserName,
                Password = licensingData.FtpPassword
            };
            var database = new Dictionary<DbClientType, DbConnectionSetting>()
                {
                    {
                        DbClientType.MsSql,
                        new DbConnectionSetting() {
                            Provider = licensingData.Provider,
                            ConnectionString = licensingData.ConnectionString
                        }
                    }
                };
            var dataType = (SaveDataType)licensingData.SaveDataType;

            var now = DateTime.Now;
            foreach (var dbConn in database)
            {
                DbFactory.Initialization(
                        dbConn.Key,
                        dbConn.Value.Provider,
                        dbConn.Value.ConnectionString);


                if (dbConn.Key == DbClientType.MsSql)
                {
                    try
                    {
                        now = DbFactory.Repository<DatabaseRepository>().GetServerDate(DateTime.MaxValue);
                    }
                    catch (Exception ex)
                    {
                        return ActionResult<string>.SetError($"数据库连接失败,{ex.Message}", dbConn.Value.ConnectionString); //数据连接失败
                    }
                }
            }

            var errorMessage = "";
            var secretkeyData = GetSecretkeyData(out errorMessage);
            if (secretkeyData == null)
                return ActionResult<string>.SetError("系统没有授权", errorMessage); //没有授权

            secretkeyData.Database = database;
            secretkeyData.Ftp = ftp;
            secretkeyData.DataType = dataType;

            if (secretkeyData.LicensingDate == null || secretkeyData.ExpirationDate == null || secretkeyData.LicensingDate > now || secretkeyData.ExpirationDate < now)
            {
                secretkeyData.LicensingDate = now;
                SaveSecretkey(secretkeyData);
                return ActionResult<string>.SetError("系统授权信息已经过期", secretkeyData.ExpirationDate.ToString()); //授权过期
            }

            DbFactory.SetFtpSetting(
                secretkeyData.Ftp.Server,
                secretkeyData.Ftp.Port,
                secretkeyData.Ftp.UserID,
                secretkeyData.Ftp.Password);

            secretkeyData.LicensingDate = now;
            SaveSecretkey(secretkeyData);

            return ActionResult<string>.SetSuccess("", "保存数据成功");
        }

        [Action("获取数据源设置", Message = "正在获取数据源设置...")]
        public List<KeyValuePair<string, string>> GetDbProviders()
        {
            var providers = new List<KeyValuePair<string, string>>();
            providers.Add(new KeyValuePair<string, string>("System.Data.SqlClient", DbClientType.MsSql.ToString()));
            return providers;
        }

        private void SaveSecretkey(SecretkeyData secretkeyData)
        {
            IniProfile<SystemSetting>.Instance.Profile.Secretkey = EncryptString(secretkeyData.ToJsonString());
            IniProfile<SystemSetting>.Instance.Save();
        }


        private SecretkeyData GetSecretkeyData(out string errorMessage)
        {
            errorMessage = "";
            if (string.IsNullOrEmpty(IniProfile<SystemSetting>.Instance.Profile.Secretkey))
            {
#if DEBUG
                System.Diagnostics.Debug.WriteLine("调试授权码:" + EncryptString("2200-01-01"));
#endif
                errorMessage = "系统还未初始化";
                return default(SecretkeyData);
            }
            try
            {
                var dataDecrypt = DecryptString(IniProfile<SystemSetting>.Instance.Profile.Secretkey);
                return dataDecrypt.FromJsonString<SecretkeyData>();
            }
            catch (Exception ex)
            {
#if DEBUG
                System.Diagnostics.Debug.WriteLine("调试授权码:" + EncryptString("2200-01-01"));
#endif
                errorMessage = $"授权码错误, {ex.Message}";
                return default(SecretkeyData);
            }
        }

        private EventHandler GetMenuEventHandler(string linkUrl)
        {
            if (!string.IsNullOrEmpty(linkUrl))
            {
                var tags = linkUrl.Split('#');
                var callbackMethonName = "";
                if (tags.Length > 1)
                {
                    callbackMethonName = tags[1];
                }
                var url = tags[0].Split('?');
                var singleton = true;
                var max = false;
                var min = false;
                var width = 0;
                var height = 0;
                var top = 0;
                var left = 0;
                if (url.Length > 2)
                {
                    var urlParams = url[1].Split('&');
                    foreach (var param in urlParams)
                    {
                        var conditional = param.Split('=');
                        var paramName = conditional[0].ToLower();
                        var paramValue = conditional.Length < 1 ? "" : conditional[1].ToLower();

                        switch (paramName)
                        {
                            case "singleton":
                            case "one":
                                if (paramValue == "false")
                                    singleton = false;
                                break;
                            case "max":
                                if (paramValue == "true")
                                    max = true;
                                break;
                            case "min":
                                if (paramValue == "true")
                                    min = true;
                                break;
                            case "size":
                                var size = paramValue.Split(',');
                                if (size.Length > 1)
                                {
                                    int.TryParse(size[0], out width);
                                    int.TryParse(size[1], out height);
                                }
                                break;
                            case "location":
                                var location = paramValue.Split(',');
                                if (location.Length > 1)
                                {
                                    int.TryParse(location[0], out top);
                                    int.TryParse(location[1], out left);
                                }
                                break;
                            case "width":
                                int.TryParse(paramValue, out width);
                                break;
                            case "height":
                                int.TryParse(paramValue, out height);
                                break;
                            case "top":
                            case "y":
                                int.TryParse(paramValue, out top);
                                break;
                            case "left":
                            case "x":
                                int.TryParse(paramValue, out left);
                                break;
                        }
                    }
                }
                var formType = AppFramework.ExecutingAssembly.GetType(url[0]);
                if (formType == null || !formType.IsSubclassOf(typeof(Form)))
                    return null;

                var fsize = Size.Empty;
                var flocation = Point.Empty;

                if (width != 0 || height != 0)
                    fsize = new Size(width, height);

                if (max)
                    fsize = new Size(int.MaxValue, int.MaxValue);

                if (min)
                    fsize = new Size(int.MinValue, int.MinValue);

                if (top != 0 || left != 0)
                    flocation = new Point(left, top);

                var callback = default(EventHandler);
                if (!string.IsNullOrEmpty(callbackMethonName))
                {
                    var methonInfo = formType.GetMethod(callbackMethonName);
                    var methonParams = methonInfo.GetParameters();
                    if (methonParams.Length == 2 && methonParams[0].ParameterType == typeof(object) && methonParams[1].ParameterType == typeof(EventArgs))
                    {
                        callback = new EventHandler((o, e) =>
                        {
                            methonInfo.Invoke(o, new[] { o, e });
                        });
                    }
                }

                //如果提前初始窗体，在Singleton窗体模式，如果先初始Form，已经打开过窗口的，仍然会初始窗口，所以修改为type
                return new EventHandler((sender, e) =>
                {
                    AppFramework.Context.LoadSubForm(formType, singleton, fsize, flocation, callback);
                });
            }
            return null;
        }

        [Action("系统登陆", Message = "正在登陆...")]
        public ActionResult<UserInfo> Login(LoginModel loginModel)
        {
            var user = new UserInfo(loginModel.UserName, loginModel.Password);
            var result = SignInManager.SignIn(user, loginModel.IsPersistent);
            if (result.Succeeded)
                return ActionResult<UserInfo>.SetSuccess(result.ToString(), user);
            else
                return ActionResult<UserInfo>.SetError(result.ToString());
        }

        [Action("修改密码", Message = "正在修改密码...")]
        public ActionResult<string> ModifyPassWord(string oldPass, string newPass1)
        {
            if (SignInManager.Principal == null)
            {
                return ActionResult<string>.SetError("用户未登录。", null);
            }

            var user = SignInManager.Principal.Identity as UserInfo;
            if (user == null)
            {
                return ActionResult<string>.SetError("用户信息异常。", null);
            }
            var pw = UserInfo.GetSaltPassword(user.UserName, oldPass);

            if (user.Password != pw)
            {
                return ActionResult<string>.SetError("用户密码错误。", null);
            }
            var npw = UserInfo.GetSaltPassword(user.UserName, newPass1);
            if (user.ModifyPassord(newPass1))
            {
                return ActionResult<string>.SetSuccess("修改密码成功", null);
            }
            return ActionResult<string>.SetError("修改密码失败", null);
        }
    }
}
