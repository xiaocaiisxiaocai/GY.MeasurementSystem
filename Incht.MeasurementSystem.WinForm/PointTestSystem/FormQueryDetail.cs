using Incht.BusinessLogic.Controller;
using Incht.BusinessLogic.Model;
using Incht.Common.Extensions;
using Incht.MeasurementSystem.Framework.BaseSettings;
using Incht.MeasurementSystem.Framework.Calculate;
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
    public partial class FormQueryDetail : Form
    {
        class PointTestItem
        {
            public double WaveLength { set; get; }

            public double Power { set; get; }

            public double IL { set; get; }

            public double Temp { set; get; }
        }

        private bool loaded = false;
        private TestInfoData testData;
        public FormQueryDetail()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            loaded = true;
        }

        public void LoadData(Guid id)
        {
            var text = this.Text;
            this.Text = "正在载入数据,请稍候...";
            this.GetService<ModifyTestInfo>().ExecuteAsync(c => c.GetTestInfo(id), (result) =>
            {
                if (!result.Status || result.Data == null)
                {
                    AppFramework.Context.ShowError(result.Message);
                    return;
                }

                testData = result.Data;
                var dsTestItems = new DataTable();
                var dsTestInfo = new DataTable();
                var dsPointSource = new DataTable();
                var dsPDLSource = new DataTable();
                var dsRLSource = new DataTable();
                var dsReferencecs = new DataTable();
                System.Threading.ThreadPool.QueueUserWorkItem((O) =>
                {
                    text = string.Format("{0}  {1}", text, testData.TestInfo.SN);

                    CreateTestInfoData(dsTestInfo);
                    CreateTestItemsData(dsTestItems);

                    CreateRefernececsData(dsReferencecs);

                    CreateSourcData("Point", dsPointSource);
                    CreateSourcData("PointPDL", dsPDLSource);
                    CreateSourcData("RL", dsRLSource);

                    while (this.IsNormalState() && !loaded)
                    {
                        System.Threading.Thread.Sleep(10);
                    }
                    if (!this.IsNormalState())
                        return;

                    this.Invoke(new MethodInvoker(delegate
                    {
                        dgvTestInfo.DataSource = dsTestInfo;
                        dgvTestInfo.Columns["ItemName"].HeaderText = "项目";
                        dgvTestInfo.Columns["ItemValue"].HeaderText = "结果";

                        dgvTestItems.DataSource = dsTestItems;
                        dgvTestItems.Columns["TestItemID"].Visible = false;
                        dgvTestItems.Columns["TestID"].Visible = false;
                        dgvTestItems.Columns["SystemID"].Visible = false;
                        dgvTestItems.Columns["ItemName"].HeaderText = "项目";
                        dgvTestItems.Columns["TestTemp"].HeaderText = "温度";
                        dgvTestItems.Columns["TestSetting"].HeaderText = "设置";
                        foreach (var resultItem in BaseSettingsManager.Get<ResultSettings>().NeedSettingResult)
                        {
                            dgvTestItems.Columns[$"TestItemCompute{resultItem.ResultID}"].HeaderText = resultItem.ResultName;
                        }
                        dgvTestItems.Columns["ItemValue"].HeaderText = "值";
                        dgvTestItems.Columns["ItemResult"].Visible = false;
                        dgvTestItems.Columns["ItemResultString"].HeaderText = "结果";
                        dgvTestItems.Columns["OrderID"].HeaderText = "排序";

                        dgvReferencecs.DataSource = dsReferencecs;
                        dgvReferencecs.Columns["Type"].HeaderText = "分类";
                        dgvReferencecs.Columns["Port"].HeaderText = "端口";
                        dgvReferencecs.Columns["WaveLength"].HeaderText = "波长";
                        dgvReferencecs.Columns["Power"].HeaderText = "功率";
                        dgvReferencecs.Columns["IL"].Visible = false;
                        dgvReferencecs.Columns["MaxPower"].Visible = false;
                        dgvReferencecs.Columns["MinPower"].Visible = false;
                        dgvReferencecs.Columns["AvgPower"].Visible = false;

                        dgvPointSource.DataSource = dsPointSource;
                        dgvPointSource.Columns["Temperature"].HeaderText = "温度";
                        dgvPointSource.Columns["Port"].HeaderText = "端口";
                        dgvPointSource.Columns["WaveLength"].HeaderText = "波长";
                        dgvPointSource.Columns["Power"].HeaderText = "功率";
                        dgvPointSource.Columns["IL"].HeaderText = "插损";
                        dgvPointSource.Columns["MaxPower"].Visible = false;
                        dgvPointSource.Columns["MinPower"].Visible = false;
                        dgvPointSource.Columns["AvgPower"].Visible = false;

                        dgvPDLSource.DataSource = dsPDLSource;
                        dgvPDLSource.Columns["Temperature"].HeaderText = "温度";
                        dgvPDLSource.Columns["Port"].HeaderText = "端口";
                        dgvPDLSource.Columns["WaveLength"].HeaderText = "波长";
                        dgvPDLSource.Columns["Power"].Visible = false;
                        dgvPDLSource.Columns["IL"].HeaderText = "插损";
                        dgvPDLSource.Columns["MaxPower"].HeaderText = "最大功率";
                        dgvPDLSource.Columns["MinPower"].HeaderText = "最小功率";
                        dgvPDLSource.Columns["AvgPower"].Visible = false;

                        dgvRLSource.DataSource = dsRLSource;
                        dgvRLSource.Columns["Temperature"].HeaderText = "温度";
                        dgvRLSource.Columns["Port"].HeaderText = "端口";
                        dgvRLSource.Columns["WaveLength"].HeaderText = "波长";
                        dgvRLSource.Columns["Power"].HeaderText = "读取功率";
                        dgvRLSource.Columns["IL"].HeaderText = "实际功率";
                        dgvRLSource.Columns["MaxPower"].Visible = false;
                        dgvRLSource.Columns["MinPower"].Visible = false;
                        dgvRLSource.Columns["AvgPower"].Visible = false;
                        this.Text = text;
                    }));
                });
            });
        }

        private void CreateRefernececsData(DataTable ds)
        {
            ds.Columns.Add("Type", Type.GetType("System.String"));
            ds.Columns.Add("Port", Type.GetType("System.String"));
            ds.Columns.Add("WaveLength", Type.GetType("System.String"));
            ds.Columns.Add("Power", Type.GetType("System.String"));
            ds.Columns.Add("IL", Type.GetType("System.String"));
            ds.Columns.Add("MaxPower", Type.GetType("System.String"));
            ds.Columns.Add("MinPower", Type.GetType("System.String"));
            ds.Columns.Add("AvgPower", Type.GetType("System.String"));
            for (int i = 0; i < testData.ReferenceData.Count; i++)
            {
                var type = "IL";
                switch (i)
                {
                    case 0:
                        type = "Swept";
                        break;
                    case 1:
                        type = "IL";
                        break;
                    case 2:
                        type = "RL";
                        break;
                }
                var data = testData.ReferenceData[i];
                foreach (var portData in data)
                {
                    var port = portData.Key;
                    foreach (var wlData in portData.Value)
                    {
                        var wl = wlData.Key;
                        var item = wlData.Value;
                        ds.Rows.Add(
                            type,
                            port,
                            wl.ToString("F3"),
                            item.Power.ToString("F3"),
                            item.IL.ToString("F3"),
                            item.MaxPower.ToString("F3"),
                            item.MinPower.ToString("F3"),
                            item.AvgPower.ToString("F3"));
                    }
                }
            }
        }

        private void CreateSourcData(string type, DataTable ds)
        {
            ds.Columns.Add("Temperature", Type.GetType("System.String"));
            ds.Columns.Add("Port", Type.GetType("System.String"));
            ds.Columns.Add("WaveLength", Type.GetType("System.String"));
            ds.Columns.Add("Power", Type.GetType("System.String"));
            ds.Columns.Add("IL", Type.GetType("System.String"));
            ds.Columns.Add("MaxPower", Type.GetType("System.String"));
            ds.Columns.Add("MinPower", Type.GetType("System.String"));
            ds.Columns.Add("AvgPower", Type.GetType("System.String"));

            var data = testData.TestSources.FirstOrDefault(q => q.SourceType == type);
            if (data == null)
                return;
            foreach (var tempData in data.SourceData)
            {
                var temp = tempData.Key;
                foreach (var portData in tempData.Value)
                {
                    var port = portData.Key;
                    foreach (var wlData in portData.Value)
                    {
                        var wl = wlData.Key;
                        var item = wlData.Value;
                        ds.Rows.Add(
                            temp,
                            port,
                            wl.ToString("F3"),
                            item.Power.ToString("F3"),
                            item.IL.ToString("F3"),
                            item.MaxPower.ToString("F3"),
                            item.MinPower.ToString("F3"),
                            item.AvgPower.ToString("F3"));
                    }
                }
            }
        }

        private void CreateTestItemsData(DataTable ds)
        {
            ds.Columns.Add("TestItemID", Type.GetType("System.String"));
            ds.Columns.Add("TestID", Type.GetType("System.String"));
            ds.Columns.Add("SystemID", Type.GetType("System.String"));
            ds.Columns.Add("ItemName", Type.GetType("System.String"));
            ds.Columns.Add("TestTemp", Type.GetType("System.String"));
            ds.Columns.Add("TestSetting", Type.GetType("System.String"));
            foreach (var resultItem in BaseSettingsManager.Get<ResultSettings>().NeedSettingResult)
            {
                ds.Columns.Add(string.Format("TestItemCompute{0}", resultItem.ResultID), Type.GetType("System.String"));
            }

            ds.Columns.Add("ItemValue", Type.GetType("System.String"));
            ds.Columns.Add("ItemResult", Type.GetType("System.String"));
            ds.Columns.Add("ItemResultString", Type.GetType("System.String"));
            ds.Columns.Add("OrderID", Type.GetType("System.String"));

            foreach (var testItem in testData.TestInfo.TestItems)
            {
                var row = ds.NewRow();
                row["TestItemID"] = testItem.TestItemID;
                row["TestID"] = testItem.TestID;
                row["SystemID"] = testItem.SystemID;
                row["ItemName"] = testItem.ItemName;
                row["TestTemp"] = testItem.TestTemp;
                row["TestSetting"] = testItem.TestInfo;
                var computeSetting = testItem.ComputeSetting.FromJsonString<Dictionary<int, BusinessLogic.Model.ComputeSettingItem>>();
                foreach (var resultItem in BaseSettingsManager.Get<ResultSettings>().NeedSettingResult)
                {
                    if (!computeSetting.ContainsKey(resultItem.ResultID))
                    {

                        row[string.Format("TestItemCompute{0}", resultItem.ResultID)] = "N/A";
                    }
                    else
                    {
                        var computeItem = computeSetting[resultItem.ResultID];
                        row[string.Format("TestItemCompute{0}", resultItem.ResultID)] = string.IsNullOrEmpty(computeItem.ComputeValue) ? "未设置" : OperatorManager.GetOperator(computeItem.ComputeSign).GetDisplayString(computeItem.ComputeValue);
                    }
                }
                row["ItemValue"] = testItem.ItemValue;
                row["ItemResult"] = testItem.ItemResult;
                row["ItemResultString"] = BaseSettingsManager.Get<ResultSettings>()[testItem.ItemResult].ResultText;
                row["OrderID"] = testItem.OrderID;
                ds.Rows.Add(row);
            }
        }

        private void CreateTestInfoData(DataTable ds)
        {
            ds.Columns.Add("ItemName", Type.GetType("System.String"));
            ds.Columns.Add("ItemValue", Type.GetType("System.String"));

            ds.Rows.Add("序列号", testData.TestInfo.SN);
            ds.Rows.Add("钢管号", testData.CustomerSN);
            ds.Rows.Add("开始测试时间", testData.TestInfo.StartTestDateTime);
            ds.Rows.Add("结束测试时间", testData.TestInfo.EndTestDateTime);
            ds.Rows.Add("产品代码", testData.ProductInfo.ProductCode);
            ds.Rows.Add("产品名称", testData.ProductInfo.ProductName);
            ds.Rows.Add("测试工站", testData.StationInfo.StationName);
            ds.Rows.Add("工单", testData.WorkInfo.WorkOrderID);
            ds.Rows.Add("作业员", testData.WorkInfo.WorkInfoOperator);
            ds.Rows.Add("测试规格", testData.SpecInfo.SeqName);
            ds.Rows.Add("测试计算机", testData.WorkInfo.ClientName);
            var result = BaseSettingsManager.Get<ResultSettings>()[testData.TestInfo.TestResult];
            ds.Rows.Add("测试结果", result == null ? testData.TestInfo.TestResult.ToString() : result.ResultText);
        }

        private void dgvTestItems_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            var dgvTestInfo = sender as DataGridView;
            if (dgvTestInfo == null || e.RowIndex >= dgvTestInfo.Rows.Count)
                return;

            try
            {
                DataGridViewRow dgrSingle = dgvTestInfo.Rows[e.RowIndex];

                var test1 = dgrSingle.Cells["ItemResult"].Value.ToString().ExtendToInt();
                if (test1 > 0)
                {
                    dgrSingle.DefaultCellStyle.ForeColor = Color.LimeGreen;
                }
                else
                {
                    dgrSingle.DefaultCellStyle.ForeColor = Color.Red;
                }
            }
            catch (Exception ex)
            {
                AppFramework.WriteLog(ex);
            }
        }

        private void btExport1_Click(object sender, EventArgs e)
        {
            dgvTestItems.SaveToCSV();
        }

        private void btExport2_Click(object sender, EventArgs e)
        {
            dgvReferencecs.SaveToCSV();
        }

        private void btExport3_Click(object sender, EventArgs e)
        {
            dgvPointSource.SaveToCSV();
        }

        private void btExport4_Click(object sender, EventArgs e)
        {
            dgvPDLSource.SaveToCSV();
        }

        private void btExport5_Click(object sender, EventArgs e)
        {
            dgvRLSource.SaveToCSV();
        }
    }
}
