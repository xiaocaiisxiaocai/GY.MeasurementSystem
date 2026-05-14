using Incht.BusinessLogic.Controller;
using Incht.BusinessLogic.DomainModel;
using Incht.BusinessLogic.Model;
using Incht.BusinessLogic.ViewModel;
using Incht.Common.Extensions;
using Incht.MeasurementSystem.Framework.BaseSettings;
using Incht.MeasurementSystem.Framework.Calculate;
using Incht.Windows;
using Incht.Windows.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Incht.WinForm.MeasurementSystem
{
    public partial class FormSpecInfoModify : Form
    {
        private ViewModel<SpecInfoModifyModel> vm;
        private Action callback;
        private List<SpecItem> specItems;
        private Guid classID;
        private DataTable dtSpecItem;

        public FormSpecInfoModify()
        {
            InitializeComponent();
            vm = ViewModel<SpecInfoModifyModel>.Create();
        }


        public void LoadData(bool copyData, Guid pSeqID, Guid pParentID, Action cback = null)
        {
            callback = cback;
            if (copyData)
                CopyData(pSeqID);
            else
                GetData(pSeqID);
        }

        private void CopyData(Guid pSeqID)
        {
            this.GetService<ModifySpecInfo>().ExecuteAsync(
                c => c.GetData(pSeqID, true),
                (result) =>
                {
                    if (!result.Status)
                    {
                        AppFramework.Context.ShowError(result.Message);
                        this.Close();
                        return;
                    }

                    var data = result.Data;
                    LoadInterface(Guid.Empty, data);
                });
        }

        private void GetData(Guid pSeqID)
        {
            this.GetService<ModifySpecInfo>().ExecuteAsync(
                c => c.GetData(pSeqID, false),
                (result) =>
                {
                    if (!result.Status)
                    {
                        AppFramework.Context.ShowError(result.Message);
                        this.Close();
                        return;
                    }

                    var data = result.Data;
                    LoadInterface(pSeqID, data);
                });
        }

        private void LoadInterface(Guid pSeqID, SpecInfo data)
        {
            //设置窗体标题
            if (pSeqID == Guid.Empty)
            {
                this.Text = $"添加{ModifySpecInfo.ItemName}";
                data.TempSetting = "25,,";
                data.CenterWavelenghs = "1526,1550,1566";
                data.WavelenghStart = 1260D;
                data.WavelenghEnd = 1350D;
                data.WavelenghStep = 0.1D;
                specItems = data.SpecItems;
            }
            else
            {
                this.Text = $"修改{ModifySpecInfo.ItemName} - {data.SeqName}";
                comboBox3.Enabled = false;
                comboBox1.Enabled = false;
                comboBox2.Enabled = false;
                specItems = data.SpecItems;
            }

            dtSpecItem = new DataTable();
            dtSpecItem.Columns.Add("TestItemID", Type.GetType("System.String"));
            dtSpecItem.Columns.Add("TestItemName", Type.GetType("System.String"));
            dtSpecItem.Columns.Add("TestItemTemp", Type.GetType("System.String"));
            dtSpecItem.Columns.Add("TestItemPort", Type.GetType("System.String"));
            dtSpecItem.Columns.Add("TestItemInfo", Type.GetType("System.String"));
            foreach (var resultItem in BaseSettingsManager.Get<ResultSettings>().NeedSettingResult)
            {
                dtSpecItem.Columns.Add(string.Format("TestItemCompute{0}", resultItem.ResultID), Type.GetType("System.String"));
            }

            dtSpecItem.Columns.Add("TestItemOrder", Type.GetType("System.String"));

            dgvSeq.DataSource = dtSpecItem;

            dgvSeq.Columns["TestItemID"].Visible = false;
            dgvSeq.Columns["TestItemName"].HeaderText = "测试项目";
            dgvSeq.Columns["TestItemTemp"].HeaderText = "测试温度";
            dgvSeq.Columns["TestItemPort"].HeaderText = "测试端口";
            dgvSeq.Columns["TestItemInfo"].HeaderText = "测试设置";
            foreach (var resultItem in BaseSettingsManager.Get<ResultSettings>().NeedSettingResult)
            {
                dgvSeq.Columns[string.Format("TestItemCompute{0}", resultItem.ResultID)].HeaderText = resultItem.ResultName;
            }

            dgvSeq.Columns["TestItemOrder"].HeaderText = "排序";

            vm.Model.SeqID = data.SeqID;
            vm.Model.SeqName = data.SeqName;
            vm.Model.ProductID = data.ProductID;
            vm.Model.StationID = data.StationID;
            vm.Model.CenterWavelenghs = data.CenterWavelenghs;
            vm.Model.WavelenghStart = data.WavelenghStart;
            vm.Model.WavelenghEnd = data.WavelenghEnd;
            vm.Model.WavelenghStep = data.WavelenghStep;
            vm.Model.TempSetting = data.TempSetting;
            vm.Model.SeqData = data.SeqData;
            vm.Model.CreateTime = data.CreateTime;
            vm.Model.UpdateTime = data.UpdateTime;
            vm.Model.SeqVersion = data.SeqVersion;
            vm.Model.SeqStatus = data.SeqStatus;
            if (pSeqID == Guid.Empty)
            {
                vm.Model.TempSetting = "25,,";
            }
            userControlTempSettting1.SetSetting(0, "常温", "低温", "高温");
            userControlTempSettting1.SetValue(vm.Model.TempSetting);


            vm.LabelFor(label6, m => m.CenterWavelenghs);
            vm.EditorFor(textBox3, m => m.CenterWavelenghs, c => c.Text);

            vm.LabelFor(label5, m => m.WavelenghStart);
            vm.EditorFor(numericUpDown1, m => m.WavelenghStart, c => c.Value);
            vm.LabelFor(label7, m => m.WavelenghEnd);
            vm.EditorFor(numericUpDown2, m => m.WavelenghEnd, c => c.Value);
            vm.LabelFor(label8, m => m.WavelenghStep);
            vm.EditorFor(numericUpDown3, m => m.WavelenghStep, c => c.Value);

            LoadSpecItems();

            if (!Framework.Program.SystemData.Setting.Profile.EnabledAudit)
                vm.Model.SeqStatus = 1;
            else
                vm.Model.SeqStatus = 0;

            label4.Text = "产品类型";

            var ds2 = new BindingList<KeyValuePair<Guid, string>>();
            var ds3 = new BindingList<ProductInfo>();

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.BindingDataSource(ds2);

            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.BindingDataSource(ds3, "ProductID", "ProductCode");

            vm.LabelFor(label1, m => m.SeqName);
            vm.EditorFor(textBox1, m => m.SeqName, c => c.Text);

            vm.LabelFor(label2, m => m.StationID);
            vm.EditorFor(comboBox1, m => m.StationID, c => c.SelectedValue);

            vm.LabelFor(label3, m => m.ProductID);
            vm.EditorFor(comboBox2, m => m.ProductID, c => c.SelectedValue);

            vm.LabelFor(label3, m => m.ProductID);
            vm.EditorFor(comboBox2, m => m.ProductID, c => c.SelectedValue);

            if (pSeqID == Guid.Empty)
            {
                comboBox3.SelectedValueChanged += (s, e) =>
                {
                    var typeID = Guid.Empty;
                    if (comboBox3.SelectedValue != null)
                        typeID = comboBox3.SelectedValue.CastTo(Guid.Empty);

                    LoadProudctInfo(typeID, Guid.Empty, Guid.Empty);
                    LoadStation(typeID, Guid.Empty, Guid.Empty);
                };

                comboBox2.SelectedValueChanged += (s, e) =>
                {
                    var productInfo = default(ProductInfo);
                    if (comboBox2.SelectedItem != null)
                        productInfo = comboBox2.SelectedItem as ProductInfo;

                    if (productInfo == null)
                    {
                        textBox2.Text = "";
                        return;
                    }

                    textBox2.Text = productInfo.ProductName;
                    classID = productInfo.ProductClassID;
                };

            }

            LoadProductType(pSeqID, data.StationID, data.ProductID);
        }

        private void LoadProductType(Guid pSeqID, Guid stationID, Guid productID)
        {
            this.GetService<DataSourceController>().ExecuteAsync(c => c.GetProductTypeDataSourceByProductID(pSeqID == Guid.Empty ? Guid.Empty : productID),
                (source) =>
                {
                    if (!source.Status)
                        return;

                    var ds1 = new List<KeyValuePair<Guid, string>>();
                    foreach (var item in source.Data)
                    {
                        ds1.Add(item);
                    }

                    comboBox3.DropDownStyle = ComboBoxStyle.DropDownList;
                    comboBox3.BindingDataSource(ds1);

                    if (source.Data.Count > 0)
                    {
                        var typeID = source.Data[0].Key;
                        LoadStation(
                            typeID,
                            stationID,
                            productID);
                        LoadProudctInfo(
                            typeID,
                            Guid.Empty,
                            productID);
                    }
                });
        }

        private void LoadSpecItems()
        {
            if (!this.IsNormalState())
            {
                AppFramework.Context.ShowError("规格编辑窗体已经关闭");
                return;
            }

            int index = 0;
            if (dgvSeq.SelectedRows.Count > 0)
                index = dgvSeq.SelectedRows[0].Index;

            dtSpecItem.Rows.Clear();

            foreach (var item in specItems)
            {
                var testSystem = BaseSettingsManager.Get<SystemGroupSetting>().GetTestSystemItem(item.SystemID);
                if (testSystem == null)
                    continue;

                var row = dtSpecItem.NewRow();
                row["TestItemID"] = item.SpecItemID;
                row["TestItemName"] = item.ItemName;
                row["TestItemTemp"] = item.TestTemp;
                row["TestItemInfo"] = item.TestInfo;
                row["TestItemPort"] = testSystem.PortSetting;

                foreach (var resultItem in BaseSettingsManager.Get<ResultSettings>().NeedSettingResult)
                {
                    var computeSetting = item.ComputeSetting.FromJsonString<Dictionary<int, ComputeSettingItem>>();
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
                row["TestItemOrder"] = item.OrderID;
                dtSpecItem.Rows.Add(row);
            }

            if (dgvSeq.Rows.Count > 0)
            {
                if (index >= dgvSeq.Rows.Count)
                    index = dgvSeq.Rows.Count - 1;
                dgvSeq.CurrentCell = dgvSeq.Rows[index].Cells[3];
            }
        }

        private void LoadStation(Guid typeID, Guid stationID, Guid productID)
        {
            var ds2 = comboBox1.DataSource as BindingList<KeyValuePair<Guid, string>>;
            this.GetService<DataSourceController>().ExecuteAsync(c => c.GetStationDataSource(typeID, Guid.Empty),
                (source) =>
                {
                    ds2.Clear();
                    if (!source.Status)
                        return;
                    foreach (var item in source.Data)
                    {
                        ds2.Add(item);
                    }
                    if (source.Data.Count > 0)
                    {
                        if (stationID == Guid.Empty)
                        {
                            stationID = source.Data[0].Key;
                        }
                        vm.Model.StationID = stationID;
                    }
                });
        }

        private void LoadProudctInfo(Guid typeID, Guid cid , Guid productID)
        {
            var ds3 = comboBox2.DataSource as BindingList<ProductInfo>;
            this.GetService<DataSourceController>().ExecuteAsync(c => c.GetProductList(typeID, cid, Guid.Empty),
                (source) =>
                {
                    ds3.Clear();
                    if (!source.Status)
                        return;
                    foreach (var item in source.Data)
                    {
                        ds3.Add(item);
                    }
                    if (source.Data.Count > 0)
                    {
                        if (productID == Guid.Empty)
                            productID = source.Data[0].ProductID;

                        vm.Model.ProductID = productID;

                        var productInfo = source.Data.FirstOrDefault(q => q.ProductID == productID);
                        if (productInfo != null)
                        {
                            textBox2.Text = productInfo.ProductName;
                            classID = productInfo.ProductClassID;
                        }
                    }
                });
        }

        private void btSave_Click(object sender, EventArgs e)
        {
            vm.Model.TempSetting = userControlTempSettting1.GetValue();
            var validate = vm.Validate();
            if (validate.HasError)
            {
                validate.ShowErrorMessage("保存失败");
                return;
            }
            if (specItems.Count < 1)
            {
                AppFramework.Context.ShowError("请至少设置一个测试规格项", "保存失败");
                return;
            }

            this.GetService<ModifySpecInfo>().ExecuteAsync(
               c => c.SetData(vm.Model, specItems),
               (result) =>
               {
                   if (!result.Status)
                   {
                       AppFramework.Context.ShowError(result.Message, result.Data);
                   }
                   else
                   {
                       AppFramework.Context.ShowAlert(result.Message, result.Data);
                       callback?.Invoke();
                   }
               });
        }

        private void btAutoCreate_Click(object sender, EventArgs e)
        {
            vm.Model.TempSetting = userControlTempSettting1.GetValue();
            AppFramework.Context.LoadSubForm<FormSpecInfoModify_AutoCreate>(true, Size.Empty, Point.Empty, (obj, arg) =>
            {
                var auto = obj as FormSpecInfoModify_AutoCreate;
                auto.Enabled = false;
                var specInfo = new SpecInfo()
                {
                    SeqID = vm.Model.SeqID,
                    SeqName = vm.Model.SeqName,
                    StationID = vm.Model.StationID,
                    ProductID = vm.Model.ProductID,
                    CenterWavelenghs = vm.Model.CenterWavelenghs,
                    WavelenghStart = vm.Model.WavelenghStart,
                    WavelenghEnd = vm.Model.WavelenghEnd,
                    WavelenghStep = vm.Model.WavelenghStep,
                    TempSetting = vm.Model.TempSetting,
                    SeqData = vm.Model.SeqData,
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now,
                    SeqVersion = 0,
                    SeqStatus = 1,
                    SpecItems = specItems
                };

                auto.CreateTestSystemItemControls(classID, specInfo, new Action<List<SpecItem>>((items) =>
                {
                    specItems.Clear();
                    specItems.AddRange(items);
                    LoadSpecItems();
                }));
                auto.Enabled = true;
            });
        }

        private void btAddItem_Click(object sender, EventArgs e)
        {

        }

        private void btModifyItems_Click(object sender, EventArgs e)
        {
            if (dgvSeq.SelectedRows.Count < 1)
                return;
            var item = specItems.FirstOrDefault(q => q.SpecItemID == dgvSeq.SelectedRows[0].Cells[0].Value.ToString().ExtendToGuid());
            if (item == null)
                return;

            AppFramework.Context.LoadSubForm<FormSpecItemModify>(true, Size.Empty, Point.Empty, (obj, arg) =>
            {
                var modify = obj as FormSpecItemModify;
                modify.LoadData(item.SpecItemID, item, vm.Model.TempSetting, (specItem) =>
                {
                    //item.SpecItemID = specItem.SpecItemID;
                    //item.SeqID = specItem.SeqID;
                    //item.SystemID = specItem.SystemID;
                    item.ItemName = specItem.ItemName;
                    item.TestTemp = specItem.TestTemp;
                    item.TestInfo = specItem.TestInfo;
                    item.ComputeSetting = specItem.ComputeSetting;
                    //item.OrderID = specitem.OrderID;

                    LoadSpecItems();
                });
            });
        }

        private void btDelItem_Click(object sender, EventArgs e)
        {
            if (dgvSeq.SelectedRows.Count < 1)
                return;
            var item = specItems.FirstOrDefault(q => q.SpecItemID == dgvSeq.SelectedRows[0].Cells[0].Value.ToString().ExtendToGuid());
            if (item == null)
                return;

            if (!AppFramework.Context.ShowConfirm($"是否删除选中的 {ModifySpecItem.ItemName} {dgvSeq.SelectedRows[0].Cells[1].Value}"))
                return;

            specItems.Remove(item);
            for (int i = 0; i < specItems.Count; i++)
            {
                specItems[i].OrderID = i + 1;
            }

            LoadSpecItems();
        }

        private void dgvSeq_SelectionChanged(object sender, EventArgs e)
        {
            var enabled = dgvSeq.SelectedRows.Count == 1;
            btModifyItems.Enabled = enabled;
            btDelItem.Enabled = enabled;
        }

        private void dgvSeq_DoubleClick(object sender, EventArgs e)
        {
            btModifyItems_Click(sender, e);
        }

        private void dgvSeq_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex % 2 != 0)
            {
                dgvSeq.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.WhiteSmoke;
            }
        }
    }
}
