using Incht.BusinessLogic;
using Incht.BusinessLogic.Controller;
using Incht.Data.Sql;
using Incht.MeasurementSystem.Framework.BaseSettings;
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
    public partial class FormResultSettingManage : Form
    {
        public FormResultSettingManage()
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
            LoadResultSetting();
        }

        private void BindingButton()
        {
            pvDataGrid.BindingButtonNoneOrManySelectedAction<int>(
              btAdd,
              0,
              (data) =>
              {
                  AppFramework.Context.LoadSubForm<FormResultSettingModify>(
                     true,
                     Size.Empty,
                     Point.Empty,
                     (o, args) =>
                     {
                         var form = o as FormResultSettingModify;
                         form.LoadData(int.MinValue, int.MinValue, () =>
                         {
                             NotificationCenter.Instance.PostNotification(pvDataGrid);
                             BaseSettingsManager.Clear<ResultSettings>();
                             form.Close();
                         });
                     });
              });

            pvDataGrid.BindingButtonOneSelectedAction<int>(
                btModify,
                0,
                (data) =>
                {
                    AppFramework.Context.LoadSubForm<FormResultSettingModify>(
                       true,
                       Size.Empty,
                       Point.Empty,
                       (o, args) =>
                       {
                           var form = o as FormResultSettingModify;
                           form.LoadData(data, int.MinValue, () =>
                           {
                               NotificationCenter.Instance.PostNotification(pvDataGrid);
                               BaseSettingsManager.Clear<ResultSettings>();
                               form.Close();
                           });
                       });
                },
                true);


            pvDataGrid.BindingButtonManySelectedAction<int>(
                btDelete,
                0,
                (data) =>
                {
                    if (data.Contains(-1) || data.Contains(0) || data.Contains(1))
                    {
                        AppFramework.Context.ShowError("不能删除默认的结果分级");
                        return;
                    }
                    if (!AppFramework.Context.ShowConfirm($"是否删除选中的 {ModifyResultSetting.ItemName} ，这个操作不可恢复"))
                        return;

                    this.GetService<ModifyResultSetting>().ExecuteAsync(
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
                                   BaseSettingsManager.Clear<ResultSettings>();
                               }
                           });
                });
        }

        private void LoadResultSetting()
        {
            var sql = new SqlQuery("ResultSetting")
                           .Select("ResultID")
                           .Select("ResultType")
                           .Select("ResultName")
                           .Select("ResultText")
                           .OrderBy("ResultID", true);

            pvDataGrid.SetColumnName("结果ID", "结果类型", "结果名称", "提示文本");
            pvDataGrid.BindCommand(
                        Framework.Program.GetDbManager(),
                        sql,
                        20,
                        1);
        }

        private void btQuery_Click(object sender, EventArgs e)
        {
            LoadResultSetting();
        }
    }
}
