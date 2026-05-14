using Incht.BusinessLogic.Controller;
using Incht.BusinessLogic.ViewModel;
using Incht.Common.Extensions;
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
    public partial class FormProductInfoModify : Form
    {
        private ViewModel<ProductInfoModifyModel> vm;
        private Action callback;
        public FormProductInfoModify()
        {
            InitializeComponent();
            vm = ViewModel<ProductInfoModifyModel>.Create();
        }

        public void LoadData(Guid pProductID, Guid pParentID, Action cback = null)
        {
            this.GetService<ModifyProductInfo>().ExecuteAsync(
                c => c.GetData(pProductID),
                (result) =>
                {
                    if (!result.Status)
                    {
                        AppFramework.Context.ShowError(result.Message);
                        this.Close();
                        return;
                    }

                    //设置窗体标题
                    if (pProductID == Guid.Empty)
                    {
                        this.Text = $"添加{ModifyProductInfo.ItemName}";
                        result.Data.ProductTypeID = pParentID;
                    }
                    else
                    {
                        this.Text = $"修改{ModifyProductInfo.ItemName} - {result.Data.ProductName}";
                        pParentID = result.Data.ProductTypeID;
                    }

                    callback = cback;

                    vm.Model.ProductID = result.Data.ProductID;
                    vm.Model.ProductTypeID = result.Data.ProductTypeID;
                    vm.Model.ProductClassID = result.Data.ProductClassID;
                    vm.Model.ProductCode = result.Data.ProductCode;
                    vm.Model.ProductName = result.Data.ProductName;
                    vm.Model.ProductRemark = result.Data.ProductRemark;
                    vm.Model.ProductTagCurve = result.Data.ProductTagCurve;

                    var cbProductTypeID = default(ComboBox);
                    vm.Render(panelContent, new Padding(0, 15, 15, 0), "100%", true, null, (name, control) =>
                    {
                        switch (name)
                        {
                            case "ProductTypeID":
                                if (pProductID != Guid.Empty)
                                    control.Enabled = false;

                                cbProductTypeID = control as ComboBox;
                                break;
                            case "ProductClassID":
                                if (pProductID != Guid.Empty)
                                    control.Enabled = false;
                                break;
                        }
                    });

                    if (pProductID == Guid.Empty)
                    {
                        cbProductTypeID.SelectedValueChanged += (s, e) =>
                        {
                            LoadProductClassID(Guid.Empty);
                        };
                    }
                    LoadProductTypeID(pParentID, result.Data.ProductClassID);
                });
        }

        private void LoadProductClassID(Guid productClassID)
        {
            var cbProductClassID = vm.GetEditors(q => q.ProductClassID).FirstOrDefault() as ComboBox;
            var dsProductClassID = cbProductClassID.DataSource as BindingList<KeyValuePair<Guid, string>>;
            var cbProductTypeID = vm.GetEditors(q => q.ProductTypeID).FirstOrDefault() as ComboBox;

            var typeID = Guid.Empty;
            if (cbProductTypeID.SelectedValue != null)
                typeID = cbProductTypeID.SelectedValue.CastTo(Guid.Empty);
            
            this.GetService<DataSourceController>().ExecuteAsync(c => c.GetProductClassDataSource(typeID, productClassID),
                (source) =>
                {
                    dsProductClassID.Clear();
                    //dsProductClassID.Add(new KeyValuePair<Guid, string>(Guid.Empty, "所有规格"));
                    if (!source.Status)
                        return;
                    foreach (var item in source.Data)
                    {
                        dsProductClassID.Add(item);
                    }
                    if (source.Data.Count > 0)
                    {
                        if (productClassID == Guid.Empty)
                            productClassID = source.Data[0].Key;

                        vm.Model.ProductClassID = productClassID;
                    }
                });
        }

        private void LoadProductTypeID(Guid typeID, Guid stationID)
        {
            var cbProductTypeID = vm.GetEditors(q => q.ProductTypeID).FirstOrDefault() as ComboBox;
            var dsProductTypeID = cbProductTypeID.DataSource as BindingList<KeyValuePair<Guid, string>>;
            this.GetService<DataSourceController>().ExecuteAsync(c => c.GetProductTypeDataSource(typeID)
            , (source) =>
            {
                dsProductTypeID.Clear();
                if (!source.Status)
                    return;
                foreach (var item in source.Data)
                {
                    dsProductTypeID.Add(item);
                }
                if (source.Data.Count > 0)
                {
                    if (typeID == Guid.Empty)
                        typeID = source.Data[0].Key;

                    vm.Model.ProductTypeID = typeID;
                    LoadProductClassID(stationID);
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

            this.GetService<ModifyProductInfo>().ExecuteAsync(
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
