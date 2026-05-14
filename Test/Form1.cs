using Incht.Windows;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Test
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Text = "数据库连接测试";
        }

        /// <summary>
        /// 打开查询窗体
        /// </summary>
        private void 查询数据ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                // 打开查询窗体
                AppFramework.Context.LoadSubForm<FormQueryByTestSystem>(true, Size.Empty, Point.Empty);
            }
            catch (Exception ex)
            {
                AppFramework.Context.ShowError($"打开查询窗体异常: {ex.Message}");
            }
        }

        /// <summary>
        /// 打开数据库设置窗体
        /// </summary>
        private void 数据库连接ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 使用AppFramework打开窗体
            AppFramework.Context.LoadSubForm<FormDatabase>(true, Size.Empty, Point.Empty);
        }
    }
}
