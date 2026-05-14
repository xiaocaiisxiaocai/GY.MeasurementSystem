using Incht.BusinessLogic;
using Incht.BusinessLogic.Controller;
using Incht.BusinessLogic.DomainModel;
using Incht.BusinessLogic.Repository;
using Incht.Common.Extensions;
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
    public partial class FormQueryByTestSystem : Form
    {
        private const int QueryBatchSize = 2000;
        private const int DefaultColumnWidth = 120;
        private const int DateTimeColumnWidth = 150;

        private class QueryContext
        {
            public string TestSn { get; set; }
            public Guid StationID { get; set; }
            public Guid ProductID { get; set; }
            public string Operator { get; set; }
            public string WorkOrderID { get; set; }
            public bool UseStartDate { get; set; }
            public DateTime StartDate { get; set; }
            public bool UseEndDate { get; set; }
            public DateTime EndDate { get; set; }
            public bool PassedOnly { get; set; }
        }

        public FormQueryByTestSystem()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            
            cbProductTypeID.ValueMember = "Key";
            cbProductTypeID.DisplayMember = "Value";
            cbProductTypeID.DataSource = new BindingList<KeyValuePair<Guid, string>>();

            cbStationID.ValueMember = "Key";
            cbStationID.DisplayMember = "Value";
            cbStationID.DataSource = new BindingList<KeyValuePair<Guid, string>>();

            cbProductID.ValueMember = "Key";
            cbProductID.DisplayMember = "Value";
            cbProductID.DataSource = new BindingList<KeyValuePair<Guid, string>>();
            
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
                //dsProductID.Add(new KeyValuePair<Guid, string>(Guid.Empty, "所有产品"));
                foreach (var item in result.Data)
                {
                    dsProductID.Add(item);
                }

                //cbProductID.SelectedValue = Guid.Empty;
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

                //dsStationID.Add(new KeyValuePair<Guid, string>(Guid.Empty, "所有规格"));
                foreach (var item in result.Data)
                {
                    dsStationID.Add(item);
                }

                //cbStationID.SelectedValue = Guid.Empty;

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

                //dsProductTypeID.Add(new KeyValuePair<Guid, string>(Guid.Empty, "所有类型"));
                foreach (var item in result.Data)
                {
                    dsProductTypeID.Add(item);
                }

                //cbProductTypeID.SelectedValue = Guid.Empty;
                if (result.Data.Count > 0)
                {
                    LoadStationID();
                    LoadProductID();
                }
            });
        }

        private void button4_Click(object sender, EventArgs e)
        {
            var queryContext = CreateQueryContext();
            var dataTable = new DataTable();
            button4.Enabled = false;
            button4.Text = "正在查询基础数据...";
            System.Threading.ThreadPool.QueueUserWorkItem((o) =>
            {
                try
                {
                    dataTable = QueryTestSystemData(queryContext);
                    AppFramework.Context.Execute(() =>
                    {
                        Display(dataTable);
                        AppFramework.Context.ShowAlert("查询完成");
                    });
                }
                catch (Exception ex)
                {
                    AppFramework.Context.Execute(() =>
                    {
                        Display(dataTable);
                        AppFramework.Context.ShowError($"查询失败:{ex.Message}");
                    });
                }
            });
        }

        private QueryContext CreateQueryContext()
        {
            return new QueryContext()
            {
                TestSn = textBox1.Text,
                StationID = cbStationID.SelectedValue == null ? Guid.Empty : cbStationID.SelectedValue.ToString().ExtendToGuid(),
                ProductID = cbProductID.SelectedValue == null ? Guid.Empty : cbProductID.SelectedValue.ToString().ExtendToGuid(),
                Operator = tbOperator.Text,
                WorkOrderID = tbWorkOrderID.Text,
                UseStartDate = checkBox1.Checked,
                StartDate = dateTimePicker1.Value.Date,
                UseEndDate = checkBox2.Checked,
                EndDate = dateTimePicker2.Value.AddDays(1).Date,
                PassedOnly = checkBox3.Checked
            };
        }

        private DataTable QueryTestSystemData(QueryContext queryContext)
        {
            var db = Framework.Program.GetDbManager();
            var repository = DbFactory.Repository<TestInfoRepository>(false);
            var dataTable = CreateQueryDataTable();
            var rowMap = new Dictionary<Guid, DataRow>();
            DateTime? lastStartTestDateTime = null;
            Guid? lastTestID = null;

            dataTable.BeginLoadData();
            try
            {
                while (true)
                {
                    var parameters = new List<object>();
                    var sql = BuildQuerySql(queryContext, parameters, lastStartTestDateTime, lastTestID);
                    var records = db.ExecuteList(sql, parameters.ToArray());
                    if (records == null || records.Count < 1)
                        break;

                    foreach (var record in records)
                    {
                        var row = dataTable.NewRow();
                        var testID = record[0].CastTo<Guid>();
                        row["TestID"] = testID;
                        row["SN"] = record[1].CastTo("");
                        row["CustomerSN1"] = record[2].CastTo("");
                        row["WorkOrderID1"] = record[3].CastTo("");
                        row["WorkInfoOperator1"] = record[4].CastTo("");
                        row["ProductCode1"] = record[5].CastTo("");
                        row["StationName1"] = record[6].CastTo("");
                        row["SeqName1"] = record[7].CastTo("");
                        row["ResultText1"] = record[8].CastTo("");
                        row["ClientName"] = record[9].CastTo("");
                        row["StartTestDateTime"] = record[10].CastTo<DateTime>();
                        row["EndTestDateTime"] = record[11].CastTo<DateTime>();
                        dataTable.Rows.Add(row);
                        rowMap[testID] = row;
                        lastStartTestDateTime = row["StartTestDateTime"].CastTo<DateTime>();
                        lastTestID = testID;
                    }

                    if (records.Count < QueryBatchSize)
                        break;
                }
            }
            finally
            {
                dataTable.EndLoadData();
            }

            if (rowMap.Count < 1)
                return dataTable;

            UpdateQueryButtonText("正在加载测试参数...");

            var testItems = repository.GetTestItems(rowMap.Keys);
            var itemColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataColumn column in dataTable.Columns)
            {
                itemColumns.Add(column.ColumnName);
            }

            foreach (var item in testItems)
            {
                var name = GetTestItemColumnName(item);
                if (itemColumns.Add(name))
                {
                    dataTable.Columns.Add(name, typeof(string));
                }
            }

            foreach (var item in testItems)
            {
                DataRow row;
                if (!rowMap.TryGetValue(item.TestID, out row))
                    continue;

                row[GetTestItemColumnName(item)] = item.ItemValue;
            }

            return dataTable;
        }

        private string GetTestItemColumnName(TestItem item)
        {
            return $"{item.ItemName} ({item.TestTemp})";
        }

        private DataTable CreateQueryDataTable()
        {
            var dataTable = new DataTable();
            dataTable.Columns.Add("TestID", typeof(Guid));
            dataTable.Columns.Add("SN", typeof(string));
            dataTable.Columns.Add("CustomerSN1", typeof(string));
            dataTable.Columns.Add("WorkOrderID1", typeof(string));
            dataTable.Columns.Add("WorkInfoOperator1", typeof(string));
            dataTable.Columns.Add("ProductCode1", typeof(string));
            dataTable.Columns.Add("StationName1", typeof(string));
            dataTable.Columns.Add("SeqName1", typeof(string));
            dataTable.Columns.Add("ResultText1", typeof(string));
            dataTable.Columns.Add("ClientName", typeof(string));
            dataTable.Columns.Add("StartTestDateTime", typeof(DateTime));
            dataTable.Columns.Add("EndTestDateTime", typeof(DateTime));
            return dataTable;
        }

        private string BuildQuerySql(QueryContext queryContext, IList<object> parameters, DateTime? lastStartTestDateTime, Guid? lastTestID)
        {
            var sql = new StringBuilder();
            sql.AppendLine($"SELECT TOP {QueryBatchSize}");
            sql.AppendLine("    TestInfo.TestID,");
            sql.AppendLine("    TestInfo.SN,");
            sql.AppendLine("    ISNULL(SerialNumberInfo.CustomerSN,'未绑定') as CustomerSN1,");
            sql.AppendLine("    ISNULL(WorkInfo.WorkOrderID,'已删除') as WorkOrderID1,");
            sql.AppendLine("    ISNULL(WorkInfo.WorkInfoOperator,'已删除') as WorkInfoOperator1,");
            sql.AppendLine("    ISNULL(ProductInfo.ProductCode,'已删除') as ProductCode1,");
            sql.AppendLine("    ISNULL(StationInfo.StationName,'已删除') as StationName1,");
            sql.AppendLine("    ISNULL(SpecInfo.SeqName,'已删除') as SeqName1,");
            sql.AppendLine("    ISNULL(ResultSetting.ResultText,'错误信息') as ResultText1,");
            sql.AppendLine("    ISNULL(WorkInfo.ClientName,'') as ClientName,");
            sql.AppendLine("    TestInfo.StartTestDateTime,");
            sql.AppendLine("    TestInfo.EndTestDateTime");
            sql.AppendLine("FROM TestInfo");
            sql.AppendLine("LEFT JOIN WorkInfo ON TestInfo.WorkInfoID = WorkInfo.WorkInfoID");
            sql.AppendLine("LEFT JOIN ProductInfo ON WorkInfo.ProductID = ProductInfo.ProductID");
            sql.AppendLine("LEFT JOIN StationInfo ON WorkInfo.StationID = StationInfo.StationID");
            sql.AppendLine("LEFT JOIN SpecInfo ON WorkInfo.SpecID = SpecInfo.SeqID");
            sql.AppendLine("LEFT JOIN ResultSetting ON ResultSetting.ResultID = TestInfo.TestResult");
            sql.AppendLine("LEFT JOIN SerialNumberInfo ON TestInfo.SN = SerialNumberInfo.SN AND WorkInfo.ProductID = SerialNumberInfo.ProductID");
            sql.Append(BuildWhereSql(queryContext, parameters));

            if (lastStartTestDateTime.HasValue && lastTestID.HasValue)
            {
                var dateIndex = parameters.Count;
                parameters.Add(lastStartTestDateTime.Value);
                var idIndex = parameters.Count;
                parameters.Add(lastTestID.Value);
                sql.AppendLine($"  AND (TestInfo.StartTestDateTime < @p{dateIndex} OR (TestInfo.StartTestDateTime = @p{dateIndex} AND TestInfo.TestID < @p{idIndex}))");
            }

            sql.AppendLine("ORDER BY TestInfo.StartTestDateTime DESC, TestInfo.TestID DESC");
            return sql.ToString();
        }

        private string BuildWhereSql(QueryContext queryContext, IList<object> parameters)
        {
            var sql = new StringBuilder();
            sql.AppendLine("WHERE 1 = 1");

            if (!string.IsNullOrEmpty(queryContext.TestSn))
            {
                var snIndex = parameters.Count;
                parameters.Add($"%{queryContext.TestSn}%");
                var customerSnIndex = parameters.Count;
                parameters.Add(queryContext.TestSn);
                sql.AppendLine($"  AND (TestInfo.SN LIKE @p{snIndex} OR SerialNumberInfo.CustomerSN = @p{customerSnIndex})");
            }

            if (queryContext.StationID != Guid.Empty)
            {
                var index = parameters.Count;
                parameters.Add(queryContext.StationID);
                sql.AppendLine($"  AND WorkInfo.StationID = @p{index}");
            }
            if (queryContext.ProductID != Guid.Empty)
            {
                var index = parameters.Count;
                parameters.Add(queryContext.ProductID);
                sql.AppendLine($"  AND WorkInfo.ProductID = @p{index}");
            }
            if (!string.IsNullOrEmpty(queryContext.Operator))
            {
                var index = parameters.Count;
                parameters.Add(queryContext.Operator);
                sql.AppendLine($"  AND WorkInfo.WorkInfoOperator = @p{index}");
            }
            if (!string.IsNullOrEmpty(queryContext.WorkOrderID))
            {
                var index = parameters.Count;
                parameters.Add(queryContext.WorkOrderID);
                sql.AppendLine($"  AND WorkInfo.WorkOrderID = @p{index}");
            }

            if (queryContext.UseStartDate)
            {
                var index = parameters.Count;
                parameters.Add(queryContext.StartDate);
                sql.AppendLine($"  AND TestInfo.StartTestDateTime >= @p{index}");
            }
            if (queryContext.UseEndDate)
            {
                var index = parameters.Count;
                parameters.Add(queryContext.EndDate);
                sql.AppendLine($"  AND TestInfo.StartTestDateTime <= @p{index}");
            }
            if (queryContext.PassedOnly)
            {
                sql.AppendLine("  AND TestInfo.TestResult > 0");
            }

            return sql.ToString();
        }

        private void UpdateQueryButtonText(string text)
        {
            AppFramework.Context.Execute(() =>
            {
                button4.Text = text;
            });
        }

        private void Display(DataTable dataTable)
        {
            if (dataTable == null)
                dataTable = new DataTable();

            dgvQuery.SuspendLayout();
            dgvQuery.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvQuery.DataSource = dataTable;

            if (dataTable.Columns.Contains("TestID"))
            {
                dgvQuery.Columns["TestID"].Visible = false;
            }
            if (dataTable.Columns.Contains("SN"))
            {
                dgvQuery.Columns["SN"].HeaderText = "序列号";
            }
            if(dataTable.Columns.Contains("CustomerSN1"))
            {
                dgvQuery.Columns["CustomerSN1"].HeaderText = "钢管号";
            }

            if (dataTable.Columns.Contains("WorkOrderID1"))
            {
                dgvQuery.Columns["WorkOrderID1"].HeaderText = "工单";
            }
            if (dataTable.Columns.Contains("WorkInfoOperator1"))
            {
                dgvQuery.Columns["WorkInfoOperator1"].HeaderText = "操作员";
            }
            if (dataTable.Columns.Contains("ProductCode1"))
            {
                dgvQuery.Columns["ProductCode1"].HeaderText = "产品";
            }
            if (dataTable.Columns.Contains("StationName1"))
            {
                dgvQuery.Columns["StationName1"].HeaderText = "规格";
            }
            if (dataTable.Columns.Contains("SeqName1"))
            {
                dgvQuery.Columns["SeqName1"].HeaderText = "序列";
            }
            if (dataTable.Columns.Contains("ResultText1"))
            {
                dgvQuery.Columns["ResultText1"].HeaderText = "结果";
            }
            if (dataTable.Columns.Contains("ClientName"))
            {
                dgvQuery.Columns["ClientName"].HeaderText = "客户端";
            }
            if (dataTable.Columns.Contains("StartTestDateTime"))
            {
                dgvQuery.Columns["StartTestDateTime"].HeaderText = "开始时间";
                dgvQuery.Columns["StartTestDateTime"].Width = DateTimeColumnWidth;
            }
            if (dataTable.Columns.Contains("EndTestDateTime"))
            {
                dgvQuery.Columns["EndTestDateTime"].HeaderText = "结束时间";
                dgvQuery.Columns["EndTestDateTime"].Width = DateTimeColumnWidth;
            }

            foreach (DataGridViewColumn column in dgvQuery.Columns)
            {
                if (!column.Visible)
                    continue;

                if (column.Width < DefaultColumnWidth)
                {
                    column.Width = DefaultColumnWidth;
                }
            }

            dgvQuery.ResumeLayout();
            button4.Enabled = true;
            button4.Text = "查询";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dgvQuery.SaveToCSV();
        }
    }
}
