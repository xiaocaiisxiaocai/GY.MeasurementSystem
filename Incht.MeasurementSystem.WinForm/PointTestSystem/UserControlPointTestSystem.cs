using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Incht.MeasurementSystem.Framework.BaseSettings;
using Incht.MeasurementSystem.Framework.Calculate;
using Incht.BusinessLogic.Model;
using Incht.Common.Extensions;
using Incht.Windows;

namespace Incht.WinForm.PointTestSystem
{
    public partial class UserControlPointTestSystem : UserControl
    {
        /// <summary>
        /// 结果信息
        /// </summary>
        private class ResultInfo
        {
            /// <summary>
            /// 结果显示格
            /// </summary>
            public DataGridViewCell ResultViewCell { set; get; }
            /// <summary>
            /// 测试信息数据行
            /// </summary>
            public DataRow TestInfoDataRow { set; get; }

        }


        private DateTime startTime;
        private readonly DataTable testItem;
        private Action<double, int, string> setReadingInfoCallback;
        private readonly Dictionary<string, DataGridView> dgvResults;
        private readonly Dictionary<Guid, ResultInfo> testReslut;

        public UserControlPointTestSystem()
        {
            InitializeComponent();

            testReslut = new Dictionary<Guid, ResultInfo>();
            dgvResults = new Dictionary<string, DataGridView>();

            startTime = DateTime.MinValue;
            testItem = new DataTable();

            testItem.Columns.Add("TestItemName", Type.GetType("System.String"));
            testItem.Columns.Add("TestItemPortSetting", Type.GetType("System.String"));
            testItem.Columns.Add("TestItemTemp", Type.GetType("System.String"));
            foreach (var resultItem in BaseSettingsManager.Get<ResultSettings>().NeedSettingResult)
            {
                testItem.Columns.Add(string.Format("TestItemCompute{0}", resultItem.ResultID), Type.GetType("System.String"));
            }
            testItem.Columns.Add("TestItemValue", Type.GetType("System.String"));
            testItem.Columns.Add("TestItemLastValue", Type.GetType("System.String"));
            testItem.Columns.Add("TestItemMaxValue", Type.GetType("System.String"));
            testItem.Columns.Add("TestItemMinValue", Type.GetType("System.String"));
            testItem.Columns.Add("TestItemID", Type.GetType("System.Guid"));
            testItem.Columns.Add("TestItemStatus", Type.GetType("System.Int32"));

            //DGV栏位设置
            dgvInfo.DataSource = testItem;
            dgvInfo.Columns["TestItemName"].HeaderText = "项目";
            dgvInfo.Columns["TestItemName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dgvInfo.Columns["TestItemPortSetting"].HeaderText = "端口";
            dgvInfo.Columns["TestItemTemp"].HeaderText = "温度";
            foreach (var resultItem in BaseSettingsManager.Get<ResultSettings>().NeedSettingResult)
            {
                dgvInfo.Columns[string.Format("TestItemCompute{0}", resultItem.ResultID)].HeaderText = resultItem.ResultName;
                dgvInfo.Columns[string.Format("TestItemCompute{0}", resultItem.ResultID)].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
            dgvInfo.Columns["TestItemValue"].HeaderText = "结果";
#if (DEBUG1234)
            dgvInfo.Columns["TestItemMaxValue"].HeaderText = "历史最大";
            dgvInfo.Columns["TestItemMinValue"].HeaderText = "历史最小";
#endif
            dgvInfo.Columns["TestItemMaxValue"].Visible = false;
            dgvInfo.Columns["TestItemMinValue"].Visible = false;
            dgvInfo.Columns["TestItemLastValue"].Visible = false;
            dgvInfo.Columns["TestItemID"].Visible = false;
            dgvInfo.Columns["TestItemStatus"].Visible = false;

            foreach (DataGridViewColumn column in dgvInfo.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            cbWavelength.Enabled = false;
            cbChannel.Enabled = false;
            cbUnit.Items.AddRange(new[] { "dBm", "dB" });
            cbUnit.Enabled = false;

        }

        public void Register(Action<double, int, string> callback)
        {
            setReadingInfoCallback = callback;
        }


        public void SetStart(DateTime time)
        {
            tbSN.Enabled = false;
            startTime = time;
            lbStartTime.Text = startTime.ToString("HH:mm:ss");
        }

        public void SetStop()
        {
            tbSN.Enabled = true;
            startTime = DateTime.MinValue;
            SetFocus();
        }

        public void UpdateTestTime()
        {
            if (startTime == DateTime.MinValue)
                return;
            lbElapsedTime.Text = $"{(DateTime.Now - startTime).TotalSeconds:F0}s";
        }

        public string SerialNumber
        {
            set
            {
                tbSN.Text = value;
            }
            get
            {
                return tbSN.Text;
            }
        }

        public bool EnableChannel
        {
            set
            {
                cbEnabledTest.Checked = value;
            }
            get
            {
                return cbEnabledTest.Checked;
            }
        }

        public void SetFocus()
        {
            tbSN.SelectAll();
            tbSN.Focus();
        }

        public void SetMessage(int type, string message, int value)
        {
            userControlWorkTestTip.SetMessage(type, message, value);
        }

        public void SetSetting(string[] temps, List<double> wls, List<int> chs)
        {
            for (int i = 0; i < temps.Length; i++)
            {
                var temp = temps[i];

                if (string.IsNullOrEmpty(temp))
                    continue;

                var text = $"{temp}℃";
                var tagPage = new TabPage()
                {
                    Name = Guid.NewGuid().ToString(),
                    Text = text
                };

                var dgvResult = new DataGridViewEx();
                dgvResults[temp] = dgvResult;
                dgvResult.AllowUserToAddRows = false;
                dgvResult.AllowUserToDeleteRows = false;
                dgvResult.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvResult.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                var dataGridViewCellStyle = new DataGridViewCellStyle();
                dataGridViewCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dataGridViewCellStyle.BackColor = SystemColors.Window;
                dataGridViewCellStyle.Font = new Font("微软雅黑", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(134)));
                dataGridViewCellStyle.ForeColor = SystemColors.ControlText;
                dataGridViewCellStyle.SelectionBackColor = SystemColors.Highlight;
                dataGridViewCellStyle.SelectionForeColor = SystemColors.HighlightText;
                dataGridViewCellStyle.WrapMode = DataGridViewTriState.False;
                dgvResult.DefaultCellStyle = dataGridViewCellStyle;
                dgvResult.Location = new Point(322, 14);
                dgvResult.Name = Guid.NewGuid().ToString();
                dgvResult.ReadOnly = true;
                dgvResult.RowHeadersWidth = 21;
                dgvResult.RowTemplate.Height = 27;
                dgvResult.SelectionMode = DataGridViewSelectionMode.CellSelect;
                dgvResult.Size = new Size(586, 161);
                dgvResult.Dock = DockStyle.Fill;
                tagPage.Controls.Add(dgvResult);

                dgvResult.Columns.Add("Wavelength", "波长");
                dgvResult.Columns.Add("Port", "Port");
                dgvResult.Columns.Add("PortName", "端口");
                dgvResult.Columns[1].Visible = false;
                dgvResult.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
                dgvResult.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
                dgvResult.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;

                var multPort = chs.Any(q => TestPortSetting.Get(q).DataID > 0);
                foreach (var wl in wls)
                {
                    foreach (var ch in chs)
                    {
                        var setting = TestPortSetting.Get(ch);
                        var port = setting.ChannelID;
                        if (port < 1)
                            continue;

                        var name = $"Ch{port}";
                        if (multPort)
                            name = $"{setting.DataID + 1}-{setting.ChannelID}";

                        dgvResult.Rows.Add(wl.ToString("F3"), ch, name);
                    }
                    if (multPort)
                    {
                        dgvResult.Rows.Add(wl.ToString("F3"), 0, "1均一性");
                        dgvResult.Rows.Add(wl.ToString("F3"), 1000000, "2均一性");
                    }
                    else
                        dgvResult.Rows.Add(wl.ToString("F3"), 0, "均一性");
                }
                dgvResult.MergeColumnNames.Add("Wavelength");
                tabControl3.TabPages.Add(tagPage);
            }

            cbWavelength.Items.AddRange(wls.Select(q => q.ToString("F3")).ToArray());
            var source = new List<KeyValuePair<int, string>>();
            foreach (var channel in chs)
            {
                source.Add(new KeyValuePair<int, string>(channel, MeasurementController.GetPortName(channel)));
            }

            cbChannel.BindingDataSource(source);

            if (cbWavelength.Items.Count > 0)
                cbWavelength.SelectedIndex = 0;
            if (cbChannel.Items.Count > 0)
                cbChannel.SelectedIndex = 0;

            cbUnit.Text = "dBm";
        }


        public void AddTestInfoRow(WorkInfoSpecItem specItem)
        {
            var row = testItem.NewRow();
            row["TestItemID"] = specItem.SpecItemID;
            row["TestItemName"] = specItem.ItemName;

            foreach (var resultItem in BaseSettingsManager.Get<ResultSettings>().NeedSettingResult)
            {
                if (!specItem.ComputeSetting.ContainsKey(resultItem.ResultID))
                {
                    row[string.Format("TestItemCompute{0}", resultItem.ResultID)] = "N/A";
                }
                else
                {
                    var computeItem = specItem.ComputeSetting[resultItem.ResultID];
                    row[string.Format("TestItemCompute{0}", resultItem.ResultID)] = string.IsNullOrEmpty(computeItem.ComputeValue) ? "未设置" : OperatorManager.GetOperator(computeItem.ComputeSign).GetDisplayString(computeItem.ComputeValue);
                }
            }
            row["TestItemPortSetting"] = MeasurementController.GetPortName(specItem.PortSetting);
            if (string.IsNullOrEmpty("specItem.TestTemp") || !specItem.TestTemp.IsNumeric())
                row["TestItemTemp"] = "";
            else
                row["TestItemTemp"] = $"{specItem.TestTemp}℃";
            row["TestItemValue"] = "";
            row["TestItemMaxValue"] = "";
            row["TestItemMinValue"] = "";
            row["TestItemLastValue"] = "-999";
            row["TestItemStatus"] = -10;
            testItem.Rows.Add(row);

            var resultInfo = new ResultInfo()
            {
                TestInfoDataRow = row
            };

            testReslut[specItem.SpecItemID] = resultInfo;

            var dgvResult = default(DataGridView);
            if (!dgvResults.TryGetValue(specItem.TestTemp, out dgvResult))
                return;
            if (!specItem.TestSetting.IsDouble())
                return;

            var wl = specItem.TestSetting.CastTo(1550D);
            var names = specItem.ItemName.Split(":");
            var name = names.Length > 1 ? names[1] : names[0];
            names = name.Split("@");
            name = names[0];

            var setting = TestPortSetting.Get(specItem.PortSetting);
            if (setting.ChannelID < 1 && name == "UL")
                name = "IL";

            if (!dgvResult.Columns.Contains(name))
            {
                dgvResult.Columns.Add(name, name);
                dgvResult.Columns[name].SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            foreach (DataGridViewRow dataRow in dgvResult.Rows)
            {
                if (dataRow.Cells["Wavelength"].Value.ToString() == wl.ToString("F3") &&
                    dataRow.Cells["Port"].Value.ToString() == specItem.PortSetting.ToString())
                {
                    resultInfo.ResultViewCell = dataRow.Cells[name];
                }
            }

        }

        public void SetTestInfo(DateTime date, int port, string type, Guid testID, string value1, string value2, int result)
        {
            var resultInfo = default(ResultInfo);
            if (!testReslut.TryGetValue(testID, out resultInfo))
                return;

            var rangeIL = double.MinValue;
            if (resultInfo.TestInfoDataRow != null)
            {
                var row = resultInfo.TestInfoDataRow;

                row["TestItemValue"] = value1;
                row["TestItemStatus"] = result;

                if (value1.IsDouble())
                {
                    var testValue = value1.CastTo(double.MinValue);

                    if (testValue != double.MinValue)
                    {
                        var lastValue = row["TestItemLastValue"].CastTo(0D);
                        rangeIL = testValue;
                        var max = row["TestItemMaxValue"].ToString() != "" ? row["TestItemMaxValue"].CastTo(rangeIL) : rangeIL;
                        var min = row["TestItemMinValue"].ToString() != "" ? row["TestItemMinValue"].CastTo(rangeIL) : rangeIL;
                        max = Math.Max(max, rangeIL);
                        min = Math.Min(min, rangeIL);
                        row["TestItemMaxValue"] = max.ToString("f3");
                        row["TestItemMinValue"] = min.ToString("f3");
                    }
                }
                //testItem.AcceptChanges();
            }

            if (resultInfo.ResultViewCell != null)
            {
                var tab = resultInfo.ResultViewCell.DataGridView.Parent as TabPage;
                if (tab != null)
                    tabControl3.SelectedTab = tab;

                if (result > 0 && result < 3)
                {
                    var cell = resultInfo.ResultViewCell;
                    cell.Value = value1;
                    cell.Style.ForeColor = statusColor[result];
                }
            }

            /*
            //选中当前行
            foreach (DataGridViewRow dgvRow in dgvInfo.Rows)
            {
                if (dgvRow.Cells["TestItemID"].Value.ToString() == testID.ToString())
                {
                    dgvInfo.CurrentCell = dgvRow.Cells["TestItemName"];
                    break;
                }
            }
            */

        }

        public void ClearRowData()
        {
            for (int i = 0; i < testItem.Rows.Count; i++)
            {
                var row = testItem.Rows[i];

                row["TestItemValue"] = "";
                row["TestItemMaxValue"] = "";
                row["TestItemMinValue"] = "";
                row["TestItemLastValue"] = "-999";
                row["TestItemStatus"] = -10;
            }
            testItem.AcceptChanges();

        }


        public void SetReadingInfo(double wl, int ch, string unit)
        {
            if (wl != double.MinValue)
                cbWavelength.Text = wl.ToString("F3");

            if (ch != int.MinValue)
                cbChannel.SelectedValue = ch;

            if (!string.IsNullOrEmpty(unit))
                cbUnit.Text = unit;
        }

        public void SetReadingData(string value, string max, string min)
        {
            if (value == "-")
            {
                cbWavelength.Enabled = false;
                cbChannel.Enabled = false;
                cbUnit.Enabled = false;
                lbPower.Text = "";
            }
            else
            {
                cbWavelength.Enabled = true;
                cbChannel.Enabled = true;
                cbUnit.Enabled = true;
                lbPower.Text = value;
            }
            label2.Text = max != "-" ? $"Max:\r\n{max}" : "";
            label4.Text = min != "-" ? $"Min:\r\n{min}" : "";
        }

        private Color[] statusColor = { Color.Black, Color.LimeGreen, Color.Red, Color.DeepSkyBlue };
        private void dgvInfo_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex % 2 != 0)
            {
                dgvInfo.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.WhiteSmoke;
            }

            if (e.RowIndex >= dgvInfo.Rows.Count)
                return;

            try
            {
                DataGridViewRow dgrSingle = dgvInfo.Rows[e.RowIndex];

                var test1 = dgrSingle.Cells["TestItemStatus"].Value.ToString().ExtendToInt();
                if (test1 > -1 && test1 < 4)
                {
                    dgrSingle.DefaultCellStyle.ForeColor = statusColor[test1];
                }
            }
            catch (Exception ex)
            {
                AppFramework.WriteLog(ex);
            }
        }

        private void cbWavelength_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetWaveLengthAndPort();
        }

        private void cbChannel_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetWaveLengthAndPort();
        }

        private void cbUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetWaveLengthAndPort();
        }

        private void SetWaveLengthAndPort()
        {
            if (string.IsNullOrEmpty(cbWavelength.Text) || cbChannel.SelectedValue == null || string.IsNullOrEmpty(cbUnit.Text))
                return;

            var wl = cbWavelength.Text.CastTo(double.MinValue);
            var ch = cbChannel.SelectedValue.CastTo(int.MinValue);
            var unit = cbUnit.Text;

            setReadingInfoCallback?.Invoke(wl, ch, unit);
        }

    }
}
