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
    public partial class FormProductClassModify : Form
    {
        private ViewModel<ProductClassModifyModel> vm;
        private Action callback;
        public FormProductClassModify()
        {
            InitializeComponent();
            vm = ViewModel<ProductClassModifyModel>.Create();
        }

        public void LoadData(Guid pStationID, Guid pTypeID, Action cback = null)
        {
            this.GetService<ModifyProductClass>().ExecuteAsync(
                c => c.GetData(pStationID),
                (result)=>
                {
                    if (!result.Status)
                    {
                        AppFramework.Context.ShowError(result.Message);
                        this.Close();
                        return;
                    }

                    callback = cback;
                    if (pStationID == Guid.Empty)
                    {
                        result.Data.ProductTypeID = pTypeID;
                        this.Text = $"添加{ModifyStationInfo.ItemName}";
                    }
                    else
                    {
                        pTypeID = result.Data.ProductTypeID;
                        this.Text = $"修改{ModifyStationInfo.ItemName} - {result.Data.ProductClassName}";
                    }

                    vm.Model.ProductClassID = result.Data.ProductClassID;
                    vm.Model.ProductClassName = result.Data.ProductClassName;
                    vm.Model.OrderID = result.Data.OrderID;
                    
                    vm.Render(panelContent, new Padding(0, 15, 15, 0), "100%", true);

                    var cbProductTypeID = vm.GetEditors(q => q.ProductTypeID).FirstOrDefault() as ComboBox;
                    var dsProductTypeID = cbProductTypeID.DataSource as BindingList<KeyValuePair<Guid, string>>;
                    this.GetService<DataSourceController>().ExecuteAsync(
                                c => c.GetProductTypeDataSource(pTypeID),
                                (source) =>
                                {
                                    dsProductTypeID.Clear();
                                    if (!source.Status)
                                        return;
                                    foreach (var item in source.Data)
                                    {
                                        dsProductTypeID.Add(item);
                                    }
                                    vm.Model.ProductTypeID = result.Data.ProductTypeID;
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

            this.GetService<ModifyProductClass>().ExecuteAsync(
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
