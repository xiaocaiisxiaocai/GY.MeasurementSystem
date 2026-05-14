using Incht.BusinessLogic;
using Incht.BusinessLogic.Controller;
using Incht.Data.Sql;
using Incht.Data.Sql.Expressions;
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
    public partial class FormStationInfoManage : Form
    {
        public FormStationInfoManage()
        {
            InitializeComponent();
        }
        
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            
            btAdd.Image = StaticImage.ManageAdd;
            btModify.Image = StaticImage.ManageModify;
            btDelete.Image = StaticImage.ManageDelete;
            btQuery.Image = StaticImage.ManageSearch;

            NotificationCenter.Instance.AddNotification(pvDataGrid, pvDataGrid.ReloadData_EventHandler);
            BindingButton();
            LoadStationInfo();
        }

        private void BindingButton()
        {
            pvDataGrid.BindingButtonNoneOrManySelectedAction<Guid>(
              btAdd,
              0,
              (data) =>
              {
                  AppFramework.Context.LoadSubForm<FormStationInfoModify>(
                     true,
                     Size.Empty,
                     Point.Empty,
                     (o, args) =>
                     {
                         var form = o as FormStationInfoModify;
                         form.LoadData(Guid.Empty, Guid.Empty, () =>
                         {
                             NotificationCenter.Instance.PostNotification(pvDataGrid);
                             form.Close();
                         });
                     });
              });

            pvDataGrid.BindingButtonOneSelectedAction<Guid>(
                btModify,
                0,
                (data) =>
                {
                    AppFramework.Context.LoadSubForm<FormStationInfoModify>(
                       true,
                       Size.Empty,
                       Point.Empty,
                       (o, args) =>
                       {
                           var form = o as FormStationInfoModify;
                           form.LoadData(data, Guid.Empty, () =>
                           {
                               NotificationCenter.Instance.PostNotification(pvDataGrid);
                               form.Close();
                           });
                       });
                },
                true);


            pvDataGrid.BindingButtonManySelectedAction<Guid>(
                btDelete,
                0,
                (data) =>
                {
                    if (!AppFramework.Context.ShowConfirm($"是否删除选中的 {ModifyStationInfo.ItemName} ，这个操作不可恢复"))
                        return;

                    this.GetService<ModifyStationInfo>().ExecuteAsync(
                           c => c.DeleteData(data),
                           (result) =>
                           {
                               if (!result.Status)
                               {
                                   AppFramework.Context.ShowError(result.Message, result.Data);
                               }
                               else
                               {
                                   AppFramework.Context.ShowAlert(result.Message, result.Data);
                                   NotificationCenter.Instance.PostNotification(pvDataGrid);
                               }
                           });
                });
        }

        private void LoadStationInfo()
        {
            var sql = new SqlQuery("StationInfo")
                           .Select("StationInfo.StationID, StationInfo.ProductTypeID, ISNULL(ProductType.ProductTypeName,'所有类型') as ProductTypeName , StationInfo.StationCode, StationInfo.StationName")
                           .LeftOuterJoin("ProductType", new SqlExp("StationInfo.ProductTypeID = ProductType.ProductTypeID"))
                           .OrderBy("ProductType.ProductTypeName", true)
                           .OrderBy("StationInfo.StationCode", true);

            if (!string.IsNullOrEmpty(textBox1.Text))
                sql.Where(Exp.Like("StationInfo.StationName", textBox1.Text) |
                    Exp.Like("StationInfo.StationCode", textBox1.Text));

            pvDataGrid.SetColumnName("", "", "产品类型", "工站代码", "工站名称");
            pvDataGrid.BindCommand(
                        Framework.Program.GetDbManager(),
                        sql,
                        20,
                        1);
        }

        private void btQuery_Click(object sender, EventArgs e)
        {
            LoadStationInfo();
        }
    }
}
