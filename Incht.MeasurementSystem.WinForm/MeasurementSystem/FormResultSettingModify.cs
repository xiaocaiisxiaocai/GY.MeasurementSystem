using Incht.BusinessLogic.Controller;
using Incht.BusinessLogic.ViewModel;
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
    public partial class FormResultSettingModify : Form
    {
        private ViewModel<ResultSettingModifyModel> vm;
        private Action callback;
        public FormResultSettingModify()
        {
            InitializeComponent();
            vm = ViewModel<ResultSettingModifyModel>.Create();
        }

        public void LoadData(int pResultID, int pParentID, Action cback = null)
        {
            this.GetService<ModifyResultSetting>().ExecuteAsync(
                c => c.GetData(pResultID),
                (result)=>
                {
                    if (!result.Status)
                    {
                        AppFramework.Context.ShowError(result.Message);
                        this.Close();
                        return;
                    }

                    callback = cback;

                    vm.Model.ResultName = result.Data.ResultName;
                    vm.Model.ResultText = result.Data.ResultText;

                    //设置窗体标题
                    if (pResultID == int.MinValue)
                    {
                        this.Text = $"添加{ModifyResultSetting.ItemName}";
                    }
                    else
                    {
                        this.Text = $"修改{ModifyResultSetting.ItemName} - {result.Data.ResultName}";
                    }

                    vm.Render(panelContent, new Padding(0, 15, 15, 0), "100%", true, null, (name, control) => {
                        if (name == "ResultID")
                        {
                            if (pResultID != int.MinValue)
                                control.Enabled = false;

                            var numericUpDown = control as NumericUpDown;
                            numericUpDown.Minimum = -100;

                            vm.Model.ResultID = result.Data.ResultID;
                        }
                        else if (name == "ResultType")
                        {
                            var combobox = control as ComboBox;
                            var datasource = combobox.DataSource as BindingList<KeyValuePair<int, string>>;
                            datasource.Add(new KeyValuePair<int, string>(-1, "-1,计算错误"));
                            datasource.Add(new KeyValuePair<int, string>(0, "0,测试失败"));
                            datasource.Add(new KeyValuePair<int, string>(1, "1,常规设置"));
                            datasource.Add(new KeyValuePair<int, string>(2, "2,可空设置"));
                            datasource.Add(new KeyValuePair<int, string>(3, "3,温度阀值"));

                            vm.Model.ResultType = result.Data.ResultType;
                        }

                    });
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

            this.GetService<ModifyResultSetting>().ExecuteAsync(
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
