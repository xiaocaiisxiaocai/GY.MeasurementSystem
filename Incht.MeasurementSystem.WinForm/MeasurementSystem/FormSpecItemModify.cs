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
    public partial class FormSpecItemModify : Form
    {
        private ViewModel<SpecItemModifyModel> vm;
        private Action<SpecItem> callback;

        private ComboBox cbSpec;
        private readonly Dictionary<int, TextBox> tbSpecs;
        public FormSpecItemModify()
        {
            InitializeComponent();
            vm = ViewModel<SpecItemModifyModel>.Create();
            tbSpecs = new Dictionary<int, TextBox>();
        }

        public void LoadData(Guid pSpecItemID, SpecItem specitem, string tempSetting, Action<SpecItem> cback)
        {
            callback = cback;
            vm.Model.SpecItemID = specitem.SpecItemID;
            vm.Model.SeqID = specitem.SeqID;
            vm.Model.SystemID = specitem.SystemID;
            vm.Model.ItemName = specitem.ItemName;
            vm.Model.TestTemp = specitem.TestTemp;
            vm.Model.TestInfo = specitem.TestInfo;
            vm.Model.ComputeSetting = specitem.ComputeSetting;
            vm.Model.OrderID = specitem.OrderID;

            //设置窗体标题
            if (pSpecItemID == Guid.Empty)
            {
                this.Text = $"添加{ModifySpecItem.ItemName}";
            }
            else
            {
                this.Text = $"修改{ModifySpecItem.ItemName} - {specitem.ItemName}";
            }

            var temps = tempSetting.Split(",");
            vm.Render(panelContent, new Padding(0, 15, 15, 0), "100%", true,
                (name, control) =>
                {
                    switch (name)
                    {
                        case "TestTemp":
                            var ds1 = (control as ComboBox).DataSource as BindingList<KeyValuePair<string, string>>;
                            foreach (var temp in temps)
                            {
                                if (string.IsNullOrEmpty(temp))
                                    continue;
                                ds1.Add(new KeyValuePair<string, string>(temp, temp));
                            }
                            break;
                        case "ItemName":
                            control.Enabled = false;
                            break;
                        case "ComputeSetting":
                            var data = vm.Model.ComputeSetting.FromJsonString<Dictionary<int, ComputeSettingItem>>();
                            if (data == null)
                                return;
                            control.Visible = false;
                            var left = control.Left;
                            var top = control.Top;

                            cbSpec = new ComboBox()
                            {
                                FormattingEnabled = true,
                                Location = new Point(left, top),
                                Name = "cbSpec",
                                Size = new Size(76, 20),
                                ValueMember = "Key",
                                DisplayMember = "Value",
                                DataSource = new BindingCollection<KeyValuePair<string, string>>(OperatorManager.GetComputeDataSource())
                            };
                            panelContent.Controls.Add(cbSpec);
                            top += 30;
                            var r = 0;
                            foreach (var resultitem in BaseSettingsManager.Get<ResultSettings>().NeedSettingResult)
                            {
                                var lbSpec = new Label()
                                {
                                    Name = string.Format("lbSpec{0}", resultitem.ResultID),
                                    AutoSize = true,
                                    Location = new Point(left, top + 5 + 30 * r),
                                    Text = resultitem.ResultName
                                };
                                var tbSpec = new TextBox()
                                {
                                    Name = string.Format("tbSpec{0}", resultitem.ResultID),
                                    Size = new Size(100, 21),
                                    Location = new Point(left + 115, top + 30 * r),
                                };
                                panelContent.Controls.Add(lbSpec);
                                panelContent.Controls.Add(tbSpec);
                                tbSpecs[resultitem.ResultID] = tbSpec;
                                r++;
                            }

                            foreach (var item in data)
                            {
                                cbSpec.Text = item.Value.ComputeSign;
                                if (tbSpecs.ContainsKey(item.Key))
                                {
                                    tbSpecs[item.Key].Text = item.Value.ComputeValue;
                                }
                            }
                            break;
                    }
                },
                null);
        }


        private void btSave_Click(object sender, EventArgs e)
        {
            var computeSetting = new Dictionary<int, ComputeSettingItem>();
            var sign = cbSpec.SelectedValue;
            if (sign == null)
            {
                AppFramework.Context.ShowError("请选择规格符号！");
                return;
            }
            foreach (var item in tbSpecs)
            {
                var value = item.Value.Text;
                var specCompute = OperatorManager.GetOperator(sign.ToString());
                if (!specCompute.Validation(value))
                {
                    AppFramework.Context.ShowError("规格设置格式错误,请检查。");
                    return;
                }
                computeSetting[item.Key] = new ComputeSettingItem()
                {
                    ComputeSign = sign.ToString(),
                    ComputeValue = value
                };
            }
            vm.Model.ComputeSetting = computeSetting.ToJsonString();
            var testSystem = BaseSettingsManager.Get<SystemGroupSetting>().GetTestSystemItem(vm.Model.SystemID);
            if (testSystem == null)
            {
                AppFramework.Context.ShowError("测试系统不存在！");
                return;
            }
            var errroString = "";
            if (!MeasuringManager.CheckSetting(testSystem.SystemTypeID, vm.Model.TestInfo, out errroString))
            {
                AppFramework.Context.ShowError(errroString);
                return;
            }
            vm.Model.ItemName = MeasuringManager.GetSettingItemName(testSystem.DisplayName, vm.Model.TestInfo, testSystem.PortSetting);

            var validate = vm.Validate();
            if (validate.HasError)
            {
                validate.ShowErrorMessage("保存失败");
                return;
            }
            var specitem = new SpecItem();
            specitem.SpecItemID = vm.Model.SpecItemID;
            specitem.SeqID = vm.Model.SeqID;
            specitem.SystemID = vm.Model.SystemID;
            specitem.ItemName = vm.Model.ItemName;
            specitem.TestTemp = vm.Model.TestTemp;
            specitem.TestInfo = vm.Model.TestInfo;
            specitem.ComputeSetting = vm.Model.ComputeSetting;
            specitem.OrderID = vm.Model.OrderID;
            AppFramework.Context.ShowAlert("更新成功", "更新项目");
            callback?.Invoke(specitem);
            this.Close();
        }
    }
}
