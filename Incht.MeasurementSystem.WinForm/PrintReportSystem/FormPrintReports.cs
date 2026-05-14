using Incht.BusinessLogic.Controller;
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

namespace Incht.WinForm.PrintReportSystem
{
    public partial class FormPrintReports : Form
    {
        private readonly PrintProcess printProcess;

        private BindingList<KeyValuePair<string, string>> exdata;
        private const string expandfile = "expand.json";
        private readonly DataTable printinfo;
        public FormPrintReports()
        {
            InitializeComponent();
            printProcess = new PrintProcess();
            printProcess.ProcessStart += PrintProcess_ProcessStart;
            printProcess.ProcessStop += PrintProcess_ProcessStop;
            printProcess.RegisterCallback(
                (sn, result, msg) =>
                {
                    AppFramework.Context.Execute(() =>
                    {
                        toolStripStatusLabel1.Text = msg;
                        if (result > 0)
                        {
                            var dr = printinfo.NewRow();
                            dr["PrintSN"] = sn;
                            dr["PrintResult"] = result == 1 ? "成功" : "失败";
                            dr["PrintMessage"] = msg;
                            dr["PrintDate"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                            printinfo.Rows.InsertAt(dr, 0);
                            textBox1.Focus();
                            textBox1.SelectAll();
                        }
                    });
                },
                (msg) =>
                {
                    AppFramework.Context.Execute(() =>
                    {
                        AppFramework.Context.ShowError(msg, "打印失败");
                    });
                });
            printinfo = new DataTable();
            printinfo.Columns.Add("PrintSN", Type.GetType("System.String"));
            printinfo.Columns.Add("PrintResult", Type.GetType("System.String"));
            printinfo.Columns.Add("PrintMessage", Type.GetType("System.String"));
            printinfo.Columns.Add("PrintDate", Type.GetType("System.String"));
            dataGridView1.DataSource = printinfo;
            dataGridView1.Columns["PrintSN"].HeaderText = "序列号";
            dataGridView1.Columns["PrintResult"].HeaderText = "结果";
            dataGridView1.Columns["PrintMessage"].HeaderText = "消息";
            dataGridView1.Columns["PrintDate"].HeaderText = "时间";
            LoadExpandData();
            textBox6.Text = $"D:/printdata/{DateTime.Now.ToString("yyyyMMdd")}";
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);
            if (System.IO.File.Exists(expandfile))
                System.IO.File.Delete(expandfile);

            System.IO.File.WriteAllText(expandfile, exdata.ToJsonString());
            printProcess.Exit();
        }

        private void LoadExpandData()
        {
            if (System.IO.File.Exists(expandfile))
            {
                try
                {
                    exdata = System.IO.File.ReadAllText(expandfile).FromJsonString<BindingList<KeyValuePair<string, string>>>();
                }
                catch
                {

                }
            }
            if (exdata == null)
                exdata = new BindingList<KeyValuePair<string, string>>();

            dgvExData.DataSource = exdata;
        }

        private void PrintProcess_ProcessStop(object sender, EventArgs e)
        {
            button7.Enabled = true;
            button1.Enabled = true;
            button6.Enabled = true;
        }

        private void PrintProcess_ProcessStart(object sender, EventArgs e)
        {
            button7.Enabled = false;
            button1.Enabled = false;
            button6.Enabled = false;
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
                LoadProductID();
                LoadStationID();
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

                foreach (var item in result.Data)
                {
                    dsStationID.Add(item);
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
                    LoadStationID();
                    LoadProductID();
                }
            });
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var path = AppFramework.Context.FolderBrowser(textBox6.Text);
            if (!string.IsNullOrEmpty(path))
                textBox6.Text = path;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var sn = new[] { textBox1.Text };

            printProcess.Print(sn, checkBox2.Checked, checkBox1.Checked, checkBox3.Checked, exdata.ToDictionary(k => k.Key, v => v.Value));
        }

        private void button6_Click(object sender, EventArgs e)
        {
            AppFramework.Context.LoadSubForm<FormBatchPrint>(true, Size.Empty, Point.Empty, (o, arg) =>
            {
                var form = o as FormBatchPrint;
                form.RegisterCallback((sn =>
                {
                    printProcess.Print(sn, checkBox2.Checked, checkBox1.Checked, checkBox3.Checked, exdata.ToDictionary(k => k.Key, v => v.Value));
                }));
            });
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AppFramework.Context.OpenSubForm(new FormExpandDataModify() { Exdata = exdata }, false);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dgvExData.SelectedRows.Count < 1)
                return;
            var key = dgvExData.SelectedRows[0].Cells[0].Value.ToString();
            var value = dgvExData.SelectedRows[0].Cells[1].Value.ToString();

            AppFramework.Context.OpenSubForm(new FormExpandDataModify() { Exdata = exdata, Key = key, Value = value }, false);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (dgvExData.SelectedRows.Count < 1)
                return;

            var key = dgvExData.SelectedRows[0].Cells[0].Value.ToString();
            if (!AppFramework.Context.ShowConfirm($"是否删除选择的打印扩展字段 {key}?"))
                return;

            exdata.Remove(exdata.FirstOrDefault(q => q.Key == key));
            exdata.ResetBindings();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (printProcess.IsRunning)
            {
                AppFramework.Context.ShowError("等待打印完成后才可以停止作业", "停止作业失败");
                return;
            }
            if (panel4.Visible)
            {
                printProcess.Close();

                button7.Text = "开始作业";
                panel4.Visible = false;
                panel3.Enabled = true;
                panel5.Enabled = true;
            }
            else
            {
                if (cbProductID.SelectedValue == null)
                {
                    AppFramework.Context.ShowError("请选择一个打印产品", "打印失败");
                    return;
                }
                if (cbStationID.SelectedValue == null)
                {
                    AppFramework.Context.ShowError("请选择一个打印工站", "打印失败");
                    return;
                }
                var productID = cbProductID.SelectedValue.CastTo(Guid.Empty);
                var stationID = cbStationID.SelectedValue.CastTo(Guid.Empty);
                if (!printProcess.Setting(productID, stationID, textBox5.Text, textBox2.Text, textBox6.Text))
                    return;


                button7.Text = "停止作业";

                panel4.Visible = true;
                panel3.Enabled = false;
                panel5.Enabled = false;

                textBox1.Focus();
                textBox1.SelectAll();
            }
        }
    }
}
