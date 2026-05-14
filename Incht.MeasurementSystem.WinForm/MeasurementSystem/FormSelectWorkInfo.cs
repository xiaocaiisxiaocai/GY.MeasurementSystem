using Incht.BusinessLogic.Controller;
using Incht.BusinessLogic.ViewModel;
using Incht.Common.Extensions;
using Incht.Windows;
using Incht.WinForm.Framework;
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
    public partial class FormSelectWorkInfo : Form
    {
        private ViewModel<WorkSelectModel> vm;
        private Func<WorkSelectModel, bool> callBack;
        public FormSelectWorkInfo()
        {
            InitializeComponent();
            vm = ViewModel<WorkSelectModel>.Create();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadSelect();
        }

        public void SelectTestSystem(Func<WorkSelectModel, bool> action)
        {
            callBack = action;
        }

        private void LoadSelect()
        {
            lbCustomerName.Text = Program.SystemData.Setting.Profile.CustomerName;
            pbLogo.BackgroundImage = Program.CustomerLogo;

            var cbProductTypeID = default(ComboBox);
            var cbStationID = default(ComboBox);
            var cbProductID = default(ComboBox);
            var cbSpecID = default(ComboBox);

            vm.Render(panelConten, new Padding(0, 15, 15, 0), "30%", true, null, (name, control) =>
            {
                switch (name)
                {
                    case "ProductTypeID":
                        cbProductTypeID = control as ComboBox;
                        break;
                    case "StationID":
                        cbStationID = control as ComboBox;
                        break;
                    case "ProductID":
                        cbProductID = control as ComboBox;
                        break;
                    case "SpecID":
                        cbSpecID = control as ComboBox;
                        break;
                }
            });

            cbProductID.SelectedValueChanged += (o, e) =>
            {
                LoadStationID();
            };

            cbStationID.SelectedValueChanged += (o, e) =>
            {
                LoadSpecID();
            };

            cbProductTypeID.SelectedValueChanged += (o, e) =>
            {
                LoadProductID();
            };

            LoadProductTypeID();
        }

        private void LoadSpecID()
        {
            if (!this.IsNormalState())
                return;
            var cbProductTypeID = vm.GetEditors(m => m.ProductTypeID).FirstOrDefault() as ComboBox;
            var cbStationID = vm.GetEditors(m => m.StationID).FirstOrDefault() as ComboBox;
            var cbProductID = vm.GetEditors(m => m.ProductID).FirstOrDefault() as ComboBox;
            var cbSpecID = vm.GetEditors(m => m.SpecID).FirstOrDefault() as ComboBox;
            var dsSpecID = cbSpecID.DataSource as BindingList<KeyValuePair<Guid, string>>;

            var id1 = Guid.Empty;
            if (cbProductID.SelectedValue != null)
                id1 = cbProductID.SelectedValue.CastTo(Guid.Empty);

            var id2 = Guid.Empty;
            if (cbStationID.SelectedValue != null)
                id2 = cbStationID.SelectedValue.CastTo(Guid.Empty);

            if (cbSpecID.Tag != null && id1.ToString() + id2.ToString() == cbSpecID.Tag.ToString())
                return;

            this.GetService<DataSourceController>().ExecuteAsync(c => c.GetSpecDataSource(id1, id2, false), (result) =>
            {
                cbSpecID.Tag = id1.ToString() + id2.ToString();
                dsSpecID.Clear();
                if (!result.Status)
                    return;

                foreach (var item in result.Data)
                {
                    dsSpecID.Add(item);
                }
                if (result.Data.Count > 0)
                    vm.Model.SpecID = result.Data[0].Key;
            });
        }

        private void LoadProductID()
        {
            if (!this.IsNormalState())
                return;
            var cbProductTypeID = vm.GetEditors(m => m.ProductTypeID).FirstOrDefault() as ComboBox;
            var cbStationID = vm.GetEditors(m => m.StationID).FirstOrDefault() as ComboBox;
            var cbProductID = vm.GetEditors(m => m.ProductID).FirstOrDefault() as ComboBox;
            var cbSpecID = vm.GetEditors(m => m.SpecID).FirstOrDefault() as ComboBox;
            var dsProductID = cbProductID.DataSource as BindingList<KeyValuePair<Guid, string>>;

            var id1 = Guid.Empty;
            if (cbProductTypeID.SelectedValue != null)
                id1 = cbProductTypeID.SelectedValue.CastTo(Guid.Empty);

            var id2 = Guid.Empty;

            if (cbProductID.Tag != null && id1.ToString() == cbProductID.Tag.ToString())
                return;

            this.GetService<DataSourceController>().ExecuteAsync(c => c.GetProductDataSource(id1, id2), (result) =>
            {
                cbProductID.Tag = id1.ToString();
                dsProductID.Clear();
                if (!result.Status)
                    return;

                foreach (var item in result.Data)
                {
                    dsProductID.Add(item);
                }

                if (result.Data.Count > 0)
                {
                    vm.Model.ProductID = result.Data[0].Key;
                    LoadStationID();
                }
            });
        }

        private void LoadStationID()
        {
            if (!this.IsNormalState())
                return;
            var cbProductTypeID = vm.GetEditors(m => m.ProductTypeID).FirstOrDefault() as ComboBox;
            var cbStationID = vm.GetEditors(m => m.StationID).FirstOrDefault() as ComboBox;
            var cbProductID = vm.GetEditors(m => m.ProductID).FirstOrDefault() as ComboBox;
            var cbSpecID = vm.GetEditors(m => m.SpecID).FirstOrDefault() as ComboBox;
            var dsStationID = cbStationID.DataSource as BindingList<KeyValuePair<Guid, string>>;

            var id = Guid.Empty;
            if (cbProductTypeID.SelectedValue != null)
                id = cbProductTypeID.SelectedValue.CastTo(Guid.Empty);

            var id1 = Guid.Empty;
            if (cbProductID.SelectedValue != null)
                id1 = cbProductID.SelectedValue.CastTo(Guid.Empty);


            if (cbStationID.Tag != null && id1.ToString() == cbStationID.Tag.ToString())
                return;
            
            this.GetService<DataSourceController>().ExecuteAsync(c => c.GetStationDataSource(id, Guid.Empty), (result) =>
            {
                cbStationID.Tag = id1.ToString();
                dsStationID.Clear();
                if (!result.Status)
                    return;

                foreach (var item in result.Data)
                {
                    dsStationID.Add(item);
                }

                if (result.Data.Count > 0)
                {
                    vm.Model.StationID = result.Data[0].Key;
                    LoadSpecID();
                }
            });
        }

        private void LoadProductTypeID()
        {
            if (!this.IsNormalState())
                return;
            var cbProductTypeID = vm.GetEditors(m => m.ProductTypeID).FirstOrDefault() as ComboBox;
            var cbStationID = vm.GetEditors(m => m.StationID).FirstOrDefault() as ComboBox;
            var cbProductID = vm.GetEditors(m => m.ProductID).FirstOrDefault() as ComboBox;
            var cbSpecID = vm.GetEditors(m => m.SpecID).FirstOrDefault() as ComboBox;
            var dsProductTypeID = cbProductTypeID.DataSource as BindingList<KeyValuePair<Guid, string>>;
            this.GetService<DataSourceController>().ExecuteAsync(c => c.GetProductTypeDataSource(Guid.Empty), (result) =>
            {
                dsProductTypeID.Clear();
                if (!result.Status)
                {
                    return;
                }

                foreach (var item in result.Data)
                {
                    dsProductTypeID.Add(item);
                }

                if (result.Data.Count > 0)
                {
                    vm.Model.ProductTypeID = result.Data[0].Key;
                    LoadProductID();
                }
            });
        }

        private void btEnter_Click(object sender, EventArgs e)
        {
            var validate = vm.Validate();
            if (validate.HasError)
            {
                validate.ShowErrorMessage("设置失败");
                return;
            }
            var cbSpecID = vm.GetEditors(m => m.SpecID).FirstOrDefault() as ComboBox;
            if (cbSpecID.SelectedValue == null)
            {
                AppFramework.Context.ShowError("请先完成测试序列的配置", "设置失败");
                return;
            }

            if(callBack != null && callBack(vm.Model))
                this.Close();
        }
    }
}
