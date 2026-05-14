using Incht.BusinessLogic.Controller;
using Incht.Common.Extensions;
using Incht.Data.Sql.Expressions;
using Incht.Windows;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Incht.WinForm.PointTestSystem
{
    public partial class FormQueryByYield : Form
    {
        public FormQueryByYield()
        {
            InitializeComponent();
        }
        
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            cbProductTypeID.BindingDataSource(new BindingList<KeyValuePair<Guid, string>>());
            cbStationID.BindingDataSource(new BindingList<KeyValuePair<Guid, string>>());
            cbProductID.BindingDataSource(new BindingList<KeyValuePair<Guid, string>>());

            var ds = new BindingList<KeyValuePair<int, string>>();
            ds.Add(new KeyValuePair<int, string>(0, "所有结果汇总"));
            ds.Add(new KeyValuePair<int, string>(1, "按产品汇总"));
            ds.Add(new KeyValuePair<int, string>(2, "按测试工位汇总"));
            ds.Add(new KeyValuePair<int, string>(3, "按工单汇总"));
            cbGroupType.BindingDataSource(ds);

            cbProductTypeID.SelectedValueChanged += (obj, arg) =>
            {
                LoadStationID();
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
                dsProductID.Add(new KeyValuePair<Guid, string>(Guid.Empty, "所有产品"));
                foreach (var item in result.Data)
                {
                    dsProductID.Add(item);
                }

                cbProductID.SelectedValue = Guid.Empty;
            });
        }

        private void LoadStationID()
        {
            if (!this.IsNormalState())
                return;

            var dsStationID = cbStationID.DataSource as BindingList<KeyValuePair<Guid, string>>;

            var id = Guid.Empty;
            if (cbProductTypeID.SelectedValue != null)
                id = cbProductTypeID.SelectedValue.CastTo(Guid.Empty);

            this.GetService<DataSourceController>().ExecuteAsync(c => c.GetStationDataSource(id, Guid.Empty), (result) =>
            {
                dsStationID.Clear();
                if (!result.Status)
                    return;

                dsStationID.Add(new KeyValuePair<Guid, string>(Guid.Empty, "所有规格"));
                foreach (var item in result.Data)
                {
                    dsStationID.Add(item);
                }

                cbStationID.SelectedValue = Guid.Empty;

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

                dsProductTypeID.Add(new KeyValuePair<Guid, string>(Guid.Empty, "所有类型"));
                foreach (var item in result.Data)
                {
                    dsProductTypeID.Add(item);
                }

                cbProductTypeID.SelectedValue = Guid.Empty;
                if (result.Data.Count > 0)
                {
                    LoadStationID();
                    LoadProductID();
                }
            });
        }

        private void button4_Click(object sender, EventArgs e)
        {
            var sql = new Data.Sql.SqlQuery("TestInfo")
                                     .Select("'' as ID")
                                     .LeftOuterJoin("WorkInfo", new SqlExp("TestInfo.WorkInfoID = WorkInfo.WorkInfoID"))
                                     .LeftOuterJoin("ProductInfo", new SqlExp("WorkInfo.ProductID = ProductInfo.ProductID"))
                                     .LeftOuterJoin("StationInfo", new SqlExp("WorkInfo.StationID = StationInfo.StationID"));

            var sid = cbStationID.SelectedValue == null ? Guid.Empty : cbStationID.SelectedValue.ToString().ExtendToGuid();
            var pid = cbProductID.SelectedValue == null ? Guid.Empty : cbProductID.SelectedValue.ToString().ExtendToGuid();

            if (sid != Guid.Empty)
            {
                sql.Where("WorkInfo.StationID", sid);
            }
            if (pid != Guid.Empty)
            {
                sql.Where("WorkInfo.ProductID", pid);
            }
            if (!string.IsNullOrEmpty(tbOperator.Text))
            {
                sql.Where("WorkInfo.WorkInfoOperator", tbOperator.Text);
            }
            if (!string.IsNullOrEmpty(tbWorkOrderID.Text))
            {
                sql.Where("WorkInfo.WorkOrderID", tbWorkOrderID.Text);
            }

            if (checkBox1.Checked)
            {
                sql.Where(Exp.Ge("TestInfo.StartTestDateTime", dateTimePicker1.Value.Date));
            }
            if (checkBox2.Checked)
            {
                sql.Where(Exp.Le("TestInfo.StartTestDateTime", dateTimePicker2.Value.AddDays(1).Date));
            }
            var columnNames = new string[] { "", "", "", "", "所有", "通过", "失败", "良率(%)" };
            var group = 0;
            if (cbGroupType.SelectedValue != null)
            {
                group = cbGroupType.SelectedValue.CastTo(0);

                switch (group)
                {
                    case 1: //产品
                        sql.Select("ISNULL(ProductInfo.ProductCode,'已删除') as ProductCode1")
                           .Select("'' as StationName1")
                           .Select("'' as WorkOrderID1")
                           .GroupBy("ProductInfo.ProductCode");
                        columnNames[1] = "产品";
                        break;
                    case 2: //工位
                        sql.Select("ISNULL(ProductInfo.ProductCode,'已删除') as ProductCode1")
                           .Select("ISNULL(StationInfo.StationName,'已删除') as StationName1")
                           .Select("'' as WorkOrderID1")
                           .GroupBy("ProductInfo.ProductCode")
                           .GroupBy("StationInfo.StationName");
                        columnNames[1] = "产品";
                        columnNames[2] = "工站";
                        break;
                    case 3: //工单
                        sql.Select("ISNULL(ProductInfo.ProductCode,'已删除') as ProductCode1")
                           .Select("ISNULL(StationInfo.StationName,'已删除') as StationName1")
                           .Select("ISNULL(WorkInfo.WorkOrderID,'已删除') as WorkOrderID1")
                           .GroupBy("ProductInfo.ProductCode")
                           .GroupBy("StationInfo.StationName")
                           .GroupBy("WorkInfo.WorkOrderID");
                        columnNames[1] = "产品";
                        columnNames[2] = "工站";
                        columnNames[3] = "工单";
                        break;
                    default:
                        sql.Select("'' as ProductCode1")
                          .Select("'' as StationName1")
                          .Select("'' as WorkOrderID1");
                        break;
                }
            }

            sql.Select("SUM(1) AS allQty")
                .Select("SUM(case when TestInfo.TestResult > 0 then 1 else 0 end) AS passQty")
                .Select("SUM(case when TestInfo.TestResult < 1 then 1 else 0 end) AS failQty")
                .Select("CONVERT(DECIMAL(18, 2),CONVERT(float, SUM(case when TestInfo.TestResult > 0 then 1 else 0 end)) * 100 /  SUM(1)) AS yield");
            //CONCAT(CONVERT(DECIMAL(18, 2),CONVERT(float, SUM(case when TestInfo.TestResult > 0 then 1 else 0 end)) * 100 /  SUM(1)), '%')
            pageViwer1.SetColumnName(columnNames);
            pageViwer1.BindCommand(
                        Framework.Program.GetDbManager(),
                        sql,
                        int.MaxValue,
                        1);
        }
    }
}
