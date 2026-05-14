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
    public partial class FormUserInfoManage : Form
    {
        public FormUserInfoManage()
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
            LoadUserInfo();
        }

        private void BindingButton()
        {
            pvDataGrid.BindingButtonNoneOrManySelectedAction<Guid>(
                btAdd,
                0,
                (data) =>
                {
                    AppFramework.Context.LoadSubForm<FormUserInfoModify>(
                       true,
                       Size.Empty,
                       Point.Empty,
                       (o, args) =>
                       {
                           var form = o as FormUserInfoModify;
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
                    AppFramework.Context.LoadSubForm<FormUserInfoModify>(
                       true,
                       Size.Empty,
                       Point.Empty,
                       (o, args) =>
                       {
                           var form = o as FormUserInfoModify;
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
                    if (!AppFramework.Context.ShowConfirm($"是否删除选中的 {ModifyUserInfo.ItemName} ，这个操作不可恢复"))
                        return;

                    this.GetService<ModifyUserInfo>().ExecuteAsync(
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

        private void LoadUserInfo()
        {
            var sql = new SqlQuery("UserInfo")
                         .Select("UserID, UserName, TrueName, Remark, LastLogin, CreateTime")
                         .OrderBy("UserName", true);

            if (!string.IsNullOrEmpty(textBox1.Text))
                sql.Where(Exp.Like("UserName", textBox1.Text) |
                    Exp.Like("TrueName", textBox1.Text));

            pvDataGrid.SetColumnName("", "用户名", "姓名", "备注", "最后登陆", "创建时间");
            pvDataGrid.BindCommand(
                        Framework.Program.GetDbManager(),
                        sql,
                        20,
                        1);
        }

    }
}
