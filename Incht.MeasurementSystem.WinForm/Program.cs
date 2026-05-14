using Incht.BusinessLogic;
using Incht.BusinessLogic.Controller;
using Incht.BusinessLogic.Setting;
using Incht.BusinessLogic.ViewModel;
using Incht.Common.Extensions;
using Incht.Data;
using Incht.Windows;
using Incht.Windows.Identity;
using Incht.WinForm.MeasurementSystem;
using Incht.WinForm.MeasurementSystem.CPIT;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Incht.WinForm.Framework
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Initialization();
        }

        public const bool MainFormTopMost = false;
        public const string AppID = "CPIT.2018.Gygd";

        /// <summary>
        /// 客户Logo
        /// </summary>
        public static Image CustomerLogo { private set; get; } = Properties.Resources.cplogo;

        /// <summary>
        /// 系统数据
        /// </summary>
        public static AppData SystemData { private set; get; }

        /// <summary>
        /// 获取数据管理
        /// </summary>
        /// <returns></returns>
        public static IDbManager GetDbManager()
        {
            return DbFactory.MsSql;
        }

        private static void Initialization()
        {
            AppFramework.OpenMainForm<FormMain>(true, true, InitializationMainForm);
        }

        private static void InitializationMainForm(FormMain mainForm)
        {
            for (int i = 0; i < mainForm.Controls.Count; i++)
            {
                if (mainForm.Controls[i].GetType().ToString() == "System.Windows.Forms.MdiClient")
                {
                    TestSystemTypeSetting.Client = (MdiClient)mainForm.Controls[i];
                    break;
                }
            }

            try
            {
                mainForm.Icon = Windows.FontImages.FontAwesome.GetFontAwesomeIcon(Windows.FontImages.FontAwesomeType.FA_DESKTOP, 24, Color.DodgerBlue);//   Properties.Resources.icon;
            }
            catch //Windows XP不支持
            {
                //mainForm.Icon = Properties.Resources.icon;
            }
            mainForm.Text = "正在载入系统...";

            mainForm.GetService<SystemController>().ExecuteAsync(
            c => c.Initialization(AppID),
            (result) =>
            {
                SystemData = result.Data;

                mainForm.Text = $"{SystemData.Setting.Profile.AppTitle} v{Application.ProductVersion}";
                mainForm.TopMost = MainFormTopMost;
                mainForm.TipMessage("技术支持: 深圳市宸平信息技术有限公司");


                var days = 0D;
                if (SystemData != null && SystemData.SecretData != null)
                    days = (SystemData.SecretData.ExpirationDate - DateTime.Now).TotalDays;

                if (days == 0D)
                {
                    mainForm.SetInfo("请联系供应商授权。");
                }
                else if (days < 10D)
                {
                    mainForm.SetInfo($"您的系统将于{Math.Ceiling(days)}天内过期,请联系供应商授权。");
                }

                MenuItem modifyDbItem = CreateContextMenu();

                if (result.Status && SystemData != null && SystemData.AuthorizeStatus == AuthorizeStatus.Succeeded)
                {
                    GetCustomerLogo();

                    //注册测试计算函数
                    Incht.MeasurementSystem.Framework.Calculate.Measuring.PointTestMeasuring.Regisry();
                    //注册仪器
                    PointTestSystem.MeasurementController.Regisry();

                    CreateMainFormMenu(result.Data.Menu);
                    AppFramework.Context.BindingMenu(result.Data.Menu);

                    if (SystemData.Setting.Profile.EnabledSystemTypes.Length < 1)
                        return;

                    TestSystemTypeSetting.LoadSystem(SystemData.Setting.Profile.EnabledSystemTypes[0]);
                    return;
                }

                AppFramework.Context.ShowError(result.Message);
                if (SystemData != null && SystemData.AuthorizeStatus == AuthorizeStatus.AuthorizeDatabaseError)
                {
                    if (!SystemData.Setting.Profile.EnabledSystemTypes.Contains(0))
                        return;

                    //载入数据库修改 FormDatabase
                    modifyDbItem.Visible = true;

                    return;
                }
                else if (SystemData != null && SystemData.AuthorizeStatus == AuthorizeStatus.NotAuthorized)
                {
                    AppFramework.Context.MainForm.ContextMenu = null;
                    //载入授权窗体 FormLicensing
                    AppFramework.Context.LoadSubForm<FormLicensing>(true, Size.Empty, Point.Empty);
                    return;
                }
                else if (SystemData != null && SystemData.AuthorizeStatus == AuthorizeStatus.AuthorizeExpirationed)
                {
                    //载入重新授权窗体 FormLicenseExpired
                    AppFramework.Context.LoadSubForm<FormLicenseExpired>(true, Size.Empty, Point.Empty);
                    return;
                }
                else
                {
                    AppFramework.Exit();
                }
            });
        }

        /// <summary>
        /// 创建右键菜单
        /// </summary>
        /// <returns></returns>
        private static MenuItem CreateContextMenu()
        {
            var context = new ContextMenu();
            var modifyDbItem = new MenuItem()
            {
                Name = Guid.NewGuid().ToString(),
                Shortcut = Shortcut.AltF5,
                Text = "修改数据库连接",
                Visible = false
            };
            modifyDbItem.Click += (o, arg) =>
            {
                AppFramework.Context.LoadSubForm<FormDatabase>(true, Size.Empty, Point.Empty);
            };
            context.MenuItems.Add(modifyDbItem);

            var licenseDbItem = new MenuItem()
            {
                Name = Guid.NewGuid().ToString(),
                Shortcut = Shortcut.AltF6,
                Text = "重新授权",
                Visible = false
            };
            licenseDbItem.Click += (o, arg) =>
            {
                AppFramework.Context.LoadSubForm<FormLicenseExpired>(true, Size.Empty, Point.Empty);
            };
            context.MenuItems.Add(licenseDbItem);

            AppFramework.Context.MainForm.ContextMenu = context;
            return modifyDbItem;
        }

        /// <summary>
        /// 关闭测试窗体
        /// </summary>
        private static void MeasurementTestCloseForm()
        {
            Form[] forms;
            var mainForm = AppFramework.Context.MainForm;
            if (mainForm.IsMdiContainer)
                forms = mainForm.MdiChildren;
            else
                forms = mainForm.OwnedForms;

            foreach (Form frm in forms)
            {
                var type = frm.GetType();
                if (type != typeof(PointTestSystem.FormMeasurementTest))
                    continue;

                frm.Close();
                return;
            }

        }

        /// <summary>
        /// 获取客户LOGO
        /// </summary>
        private static void GetCustomerLogo()
        {
            if (!string.IsNullOrEmpty(SystemData.Setting.Profile.CustomerLogo))
            {
                var logofi = new FileInfo(SystemData.Setting.Profile.CustomerLogo);
                if (logofi.Exists)
                {
                    try
                    {
                        using (var fs = logofi.OpenRead())
                        {
                            byte[] data = new byte[fs.Length];
                            fs.Read(data, 0, data.Length);
                            fs.Close();
                            MemoryStream ms = new MemoryStream(data);
                            CustomerLogo = Image.FromStream(ms);
                        }
                    }
                    catch (Exception ex)
                    {
                        AppFramework.WriteLog(ex);
                    }
                }
            }
        }

        private static void CreateMainFormMenu(MainFormMenu menu)
        {
            var unlogin = BusinessLogic.Model.RoleInfo.UnLoginRole.RoleID;
            var logined = BusinessLogic.Model.RoleInfo.LoginedRole.RoleID;

            #region 作业菜单
            var menu1 = menu.Add(
                  Guid.Empty,
                  "作业(&W)",
                  Guid.Empty,
                  Keys.None,
                  null,
                  null,
                  MainFormMenuItemDisplayType.NormalItem
                  );

            foreach (var id in TestSystemTypeSetting.GetSupportSystemIDs())
            {
                if (id < 1)
                    continue;
                var text = TestSystemTypeSetting.GetSystemName(id);
                if (!SystemData.Setting.Profile.EnabledSystemTypes.Contains(id) ||
                    string.IsNullOrEmpty(text))
                    continue;

                menu1.Add(
                  Guid.Empty,
                  text,
                  Guid.Empty,
                  Keys.None,
                  null,
                  (o, e) =>
                  {
                      //MeasurementTestCloseForm();
                      TestSystemTypeSetting.LoadSystem(id);
                  },
                  MainFormMenuItemDisplayType.HideItem);
            }

            menu1.Add(
               Guid.Empty,
               "-",
               Guid.Empty,
               Keys.None,
               null,
               null,
               MainFormMenuItemDisplayType.NormalItem);

            menu1.Add(
               Guid.Empty,
               "退出测试系统",
               Guid.Empty,
               Keys.None,
               null,
               (o, e) =>
               {
                   AppFramework.Context.MainForm.Close();
               },
               MainFormMenuItemDisplayType.NormalItem);

            #endregion

            #region 视图菜单
            var menu2 = menu.Add(
                Guid.Empty,
                "视图(&V)",
                Guid.Empty,
                Keys.None,
                null,
                null,
                MainFormMenuItemDisplayType.MdiWindowListItem
                );
            #endregion

            #region 管理菜单
            var menu3 = menu.Add(
               Guid.Empty,
               "管理(&S)",
               Guid.Empty,
               Keys.None,
               null,
               null,
               MainFormMenuItemDisplayType.NormalItem
               );

            menu3.Add(
                Guid.Empty,
                "系统登录",
                unlogin,
                Keys.None,
                null,
                (o, e) =>
                {
                    AppFramework.Context.LoadSubForm<FormCPITLogin>(true, Size.Empty, Point.Empty);
                },
                MainFormMenuItemDisplayType.HideItem);

            menu3.Add(
                Guid.Empty,
                "退出登录",
                logined,
                Keys.None,
                null,
                (o, e) =>
                {
                    SignInManager.SignOut();
                    AppFramework.Context.GetMainForm<FormMain>().SetUserName("未登录");
                },
                MainFormMenuItemDisplayType.HideItem);


            menu3.Add(
               Guid.Empty,
               "修改密码",
               logined,
               Keys.None,
               null,
               (o, e) =>
               {
                   AppFramework.Context.LoadSubForm<FormModifyPassword>(true, Size.Empty, Point.Empty);
               },
               MainFormMenuItemDisplayType.NormalItem);

            menu3.Add(
                Guid.Empty,
                "用户管理",
                Guid.Parse("5d85b7f9-2827-44ae-976d-88b263b400e7"),
                Keys.None,
                null,
                (o, e) =>
                {
                    AppFramework.Context.LoadSubForm<FormUserInfoManage>(true, Size.Empty, Point.Empty);
                },
                MainFormMenuItemDisplayType.NormalItem);

            menu3.Add(
             Guid.Empty,
             "-",
             Guid.Empty,
             Keys.None,
             null,
             null,
             MainFormMenuItemDisplayType.NormalItem);


            menu3.Add(
                Guid.Empty,
                "模型架构设置",
                Guid.Parse("3dc8775c-a3bb-422c-8162-42039126cbb2"),
                Keys.None,
                null,
                (o, e) =>
                {
                    AppFramework.Context.LoadSubForm<FormProductTypeManage>(true, Size.Empty, Point.Empty);
                },
                MainFormMenuItemDisplayType.NormalItem);

            menu3.Add(
                Guid.Empty,
                "测试结果分级",
                Guid.Parse("93d745f2-212e-4f17-a084-7b3c959e708c"),
                Keys.None,
                null,
                (o, e) =>
                {
                    AppFramework.Context.LoadSubForm<FormResultSettingManage>(true, Size.Empty, Point.Empty);
                },
                MainFormMenuItemDisplayType.NormalItem);

            menu3.Add(
               Guid.Empty,
               "测试工位站点",
               Guid.Parse("0aec6e2b-9f7f-469c-8b6c-2a9fa414a414"),
               Keys.None,
               null,
               (o, e) =>
               {
                   AppFramework.Context.LoadSubForm<FormStationInfoManage>(true, Size.Empty, Point.Empty);
               },
               MainFormMenuItemDisplayType.NormalItem);

            menu3.Add(
              Guid.Empty,
              "-",
              Guid.Empty,
              Keys.None,
              null,
              null,
              MainFormMenuItemDisplayType.NormalItem);

            menu3.Add(
               Guid.Empty,
               "产品信息管理",
               Guid.Parse("20aae8b3-b30b-4f73-83b0-6ea78391e4b7"),
               Keys.None,
               null,
               (o, e) =>
               {
                   AppFramework.Context.LoadSubForm<FormProductInfoManage>(true, Size.Empty, Point.Empty);
               },
               MainFormMenuItemDisplayType.NormalItem);


            menu3.Add(
                Guid.Empty,
                "测试规格管理",
                Guid.Parse("08d084c0-628e-474e-8951-6f0cf299f4a9"),
                Keys.None,
                null,
                (o, e) =>
                {
                    AppFramework.Context.LoadSubForm<FormSpecInfoManage>(true, Size.Empty, Point.Empty);
                },
                MainFormMenuItemDisplayType.NormalItem);


            menu3.Add(
              Guid.Empty,
              "-",
              Guid.Empty,
              Keys.None,
              null,
              null,
              MainFormMenuItemDisplayType.NormalItem);

            menu3.Add(
                Guid.Empty,
                "平台系统配置",
                Guid.Parse("7e640bf5-f939-47da-9723-1346498f0359"),
                Keys.None,
                null,
                (o, e) =>
                {
                    AppFramework.Context.LoadSubForm<PointTestSystem.FormSystemSetting>(true, Size.Empty, Point.Empty);
                },
                MainFormMenuItemDisplayType.NormalItem);

            menu3.Add(
                Guid.Empty,
                "测试仪器配置",
                Guid.Parse("06b1a807-544b-46e4-a967-04660c71c634"),
                Keys.None,
                null,
                (o, e) =>
                {
                    AppFramework.Context.LoadSubForm<PointTestSystem.FormInstrumentSetting>(true, Size.Empty, Point.Empty);
                },
                MainFormMenuItemDisplayType.NormalItem);

            #endregion

            #region 查询菜单
            var menu4 = menu.Add(
                Guid.Empty,
                "查询(&Q)",
                Guid.Empty,
                Keys.None,
                null,
                null,
                MainFormMenuItemDisplayType.NormalItem
                );

            menu4.Add(
             Guid.Empty,
             "测试结果查询",
             Guid.Empty,
             Keys.None,
             null,
             (o, e) =>
             {
                 AppFramework.Context.LoadSubForm<PointTestSystem.FormQuery>(true, Size.Empty, Point.Empty);
             },
             MainFormMenuItemDisplayType.NormalItem);


            menu4.Add(
                Guid.Empty,
                "按参数汇总",
                Guid.Empty,
                Keys.None,
                null,
                (o, e) =>
                {
                    AppFramework.Context.LoadSubForm<PointTestSystem.FormQueryByTestSystem>(true, Size.Empty, Point.Empty);
                },
                MainFormMenuItemDisplayType.NormalItem);


            menu4.Add(
               Guid.Empty,
               "-",
               Guid.Empty,
               Keys.None,
               null,
               null,
               MainFormMenuItemDisplayType.NormalItem);

            menu4.Add(
              Guid.Empty,
              "测试良率统计",
              Guid.Empty,
              Keys.None,
              null,
              (o, e) =>
              {
                  AppFramework.Context.LoadSubForm<PointTestSystem.FormQueryByYield>(true, Size.Empty, Point.Empty);
              },
              MainFormMenuItemDisplayType.NormalItem);

            menu4.Add(
               Guid.Empty,
               "人员作业统计",
               Guid.Empty,
               Keys.None,
               null,
               (o, e) =>
               {
                   AppFramework.Context.LoadSubForm<PointTestSystem.FormQueryByOperator>(true, Size.Empty, Point.Empty);
               },
               MainFormMenuItemDisplayType.NormalItem);

            //FormQueryByTestSystem
            //menu4.Add(
            //   Guid.Empty,
            //   "测试参数汇总",
            //   Guid.Empty,
            //   Keys.None,
            //   null,
            //   (o, e) =>
            //   {
            //       AppFramework.Context.LoadSubForm<PointTestSystem.FormQueryByTestSystem>(true, Size.Empty, Point.Empty);
            //   },
            //   MainFormMenuItemDisplayType.NormalItem);


            #endregion

            #region 帮助菜单
            var menu5 = menu.Add(
                Guid.Empty,
                "帮助(&H)",
                Guid.Empty,
                Keys.None,
                null,
                null,
                MainFormMenuItemDisplayType.NormalItem
                );

            /*
            menu5.Add(
                Guid.Empty,
                "帮助文档",
                Guid.Empty,
                Keys.None,
                null,
                (o, e) =>
                {
                    AppFramework.Context.LoadSubForm<FormDocument>(true, Size.Empty, Point.Empty);
                },
                MainFormMenuItemDisplayType.NormalItem);

            menu5.Add(
                 Guid.Empty,
                 "联系我们",
                 Guid.Empty,
                 Keys.None,
                 null,
                 (o, e) =>
                 {
                     AppFramework.Context.LoadSubForm<FormContactUs>(true, Size.Empty, Point.Empty);
                 },
                 MainFormMenuItemDisplayType.NormalItem);
            */

            menu5.Add(
              Guid.Empty,
              "更新历史",
              Guid.Empty,
              Keys.None,
              null,
              (o, e) =>
              {
                  AppFramework.Context.LoadSubForm<FormHistory>(true, Size.Empty, Point.Empty);
              },
              MainFormMenuItemDisplayType.NormalItem);

            if (SystemData == null || SystemData.SecretData == null || (SystemData.SecretData.ExpirationDate - DateTime.Now).TotalDays < 90D)
            {
                menu5.Add(
                 Guid.Empty,
                 "测试系统授权",
                 Guid.Empty,
                 Keys.None,
                 null,
                 (o, e) =>
                 {
                     AppFramework.Context.LoadSubForm<FormLicenseExpired>(true, Size.Empty, Point.Empty);
                 },
                 MainFormMenuItemDisplayType.NormalItem);
            }

            menu5.Add(
                 Guid.Empty,
                 "-",
                 Guid.Empty,
                 Keys.None,
                 null,
                 null,
                 MainFormMenuItemDisplayType.NormalItem);

            menu5.Add(
                 Guid.Empty,
                 "关于系统",
                 Guid.Empty,
                 Keys.None,
                 null,
                 (o, e) =>
                 {
                     new AboutBox().ShowDialog(AppFramework.Context.MainForm);
                 },
                 MainFormMenuItemDisplayType.NormalItem);

            #endregion
        }
    }
}
