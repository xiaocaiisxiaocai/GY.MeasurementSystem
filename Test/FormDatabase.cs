using Incht.BusinessLogic;
using Incht.Windows;
using System;
using System.Windows.Forms;

namespace Test
{
    public partial class FormDatabase : Form
    {
        public FormDatabase()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            
            // 设置默认连接字符串
            tbConnectionString.Text = "Data Source=.;Initial Catalog=CPIT_FBT_Data;User ID=sa;Password=abc+123;";
        }

        private void btOK_Click(object sender, EventArgs e)
        {
            try
            {
                // 获取连接字符串
                string connectionString = tbConnectionString.Text.Trim();
                
                if (string.IsNullOrEmpty(connectionString))
                {
                    AppFramework.Context.ShowError("连接字符串不能为空", "错误");
                    return;
                }

                // 更新数据库连接
                DbFactory.Initialization(
                    DbClientType.MsSql, 
                    "System.Data.SqlClient", 
                    connectionString
                );

                AppFramework.Context.ShowAlert("设置数据库成功，需要重启软件系统生效", "保存数据库设置");
                AppFramework.Exit();
            }
            catch (Exception ex)
            {
                AppFramework.Context.ShowError($"设置数据库连接失败: {ex.Message}", "错误");
            }
        }

        /// <summary>
        /// 测试数据库连接
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                var db = Program.GetDbManager();
                if (db != null)
                {
                    AppFramework.Context.ShowAlert("数据库连接成功！");
                }
                else
                {
                    AppFramework.Context.ShowError("数据库连接失败");
                }
            }
            catch (Exception ex)
            {
                AppFramework.Context.ShowError($"数据库连接异常: {ex.Message}");
            }
        }
    }
}
