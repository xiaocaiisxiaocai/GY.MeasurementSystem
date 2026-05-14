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
    public partial class FormSpecInfoManage : Form
    {
        public FormSpecInfoManage()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            btAdd.Image = StaticImage.ManageAdd;
            btModify.Image = StaticImage.ManageModify;
            btCopy.Image = StaticImage.ManageCopy;
            btDelete.Image = StaticImage.ManageDelete;
            btQuery.Image = StaticImage.ManageSearch;
            btAudit.Image = StaticImage.ManageCheck;

            NotificationCenter.Instance.AddNotification(pvDataGrid, pvDataGrid.ReloadData_EventHandler);
            BindingButton();
            LoadSpecInfo();
        }

        private void BindingButton()
        {
            pvDataGrid.BindingButtonNoneOrManySelectedAction<Guid>(
              btAdd,
              0,
              (data) =>
              {
                  AppFramework.Context.LoadSubForm<FormSpecInfoModify>(
                     true,
                     Size.Empty,
                     Point.Empty,
                     (o, args) =>
                     {
                         var form = o as FormSpecInfoModify;
                         form.LoadData(false, Guid.Empty, Guid.Empty, () =>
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
                    AppFramework.Context.LoadSubForm<FormSpecInfoModify>(
                       true,
                       Size.Empty,
                       Point.Empty,
                       (o, args) =>
                       {
                           var form = o as FormSpecInfoModify;
                         form.LoadData(false, data, Guid.Empty, () =>
                           {
                               NotificationCenter.Instance.PostNotification(pvDataGrid);
                               form.Close();
                           });
                       });
                },
                true);

            pvDataGrid.BindingButtonOneSelectedAction<Guid>(
                btCopy,
                0,
                (data) =>
                {
                    AppFramework.Context.LoadSubForm<FormSpecInfoModify>(
                       true,
                       Size.Empty,
                       Point.Empty,
                       (o, args) =>
                       {
                           var form = o as FormSpecInfoModify;
                           form.LoadData(true, data, Guid.Empty, () =>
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
                    if (!AppFramework.Context.ShowConfirm($"是否删除选中的 {ModifySpecInfo.ItemName} ，这个操作不可恢复"))
                        return;

                    this.GetService<ModifySpecInfo>().ExecuteAsync(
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

            if (Framework.Program.SystemData.Setting.Profile.EnabledAudit &&
                Windows.Identity.RoleManager.RoleValidation("1CC6E9F2-F381-4EF3-B292-5B34FDB1BB76").Succeeded)
            {
                pvDataGrid.BindingButtonOneSelectedAction<Guid>(
                   btAudit,
                   0,
                   (data) =>
                   {
                      
                       var status =  pvDataGrid.GetSelectedValue<int>(4);

                       if (status == 1)
                       {
                           if (!AppFramework.Context.ShowConfirm($"是否将选中 {ModifySpecInfo.ItemName} 取消审核, 作业时候将看不到这个规格"))
                               return;
                       }
                       else
                       {
                           if (!AppFramework.Context.ShowConfirm($"是否通过审核选中 {ModifySpecInfo.ItemName}"))
                               return;
                       }

                       this.GetService<ModifySpecInfo>().ExecuteAsync(
                           c => c.AuditData(data, status == 1 ? false : true),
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
            else
                btAudit.Enabled = false;
           
        }

        private void LoadSpecInfo()
        {
            var sql = new SqlQuery("SpecInfo")
            .Select("SpecInfo.SeqID")
            .Select("SpecInfo.SeqName")
            .Select("REPLACE(REPLACE(SpecInfo.SeqData,'{\"SpecName\":\"',''),'\"}','') as data")
            .Select("SpecInfo.SeqVersion")
            .Select("SpecInfo.SeqStatus")
            .Select("CASE WHEN SpecInfo.SeqStatus = 1 THEN '已审核' ELSE '未审核' END as AsSeqStatus")
            .Select("SpecInfo.CenterWavelenghs")
            .Select("ISNULL(StationInfo.StationName, '产品规格已删除') as AsStationName")
            .Select("ISNULL(ProductInfo.ProductName, '产品信息已经删除') as AsProductName")
            .Select("SpecInfo.CreateTime")
            .Select("SpecInfo.UpdateTime")
            .LeftOuterJoin("ProductInfo", new SqlExp("SpecInfo.ProductID = ProductInfo.ProductID"))
            .LeftOuterJoin("StationInfo", new SqlExp("SpecInfo.StationID = StationInfo.StationID"))
            .OrderBy("SpecInfo.SeqName", true);

            if (!string.IsNullOrEmpty(textBox1.Text))
            {
                sql.Where(Exp.Like("SpecInfo.SeqName", textBox1.Text));
            }

            pvDataGrid.SetColumnName("", "测试规格", "", "版本", "", "状态", "工作波长","产品规格", "产品信息", "创建时间", "修改时间");
            pvDataGrid.BindCommand(
                        Framework.Program.GetDbManager(),
                        sql,
                        20,
                        1);
        }

        private void btQuery_Click(object sender, EventArgs e)
        {
            LoadSpecInfo();
        }

    }
}

