using Incht.BusinessLogic;
using Incht.BusinessLogic.Controller;
using Incht.Data.Sql;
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
    public partial class FormSpecItemManage : Form
    {
        public FormSpecItemManage()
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
            LoadSpecItem();
        }

        private void BindingButton()
        {
            pvDataGrid.BindingButtonNoneOrManySelectedAction<Guid>(
              btAdd,
              0,
              (data) =>
              {
                  
              });

            pvDataGrid.BindingButtonOneSelectedAction<Guid>(
                btModify,
                0,
                (data) =>
                {
                    
                },
                true);


            pvDataGrid.BindingButtonManySelectedAction<Guid>(
                btDelete,
                0,
                (data) =>
                {
                    if (!AppFramework.Context.ShowConfirm($"是否删除选中的 {ModifySpecItem.ItemName} ，这个操作不可恢复"))
                        return;

                    this.GetService<ModifySpecItem>().ExecuteAsync(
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

        private void LoadSpecItem()
        {
            var sql = new SqlQuery("SpecItem")
                           .Select("SpecItemID")
                           .Select("SeqID")
                           .Select("SystemID")
                           .Select("ItemName")
                           .Select("TestTemp")
                           .Select("TestInfo")
                           .Select("ComputeSetting")
                           .Select("OrderID")
                           .OrderBy("SpecItemID", true);

            pvDataGrid.SetColumnName("");
            pvDataGrid.BindCommand(
                        Framework.Program.GetDbManager(),
                        sql,
                        20,
                        1);
        }

        private void btQuery_Click(object sender, EventArgs e)
        {
            LoadSpecItem();
        }
    }
}

