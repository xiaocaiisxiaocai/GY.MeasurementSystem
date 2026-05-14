using Incht.BusinessLogic;
using Incht.BusinessLogic.Setting;
using Incht.Data;
using Incht.Windows;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Test
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            // 使用AppFramework打开主窗体
            AppFramework.OpenMainForm<Form1>(true, true, InitializeMainForm);
        }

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
        
        /// <summary>
        /// 初始化主窗体
        /// </summary>
        private static void InitializeMainForm(Form1 mainForm)
        {
            mainForm.Text = "数据库查询测试";
            
            try
            {
                // 初始化数据库连接
                DbFactory.Initialization(
                    DbClientType.MsSql, 
                    "System.Data.SqlClient", 
                    "Data Source=.;Initial Catalog=CPIT_FBT_Data;User ID=sa;Password=abc+123;"
                );
            }
            catch (Exception ex)
            {
                AppFramework.Context.ShowError($"初始化数据库连接失败: {ex.Message}");
            }
        }
    }
}
