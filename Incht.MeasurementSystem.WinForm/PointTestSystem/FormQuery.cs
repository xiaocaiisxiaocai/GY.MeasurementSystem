// Decompiled with JetBrains decompiler
// Type: Incht.WinForm.PointTestSystem.FormQuery
// Assembly: CPIT.TestSystem, Version=1.0.0.4, Culture=neutral, PublicKeyToken=null
// MVID: 577E0EED-4FE2-40FC-94B0-1D2230C82ABB
// Assembly location: C:\Users\11867\Desktop\测试软件（更新WDL计算）6点\CPIT.TestSystem.exe

using Incht.BusinessLogic.Controller;
using Incht.Common.Extensions;
using Incht.Data.Sql;
using Incht.Data.Sql.Expressions;
using Incht.Windows;
using Incht.Windows.Controller;
using Incht.WinForm.Framework;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq.Expressions;
using System.Windows.Forms;


namespace Incht.WinForm.PointTestSystem
{
    public partial class FormQuery : Form
    {
        public FormQuery() => this.InitializeComponent();

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            this.cbProductTypeID.ValueMember = "Key";
            this.cbProductTypeID.DisplayMember = "Value";
            this.cbProductTypeID.DataSource = (object)new BindingList<KeyValuePair<Guid, string>>();
            this.cbStationID.ValueMember = "Key";
            this.cbStationID.DisplayMember = "Value";
            this.cbStationID.DataSource = (object)new BindingList<KeyValuePair<Guid, string>>();
            this.cbProductID.ValueMember = "Key";
            this.cbProductID.DisplayMember = "Value";
            this.cbProductID.DataSource = (object)new BindingList<KeyValuePair<Guid, string>>();
            this.cbProductTypeID.SelectedValueChanged += (EventHandler)((obj, arg) =>
            {
                this.LoadStationID();
                this.LoadProductID();
            });
            this.LoadProductTypeID();
        }

        private void LoadProductID()
        {
            if (!this.IsNormalState())
                return;
            BindingList<KeyValuePair<Guid, string>> dsProductID = this.cbProductID.DataSource as BindingList<KeyValuePair<Guid, string>>;
            Guid id1 = Guid.Empty;
            if (this.cbProductTypeID.SelectedValue != null)
                id1 = this.cbProductTypeID.SelectedValue.CastTo<Guid>(Guid.Empty);
            Guid id2 = Guid.Empty;
            this.GetService<DataSourceController>().ExecuteAsync<ActionResult<List<KeyValuePair<Guid, string>>>>((Expression<Func<DataSourceController, ActionResult<List<KeyValuePair<Guid, string>>>>>)(c => c.GetProductDataSource(id1, id2)), (Action<ActionResult<List<KeyValuePair<Guid, string>>>>)(result =>
            {
                dsProductID.Clear();
                if (!result.Status)
                    return;
                dsProductID.Add(new KeyValuePair<Guid, string>(Guid.Empty, "所有产品"));
                foreach (KeyValuePair<Guid, string> keyValuePair in result.Data)
                    dsProductID.Add(keyValuePair);
                this.cbProductID.SelectedValue = (object)Guid.Empty;
            }));
        }

        private void LoadStationID()
        {
            if (!this.IsNormalState())
                return;
            BindingList<KeyValuePair<Guid, string>> dsStationID = this.cbStationID.DataSource as BindingList<KeyValuePair<Guid, string>>;
            Guid id = Guid.Empty;
            if (this.cbProductTypeID.SelectedValue != null)
                id = this.cbProductTypeID.SelectedValue.CastTo<Guid>(Guid.Empty);
            this.GetService<DataSourceController>().ExecuteAsync<ActionResult<List<KeyValuePair<Guid, string>>>>((Expression<Func<DataSourceController, ActionResult<List<KeyValuePair<Guid, string>>>>>)(c => c.GetStationDataSource(id, Guid.Empty)), (Action<ActionResult<List<KeyValuePair<Guid, string>>>>)(result =>
            {
                dsStationID.Clear();
                if (!result.Status)
                    return;
                dsStationID.Add(new KeyValuePair<Guid, string>(Guid.Empty, "所有规格"));
                foreach (KeyValuePair<Guid, string> keyValuePair in result.Data)
                    dsStationID.Add(keyValuePair);
                this.cbStationID.SelectedValue = (object)Guid.Empty;
            }));
        }

        private void LoadProductTypeID()
        {
            if (!this.IsNormalState())
                return;
            BindingList<KeyValuePair<Guid, string>> dsProductTypeID = this.cbProductTypeID.DataSource as BindingList<KeyValuePair<Guid, string>>;
            this.GetService<DataSourceController>().ExecuteAsync<ActionResult<List<KeyValuePair<Guid, string>>>>((Expression<Func<DataSourceController, ActionResult<List<KeyValuePair<Guid, string>>>>>)(c => c.GetProductTypeDataSource(Guid.Empty)), (Action<ActionResult<List<KeyValuePair<Guid, string>>>>)(result =>
            {
                dsProductTypeID.Clear();
                if (!result.Status)
                    return;
                dsProductTypeID.Add(new KeyValuePair<Guid, string>(Guid.Empty, "所有类型"));
                foreach (KeyValuePair<Guid, string> keyValuePair in result.Data)
                    dsProductTypeID.Add(keyValuePair);
                this.cbProductTypeID.SelectedValue = (object)Guid.Empty;
                if (result.Data.Count <= 0)
                    return;
                this.LoadStationID();
                this.LoadProductID();
            }));
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SqlQuery sql = new SqlQuery("TestInfo")
                .Select("TestInfo.TestID")
                .Select("TestInfo.SN")
                .Select("ISNULL(SerialNumberInfo.CustomerSN,'未绑定') as CustomerSN1")
                .Select("ISNULL(WorkInfo.WorkOrderID,'已删除') as WorkOrderID1")
                .Select("ISNULL(WorkInfo.WorkInfoOperator,'已删除') as WorkInfoOperator1")
                .Select("ISNULL(ProductInfo.ProductCode,'已删除') as ProductCode1")
                .Select("ISNULL(StationInfo.StationName,'已删除') as StationName1")
                .Select("ISNULL(SpecInfo.SeqName,'已删除') as SeqName1")
                .Select("ISNULL(ResultSetting.ResultText,'错误信息') as ResultText1")
                .Select("WorkInfo.ClientName")
                .Select("TestInfo.StartTestDateTime")
                .Select("TestInfo.EndTestDateTime")
                .LeftOuterJoin("WorkInfo", (Exp)new SqlExp("TestInfo.WorkInfoID = WorkInfo.WorkInfoID"))
                .LeftOuterJoin("ProductInfo", (Exp)new SqlExp("WorkInfo.ProductID = ProductInfo.ProductID"))
                .LeftOuterJoin("StationInfo", (Exp)new SqlExp("WorkInfo.StationID = StationInfo.StationID"))
                .LeftOuterJoin("SpecInfo", (Exp)new SqlExp("WorkInfo.SpecID = SpecInfo.SeqID"))
                .LeftOuterJoin("ResultSetting", (Exp)new SqlExp("ResultSetting.ResultID = TestInfo.TestResult"))
                .LeftOuterJoin("SerialNumberInfo", (Exp)new SqlExp("TestInfo.SN = SerialNumberInfo.SN AND WorkInfo.ProductID = SerialNumberInfo.ProductID"))
                .OrderBy("TestInfo.StartTestDateTime", false);
            if (!string.IsNullOrEmpty(this.textBox1.Text))
                sql.Where(Exp.Or(Exp.Like("TestInfo.SN", string.Format("%{0}%", (object)this.textBox1.Text)), Exp.Eq("SerialNumberInfo.CustomerSN", (object)this.textBox1.Text)));
            Guid guid1 = this.cbStationID.SelectedValue == null ? Guid.Empty : this.cbStationID.SelectedValue.ToString().ExtendToGuid();
            Guid guid2 = this.cbProductID.SelectedValue == null ? Guid.Empty : this.cbProductID.SelectedValue.ToString().ExtendToGuid();
            if (guid1 != Guid.Empty)
                sql.Where("WorkInfo.StationID", (object)guid1);
            if (guid2 != Guid.Empty)
                sql.Where("WorkInfo.ProductID", (object)guid2);
            if (!string.IsNullOrEmpty(this.tbOperator.Text))
                sql.Where("WorkInfo.WorkInfoOperator", (object)this.tbOperator.Text);
            if (!string.IsNullOrEmpty(this.tbWorkOrderID.Text))
                sql.Where("WorkInfo.WorkOrderID", (object)this.tbWorkOrderID.Text);
            if (this.checkBox1.Checked)
                sql.Where(Exp.Ge("TestInfo.StartTestDateTime", (object)this.dateTimePicker1.Value.Date));
            if (this.checkBox2.Checked)
                sql.Where(Exp.Le("TestInfo.StartTestDateTime", (object)this.dateTimePicker2.Value.AddDays(1.0).Date));
            if (this.checkBox3.Checked)
                sql.Where(Exp.Gt("TestInfo.TestResult", (object)0));
            this.pageViwer1.SetColumnName("", "序列号", "钢管号", "工单", "操作员", "产品", "规格", "序列", "结果", "客户端", "开始时间", "结束时间");
            this.pageViwer1.BindCommand(Program.GetDbManager(), (ISqlInstruction)sql, 20);
        }

        private void pageViwer1_PageClick(object sender, EventArgs e)
        {
            Guid id = this.pageViwer1.GetSelectedValue<Guid>(0);
            if (id == Guid.Empty)
                return;
            AppFramework.Context.LoadSubForm<FormQueryDetail>(false, Size.Empty, Point.Empty, (EventHandler)((obj, arg) => (obj as FormQueryDetail).LoadData(id)));
        }
    }
}
