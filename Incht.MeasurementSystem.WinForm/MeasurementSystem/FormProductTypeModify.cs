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
    public partial class FormProductTypeModify : Form
    {
        private ViewModel<ProductTypeModifyModel> vm;
        private Action callback;
        public FormProductTypeModify()
        {
            InitializeComponent();
            vm = ViewModel<ProductTypeModifyModel>.Create();
        }

        public void LoadData(Guid productTypeID, Guid pid, Action cback = null)
        {
            this.GetService<ModifyProductType>().ExecuteAsync(
                c => c.GetData(productTypeID),
                (result) =>
                {
                    if (!result.Status)
                    {
                        AppFramework.Context.ShowError(result.Message);
                        this.Close();
                        return;
                    }

                    callback = cback;
                    vm.Model.ProductTypeID = result.Data.ProductTypeID;
                    vm.Model.ProductTypeName = result.Data.ProductTypeName;

                    vm.Render(panelConten, new Padding(0, 15, 15, 0), "100%", true);

                    if (string.IsNullOrEmpty(vm.Model.ProductTypeName))
                    {
                        this.Text = $"添加{ModifyProductType.ItemName}";
                    }
                    else
                    {
                        this.Text = $"修改{ModifyProductType.ItemName} - {vm.Model.ProductTypeName}";
                    }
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

            this.GetService<ModifyProductType>().ExecuteAsync(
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
