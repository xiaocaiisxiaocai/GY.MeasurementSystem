using Incht.BusinessLogic.Controller;
using Incht.BusinessLogic.ViewModel;
using Incht.Windows.Identity;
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
    public partial class FormUserInfoModify : Form
    {
        private ViewModel<UserInfoModifyModel> vm;
        private Action callback;
        private readonly List<IRole> roles; 
        public FormUserInfoModify()
        {
            InitializeComponent();
            vm = ViewModel<UserInfoModifyModel>.Create();
            roles = new List<IRole>(RoleManager.GetRoles());
        }

        public void LoadData(Guid pUserID, Guid pParentID, Action cback = null)
        {
            this.GetService<ModifyUserInfo>().ExecuteAsync(
               c => c.GetData(pUserID),
               (result) =>
               {
                   if (!result.Status)
                   {
                       AppFramework.Context.ShowError(result.Message);
                       this.Close();
                       return;
                   }

                    //设置窗体标题
                   if (pUserID == Guid.Empty)
                   {
                       this.Text = $"添加{ModifyUserInfo.ItemName}";
                   }
                   else
                   {
                       this.Tag = pUserID;
                       this.Text = $"修改{ModifyUserInfo.ItemName} - {result.Data.UserName}";
                   }

                   callback = cback;

                   vm.Model.UserID = result.Data.UserID;
                   vm.Model.UserName = result.Data.UserName;
                   vm.Model.TrueName = result.Data.TrueName;
                   //vm.Model.Password = result.Data.Password;
                   vm.Model.Remark = result.Data.Remark;
                   vm.Render(panelContent, new Padding(0, 15, 15, 0), "100%", true, null, (name,control)=> {
                       if (pUserID != Guid.Empty && name == "UserName")
                           control.Enabled = false;
                   });

                   foreach (var item in roles)
                   {
                       var checkBox = new CheckBox()
                       {
                           Name = string.Format("check_{0}", item.RoleID),
                           Checked = result.Data.Purview.Any(q=>q.RoleID == item.RoleID),
                           Text = item.RoleName,
                           Tag = item.RoleID
                       };

                       if(!RoleManager.RoleValidation(item.RoleID).Succeeded)
                            checkBox.Enabled = false;

                       flowLayoutPanel1.Controls.Add(checkBox);
                   }
               });
        }

        private void btSave_Click(object sender, EventArgs e)
        {
            if (this.Tag != null && string.IsNullOrEmpty(vm.Model.Password))
            {
                vm.Model.Password = vm.Model.UserID.ToString();
            }
            var validate = vm.Validate();
            if (validate.HasError)
            {
                validate.ShowErrorMessage("保存失败");
                return;
            }
            
            var userRoles = new List<Guid>();

            foreach (var item in roles)
            {
                var c = flowLayoutPanel1.Controls.Find(string.Format("check_{0}", item.RoleID), false).FirstOrDefault();
                if (c == null)
                    continue;

                var cb = c as CheckBox;
                if (cb == null || !cb.Checked)
                    continue;

                userRoles.Add(item.RoleID);
            }

            this.GetService<ModifyUserInfo>().ExecuteAsync(
               c => c.SetData(vm.Model, userRoles),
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
