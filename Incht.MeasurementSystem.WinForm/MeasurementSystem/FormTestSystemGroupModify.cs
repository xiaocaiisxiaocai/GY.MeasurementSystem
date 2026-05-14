using Incht.BusinessLogic.Controller;
using Incht.BusinessLogic.ViewModel;
using Incht.MeasurementSystem.Framework.BaseSettings;
using Incht.Windows.Mvvm;
using Incht.Windows;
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
    public partial class FormTestSystemGroupModify : Form
    {
        private ViewModel<TestSystemGroupModifyModel> vm;
        private Action callback;
        public FormTestSystemGroupModify()
        {
            InitializeComponent();
            vm = ViewModel<TestSystemGroupModifyModel>.Create();
        }

        public void LoadData(Guid pTestGroupID, Guid pStationID, Action cback = null)
        {
            this.GetService<ModifyTestSystemGroup>().ExecuteAsync(
                c => c.GetData(pTestGroupID),
                (result) =>
                {
                    if (!result.Status)
                    {
                        AppFramework.Context.ShowError(result.Message);
                        this.Close();
                        return;
                    }

                    callback = cback;

                    if (pTestGroupID == Guid.Empty)
                    {
                        result.Data.ProductClassID = pStationID;
                        this.Text = "添加测试分组";
                    }
                    else
                    {
                        pStationID = result.Data.ProductClassID;
                        this.Text = $"修改测试分组 - {result.Data.TestGroupName}";
                    }

                    vm.Model.TestGroupID = result.Data.TestGroupID;
                    vm.Model.TestGroupName = result.Data.TestGroupName;
                    vm.Model.TestGroupText = result.Data.TestGroupText;
                    vm.Model.OrderID = result.Data.OrderID;

                    vm.Render(panelContent, new Padding(0, 15, 15, 0), "100%", true, (name, control) =>
                    {
                        switch (name)
                        {
                            case "TestGroupSetting":
                                var ds1 = (control as ComboBox).DataSource as BindingList<KeyValuePair<string, string>>;
                                ds1.Add(new KeyValuePair<string, string>("0", "组内内容直接测试"));
                                ds1.Add(new KeyValuePair<string, string>("1", "提示文本后测试"));
                                vm.Model.TestGroupSetting = result.Data.TestGroupSetting;
                                break;
                            case "TestGroupTestType":
                                var ds2 = (control as ComboBox).DataSource as BindingList<KeyValuePair<string, string>>;
                                var source = BaseSettingsManager.Get<TestTypeSetting>();

                                foreach (var item in source.GetDataSource())
                                {
                                    ds2.Add(item);
                                }

                                vm.Model.TestGroupTestType = result.Data.TestGroupTestType;

                                break;
                            case "ProductClassID":
                                var ds3 = (control as ComboBox).DataSource as BindingList<KeyValuePair<Guid, string>>;
                                this.GetService<ModifyTestSystemGroup>().ExecuteAsync(c => c.GetProductClassDataSource(Guid.Empty, pStationID), (sourceClass) =>
                                {
                                    if (!sourceClass.Status)
                                        return;
                                    foreach (var item in sourceClass.Data)
                                    {
                                        ds3.Add(item);
                                    }
                                    vm.Model.ProductClassID = result.Data.ProductClassID;
                                });
                                break;
                        }

                    } ,null);
                });
        }

        private void btSave_Click(object sender, EventArgs e)
        {
            var validate = vm.Validate();
            if (validate.HasError)
            {
                validate.ShowErrorMessage("保存失败");
                return;
            }

            this.GetService<ModifyTestSystemGroup>().ExecuteAsync(
               c => c.SetData(vm.Model),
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
    }
}
