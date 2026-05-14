using Incht.BusinessLogic.Controller;
using Incht.Common.Extensions;
using Incht.Data;
using Incht.Data.Sql;
using Incht.Windows;
using Incht.WinForm.Framework;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;

namespace Incht.WinForm.BindingSNSystem
{
    public partial class FormBindingSN : Form
    {
        public FormBindingSN()
        {
            InitializeComponent();

            testItem = new DataTable();
            testItem.Columns.Add("SN", Type.GetType("System.String"));
            testItem.Columns.Add("CustomerSN", Type.GetType("System.String"));
            testItem.Columns.Add("Operator", Type.GetType("System.String"));
            testItem.Columns.Add("DateTime", Type.GetType("System.String"));
            dataGridView1.DataSource = testItem;

            dataGridView1.Columns["SN"].HeaderText = "序列号";
            dataGridView1.Columns["CustomerSN"].HeaderText = "钢管号";
            dataGridView1.Columns["Operator"].HeaderText = "操作员";
            dataGridView1.Columns["DateTime"].HeaderText = "扫描时间";
        }

        private readonly DataTable testItem;
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            cbProductTypeID.ValueMember = "Key";
            cbProductTypeID.DisplayMember = "Value";
            cbProductTypeID.DataSource = new BindingList<KeyValuePair<Guid, string>>();

            cbProductID.ValueMember = "Key";
            cbProductID.DisplayMember = "Value";
            cbProductID.DataSource = new BindingList<KeyValuePair<Guid, string>>();

            cbProductTypeID.SelectedValueChanged += (obj, arg) =>
            {
                LoadProductID();
            };

            LoadProductTypeID();
        }

        private void LoadProductID()
        {
            if (!this.IsNormalState())
                return;

            var dsProductID = cbProductID.DataSource as BindingList<KeyValuePair<Guid, string>>;

            var id1 = Guid.Empty;
            if (cbProductTypeID.SelectedValue != null)
                id1 = cbProductTypeID.SelectedValue.CastTo(Guid.Empty);

            var id2 = Guid.Empty;
            this.GetService<DataSourceController>().ExecuteAsync(c => c.GetProductDataSource(id1, id2), (result) =>
            {
                dsProductID.Clear();
                if (!result.Status)
                    return;
                foreach (var item in result.Data)
                {
                    dsProductID.Add(item);
                }

            });
        }

        private void LoadProductTypeID()
        {
            if (!this.IsNormalState())
                return;

            var dsProductTypeID = cbProductTypeID.DataSource as BindingList<KeyValuePair<Guid, string>>;
            this.GetService<DataSourceController>().ExecuteAsync(c => c.GetProductTypeDataSource(Guid.Empty), (result) =>
            {
                dsProductTypeID.Clear();
                if (!result.Status)
                    return;

                foreach (var item in result.Data)
                {
                    dsProductTypeID.Add(item);
                }

                if (result.Data.Count > 0)
                {
                    LoadProductID();
                }
            });
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string str1 = this.textBox2.Text.Trim(); //作业员
            string str2 = this.textBox1.Text.ToUpper().Trim(); //产品SN
            string str3 = this.textBox3.Text.ToUpper().Trim(); //钢管号
            Guid guid = this.cbProductID.SelectedValue.CastTo<Guid>(Guid.Empty);
            if (guid == Guid.Empty)
                AppFramework.Context.ShowError("请选择一个产品");
            else if (string.IsNullOrEmpty(str1))
            {
                this.textBox2.Focus();
                this.textBox2.SelectAll();
                AppFramework.Context.ShowError("请输入操作员信息");
            }
            else if (string.IsNullOrEmpty(str2))
            {
                this.textBox1.Focus();
                this.textBox1.SelectAll();
            }
            else
            {
                IDbManager dbManager = Program.GetDbManager();
                if (string.IsNullOrEmpty(str3))
                {
                    object obj = dbManager.ExecuteScalar((ISqlInstruction)new SqlQuery("SerialNumberInfo").Select("CustomerSN").Where("SN", (object)str2).Where("ProductID", (object)guid));
                    if (obj != null)
                    {
                        if (!AppFramework.Context.ShowConfirm(str2 + "已经绑定，是否重新绑定钢管号码？"))
                        {
                            this.textBox1.Clear();
                            this.textBox3.Clear();
                            this.textBox1.Focus();
                            this.textBox1.SelectAll();
                            return;
                        }
                        this.textBox3.Text = obj.ToString();
                    }
                    this.textBox3.Focus();
                    this.textBox3.SelectAll();
                }
                else
                {
                    object obj1 = dbManager.ExecuteScalar((ISqlInstruction)new SqlQuery("SerialNumberInfo").Select("CustomerSN").Where("CustomerSN", (object)str3));
                    if (obj1 != null)
                    {
                        AppFramework.Context.ShowError(string.Format("钢管{0}已经使用，请检查。", obj1));
                        this.textBox3.Clear();
                        this.textBox3.Focus();
                        this.textBox3.SelectAll();
                    }
                    else
                    {
                        object obj2 = dbManager.ExecuteScalar((ISqlInstruction)new SqlQuery("SerialNumberInfo").Select("ItemID").Where("SN", (object)str2).Where("ProductID", (object)guid));

                        ISqlInstruction sql = obj2 != null ? (ISqlInstruction)new SqlUpdate("SerialNumberInfo").Set("CustomerSN", (object)str3).Where("ItemID", obj2) : (ISqlInstruction)new SqlInsert("SerialNumberInfo").InColumnValue("ItemID", (object)Guid.NewGuid()).InColumnValue("ProductID", (object)guid).InColumnValue("SN", (object)str2).InColumnValue("CustomerSN", (object)str3).InColumnValue("Operator", (object)str1).InColumnValue("CreateTime", (object)DateTime.Now);
                        dbManager.ExecuteNonQuery(sql);
                        DataRow row = this.testItem.NewRow();
                        row["SN"] = (object)str2;
                        row["CustomerSN"] = (object)str3;
                        row["Operator"] = (object)str1;
                        row["DateTime"] = (object)DateTime.Now;
                        this.testItem.Rows.InsertAt(row, 0);
                        this.textBox1.Clear();
                        this.textBox3.Clear();
                        this.textBox1.Focus();
                        this.textBox1.SelectAll();
                    }
                }
            }
        }
    }
}
