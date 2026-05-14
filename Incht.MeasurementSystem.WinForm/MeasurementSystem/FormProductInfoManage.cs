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
    public partial class FormProductInfoManage : Form
    {
        public FormProductInfoManage()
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
            LoadProductInfo();
        }

        private void BindingButton()
        {
            pvDataGrid.BindingButtonNoneOrManySelectedAction<Guid>(
              btAdd,
              0,
              (data) =>
              {
                  AppFramework.Context.LoadSubForm<FormProductInfoModify>(
                     true,
                     Size.Empty,
                     Point.Empty,
                     (o, args) =>
                     {
                         var form = o as FormProductInfoModify;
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
                    AppFramework.Context.LoadSubForm<FormProductInfoModify>(
                       true,
                       Size.Empty,
                       Point.Empty,
                       (o, args) =>
                       {
                           var form = o as FormProductInfoModify;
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
                    if (!AppFramework.Context.ShowConfirm($"是否删除选中的 {ModifyProductInfo.ItemName} ，这个操作不可恢复"))
                        return;

                    this.GetService<ModifyProductInfo>().ExecuteAsync(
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

        private void LoadProductInfo()
        {
            var sql = new SqlQuery("ProductInfo")
                           .Select("ProductInfo.ProductID, ProductInfo.ProductTypeID, ProductInfo.ProductClassID, ISNULL(ProductType.ProductTypeName,'所有类型') as ProductTypeName,ISNULL(ProductClass.ProductClassName,'所有规格') as ProductClassName , ProductInfo.ProductCode, ProductInfo.ProductName")
                           .LeftOuterJoin("ProductType", new SqlExp("ProductInfo.ProductTypeID = ProductType.ProductTypeID"))
                           .LeftOuterJoin("ProductClass", new SqlExp("ProductInfo.ProductClassID = ProductClass.ProductClassID"))
                           .OrderBy("ProductType.ProductTypeName", true)
                           .OrderBy("ProductInfo.ProductCode", true);

            if (!string.IsNullOrEmpty(textBox1.Text))
                sql.Where(Exp.Like("ProductInfo.ProductName", textBox1.Text) |
                    Exp.Like("ProductInfo.ProductCode", textBox1.Text));

            pvDataGrid.SetColumnName("","", "", "产品类型", "产品规格", "产品代码","产品名称");
            pvDataGrid.BindCommand(
                        Framework.Program.GetDbManager(),
                        sql,
                        20,
                        1);
        }

        private void btQuery_Click(object sender, EventArgs e)
        {
            LoadProductInfo();
        }
    }
}

