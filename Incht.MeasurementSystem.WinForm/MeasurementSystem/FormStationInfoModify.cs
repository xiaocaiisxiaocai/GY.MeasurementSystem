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
    public partial class FormStationInfoModify : Form
    {
        private ViewModel<StationInfoModifyModel> vm;
        private Action callback;
        public FormStationInfoModify()
        {
            InitializeComponent();
            vm = ViewModel<StationInfoModifyModel>.Create();
        }

        public void LoadData(Guid pStationID, Guid pParentID, Action cback = null)
        {
            this.GetService<ModifyStationInfo>().ExecuteAsync(
                c => c.GetData(pStationID),
                (result) =>
                {
                    if (!result.Status)
                    {
                        AppFramework.Context.ShowError(result.Message);
                        this.Close();
                        return;
                    }

                    //设置窗体标题
                    if (pStationID == Guid.Empty)
                    {
                        this.Text = $"添加{ModifyStationInfo.ItemName}";
                        result.Data.ProductTypeID = pParentID;
                    }
                    else
                    {
                        this.Text = $"修改{ModifyStationInfo.ItemName} - {result.Data.StationName}";
                        pParentID = result.Data.ProductTypeID;
                    }

                    callback = cback;

                    vm.Model.StationID = result.Data.StationID;
                    vm.Model.ProductTypeID = result.Data.ProductTypeID;
                    vm.Model.StationCode = result.Data.StationCode;
                    vm.Model.StationName = result.Data.StationName;
                    vm.Model.OrderID = result.Data.OrderID;
                    vm.Model.EnableStation = result.Data.EnableStation;

                    var cbProductTypeID = default(ComboBox);
                    vm.Render(panelContent, new Padding(0, 15, 15, 0), "100%", true, null, (name, control) =>
                    {
                        switch (name)
                        {
                            case "ProductTypeID":
                                if (result.Data.ProductTypeID != Guid.Empty)
                                    control.Enabled = false;

                                cbProductTypeID = control as ComboBox;
                                break;
                        }
                    });

                    LoadProductTypeID(pParentID, Guid.Empty);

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

            this.GetService<ModifyStationInfo>().ExecuteAsync(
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
