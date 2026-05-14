using Incht.Data.Sql;
using Incht.Data.Sql.Expressions;
using Incht.Windows;
using Incht.WinForm.Framework;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Incht.WinForm.BindingSNSystem
{
    /// <summary>
    /// SN绑定管理
    /// </summary>
    public partial class FormSerialNumberManage : Form
    {
        public FormSerialNumberManage()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            NotificationCenter.Instance.AddNotification(pvDataGrid, pvDataGrid.ReloadData_EventHandler);
            BindingButton();
        }

        /// <summary>
        /// 绑定按钮
        /// </summary>
        private void BindingButton()
        {
            this.pvDataGrid.BindingButtonManySelectedAction<Guid>(this.btDelete, 0, (Action<List<Guid>>)(data =>
            {
                if (!AppFramework.Context.ShowConfirm("是否解绑选中的 客户SN号码 ，这个操作不可恢复"))
                    return;
                List<ISqlInstruction> batch = new List<ISqlInstruction>();
                foreach (Guid guid in data)
                    batch.Add((ISqlInstruction)new SqlDelete("SerialNumberInfo").Where("ItemID", (object)guid));
                if (batch.Count < 1)
                    return;
                if (Program.GetDbManager().ExecuteBatch((IEnumerable<ISqlInstruction>)batch) < 1)
                {
                    AppFramework.Context.ShowError("解绑过程出现异常");
                }
                else
                {
                    AppFramework.Context.ShowAlert("解绑成功！");
                    NotificationCenter.Instance.PostNotification((Control)this.pvDataGrid);
                }
            }));
        }

        private void btQuery_Click(object sender, EventArgs e)
        {
            SqlQuery sql = new SqlQuery("SerialNumberInfo").Select("SerialNumberInfo.ItemID, SerialNumberInfo.SN, SerialNumberInfo.CustomerSN, SerialNumberInfo.Operator, SerialNumberInfo.CreateTime, ProductInfo.ProductCode").LeftOuterJoin("ProductInfo", (Exp)new SqlExp("SerialNumberInfo.ProductID = ProductInfo.ProductID"));
            if (!string.IsNullOrEmpty(this.tbSN.Text))
                sql.Where(Exp.Like("SerialNumberInfo.SN", this.tbSN.Text));
            if (!string.IsNullOrEmpty(this.tbCSN.Text))
                sql.Where(Exp.Like("SerialNumberInfo.CustomerSN", this.tbCSN.Text));
            this.pvDataGrid.SetColumnName("", "SN号", "出货SN号", "操作者", "创建时间", "产品代码");
            this.pvDataGrid.BindCommand(Program.GetDbManager(), (ISqlInstruction)sql, 20, 1);
        }
    }
}
