using Incht.BusinessLogic.Model;
using Incht.Common.Extensions;
using Incht.Windows;
using Incht.WinForm.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace Incht.WinForm.PointTestSystem
{
    public partial class FormReferencecs : Form
    {
        internal ReferencesProcess referencesProcess;
        internal MeasurementProcess measurementProcess;
        internal bool[] enableTestChannel;
        private readonly DataTable testItem;
        private Color[] statusColor = new Color[4]
        {
      Color.Black,
      Color.LimeGreen,
      Color.Red,
      Color.DeepSkyBlue
        };

        public FormReferencecs()
        {
            this.InitializeComponent();
            this.testItem = new DataTable();
            this.testItem.Columns.Add("TestItemName", Type.GetType("System.String"));
            this.testItem.Columns.Add("TestItemValue", Type.GetType("System.String"));
            this.testItem.Columns.Add("TestItemValue2", Type.GetType("System.String"));
            this.testItem.Columns.Add("TestItemID", Type.GetType("System.Guid"));
            this.testItem.Columns.Add("TestItemStatus", Type.GetType("System.Int32"));
            this.dgvTestInfo.DataSource = (object)this.testItem;
            this.dgvTestInfo.Columns["TestItemName"].HeaderText = "项目";
            this.dgvTestInfo.Columns["TestItemValue"].HeaderText = "结果";
            this.dgvTestInfo.Columns["TestItemValue2"].HeaderText = "历史";
            this.dgvTestInfo.Columns["TestItemID"].Visible = false;
            this.dgvTestInfo.Columns["TestItemStatus"].Visible = false;
            this.dgvTestInfo.Columns["TestItemName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            this.dgvSelectInfo.Columns.Add("TestItemName", "项目");
            DataGridViewColumnCollection columns = this.dgvSelectInfo.Columns;
            DataGridViewComboBoxColumn viewComboBoxColumn = new DataGridViewComboBoxColumn();
            viewComboBoxColumn.Name = "TestItemValue";
            viewComboBoxColumn.HeaderText = "结果";
            columns.Add((DataGridViewColumn)viewComboBoxColumn);
            this.dgvSelectInfo.Columns.Add("Channel", "");
            this.dgvSelectInfo.Columns.Add("Wavelenght", "");
            this.dgvSelectInfo.Columns.Add("TestItemID", "");
            this.dgvSelectInfo.Columns["TestItemName"].ReadOnly = true;
            this.dgvSelectInfo.Columns["Channel"].Visible = false;
            this.dgvSelectInfo.Columns["Wavelenght"].Visible = false;
            this.dgvSelectInfo.Columns["TestItemID"].Visible = false;
            foreach (DataGridViewColumn column in (BaseCollection)this.dgvTestInfo.Columns)
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (this.referencesProcess == null || this.measurementProcess == null)
                return;
            this.referencesProcess.Register(this.measurementProcess.MeasurementController, this.measurementProcess.MeasurementJob, this.enableTestChannel);
            foreach (ReferenceTestItem testItem in this.referencesProcess.TestItems)
            {
                this.AddTestInfoRow(testItem.ItemID, testItem.ItemName, testItem.LastValueString);
                if (testItem.ReferenceType > 0)
                    this.dgvSelectInfo.Rows.Add((object)testItem.ItemName, (object)testItem.ValueString, (object)testItem.Channel, (object)testItem.Wavelenght, (object)testItem.ItemID);
            }
            this.LoadReferenceRecord();
            this.comboBox1.Items.AddRange((object[])this.referencesProcess.Wavelengths.Select<double, string>((System.Func<double, string>)(q => q.ToString("F3"))).ToArray<string>());
            List<KeyValuePair<int, string>> source = new List<KeyValuePair<int, string>>();
            foreach (int channel in this.referencesProcess.Channels)
                source.Add(new KeyValuePair<int, string>(channel, MeasurementController.GetPortName(channel)));
            this.comboBox2.BindingDataSource<int, string>((IList<KeyValuePair<int, string>>)source);
            if (this.comboBox1.Items.Count > 0)
                this.comboBox1.SelectedIndex = 0;
            if (this.comboBox2.Items.Count > 0)
                this.comboBox2.SelectedIndex = 0;
            this.comboBox1.Enabled = false;
            this.comboBox2.Enabled = false;
            this.referencesProcess.RegisterCallback((Form)this, new System.Action<Guid, string, string, int>(this.TestCallback), new Action<double, int>(this.SetTestInfo), new Action<string>(this.ReadingCallbck));
            this.referencesProcess.ProcessStart += new EventHandler(this.ReferencesProcess_ProcessStart);
            this.referencesProcess.ProcessStop += new EventHandler(this.ReferencesProcess_ProcessStop);
            this.btStart.Enabled = true;
        }

        private void LoadReferenceRecord()
        {
            bool flag = true;
            foreach (DataGridViewRow row in (IEnumerable)this.dgvSelectInfo.Rows)
            {
                int num1 = row.Cells["Channel"].Value.CastTo<int>(0);
                double num2 = row.Cells["Wavelenght"].Value.CastTo<double>(0.0);
                DataGridViewComboBoxCell cell = row.Cells["TestItemValue"] as DataGridViewComboBoxCell;
                if (!this.referencesProcess.ReferenceRecord.ContainsKey(num1) || !this.referencesProcess.ReferenceRecord[num1].ContainsKey(num2))
                {
                    flag = false;
                }
                else
                {
                    List<KeyValuePair<double, string>> keyValuePairList = new List<KeyValuePair<double, string>>();
                    foreach (KeyValuePair<DateTime, double> keyValuePair in this.referencesProcess.ReferenceRecord[num1][num2])
                        keyValuePairList.Add(new KeyValuePair<double, string>(keyValuePair.Value, string.Format("{0:yyyy-MM-dd HH:mm:ss}：{1:F3}", (object)keyValuePair.Key, (object)keyValuePair.Value)));
                    cell.ValueMember = "Key";
                    cell.DisplayMember = "Value";
                    cell.DataSource = (object)keyValuePairList;
                    Incht.MeasurementSystem.Framework.Calculate.TestData.PointTestItem reference = this.measurementProcess.MeasurementJob.ReferenceData.GetReference(1, num1, num2);
                    double num3 = double.MinValue;
                    if (reference != null)
                        num3 = reference.Power;
                    if (num3 != double.MinValue)
                        cell.Value = (object)num3;
                    else
                        cell.Value = (object)keyValuePairList[keyValuePairList.Count - 1].Key;
                }
            }
            this.btnSave.Enabled = flag;
        }

        private void TestCallback(Guid specItemID, string value1, string value2, int result)
        {
            AppFramework.Context.Execute((Action)(() =>
            {
                foreach (DataRow row in (InternalDataCollectionBase)this.testItem.Rows)
                {
                    if (row["TestItemID"].CastTo<Guid>() == specItemID)
                    {
                        row["TestItemValue"] = (object)value1;
                        row["TestItemValue2"] = (object)value2;
                        row["TestItemStatus"] = (object)result;
                        this.testItem.AcceptChanges();
                        break;
                    }
                }
                foreach (DataGridViewRow row in (IEnumerable)this.dgvTestInfo.Rows)
                {
                    if (row.Cells["TestItemID"].Value.ToString() == specItemID.ToString())
                        this.dgvTestInfo.CurrentCell = row.Cells["TestItemName"];
                }
            }));
        }

        private void SetTestInfo(double waveLenght, int channel)
        {
            AppFramework.Context.Execute((Action)(() =>
            {
                if (waveLenght != double.MinValue)
                    this.comboBox1.Text = waveLenght.ToString("F3");
                if (channel == int.MinValue)
                    return;
                this.comboBox2.Text = channel.ToString();
            }));
        }

        private void ReadingCallbck(string value)
        {
            AppFramework.Context.Execute((Action)(() =>
            {
                this.comboBox1.Enabled = value != "-";
                this.comboBox2.Enabled = value != "-";
                this.label21.Text = value;
            }));
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            this.referencesProcess.ProcessStart -= new EventHandler(this.ReferencesProcess_ProcessStart);
            this.referencesProcess.ProcessStop -= new EventHandler(this.ReferencesProcess_ProcessStop);
            this.referencesProcess.StopProcess();
            if (this.referencesProcess.IsRunning)
            {
                e.Cancel = true;
                this.Text = "正在停止测试...";
                this.Enabled = false;
                ThreadPool.QueueUserWorkItem((o) =>
                {
                    while (referencesProcess.IsRunning)
                    {
                    }
                    this.Invoke(new Action(() =>
                    {
                        this.Close();
                    }));
                });
            }
            base.OnClosing(e);
        }

        private void ReferencesProcess_ProcessStop(object sender, EventArgs e)
        {
            if (!this.IsNormalState())
                return;
            this.btStart.Text = "开始归零";
            this.LoadReferenceRecord();
        }

        private void ReferencesProcess_ProcessStart(object sender, EventArgs e)
        {
            if (!this.IsNormalState())
                return;
            this.btStart.Text = "停止归零";
        }

        private void AddTestInfoRow(Guid testItemID, string testItemName, string lastTest)
        {
            DataRow row = this.testItem.NewRow();
            row["TestItemID"] = (object)testItemID;
            row["TestItemName"] = (object)testItemName;
            row["TestItemValue"] = (object)"";
            row["TestItemValue2"] = (object)lastTest;
            row["TestItemStatus"] = (object)-10;
            this.testItem.Rows.Add(row);
        }

        private void dgvTestInfo_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (!(sender is DataGridView dataGridView) || e.RowIndex >= dataGridView.Rows.Count)
                return;
            try
            {
                DataGridViewRow row = dataGridView.Rows[e.RowIndex];
                int index = row.Cells["TestItemStatus"].Value.ToString().ExtendToInt();
                if (index <= -1 || index >= 4)
                    return;
                row.DefaultCellStyle.ForeColor = this.statusColor[index];
            }
            catch (Exception ex)
            {
                AppFramework.WriteLog(ex);
            }
        }

        private void btStart_Click(object sender, EventArgs e)
        {
            if (this.measurementProcess.IsRunning)
                AppFramework.Context.ShowError("必须先停止测试才可以归零");
            else if (this.referencesProcess.IsRunning)
            {
                if (!AppFramework.Context.ShowConfirm("是否停止归零，未保存数据将丢失", "停止归零"))
                    return;
                this.referencesProcess.StopProcess();
            }
            else
                this.referencesProcess.RunProcess();
        }

        private void dgvTestInfo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (this.referencesProcess.IsRunning || this.referencesProcess.MeasurementJob.ReferenceData.GetReferenceTimeOutCount(Program.SystemData.Setting.Profile.ReferencesTimeOut) < 1.0)
            {
                AppFramework.Context.ShowError("归零数据失效或则正在归零测试无法重新测试", "归零测试");
            }
            else
            {
                if (e.RowIndex < 0)
                    return;
                object value = this.dgvTestInfo.Rows[e.RowIndex].Cells["TestItemID"].Value;
                if (value == null)
                    return;
                ThreadPool.QueueUserWorkItem((WaitCallback)(o => this.referencesProcess.TestItemAgain(value.CastTo<Guid>())));
            }
        }

        private void btClose_Click(object sender, EventArgs e) => this.Close();

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) => this.setTestInfo();

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e) => this.setTestInfo();

        private void setTestInfo()
        {
            if (string.IsNullOrEmpty(this.comboBox1.Text) || this.comboBox2.SelectedValue == null)
                return;
            this.referencesProcess.SetTestInfo(this.comboBox1.Text.CastTo<double>(double.MinValue), this.comboBox2.SelectedValue.CastTo<int>(int.MinValue));
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            List<KeyValuePair<Guid, double>> list = new List<KeyValuePair<Guid, double>>();
            foreach (DataGridViewRow row in (IEnumerable)this.dgvSelectInfo.Rows)
            {
                Guid key = row.Cells["TestItemID"].Value.CastTo<Guid>(Guid.Empty);
                double num = row.Cells["TestItemValue"].Value.CastTo<double>(0.0);
                if (!(key == Guid.Empty))
                    list.Add(new KeyValuePair<Guid, double>(key, num));
            }
            if (!this.referencesProcess.SaveCustomData(list))
                return;
            AppFramework.Context.ShowAlert("保存成功");
        }
    }
}
