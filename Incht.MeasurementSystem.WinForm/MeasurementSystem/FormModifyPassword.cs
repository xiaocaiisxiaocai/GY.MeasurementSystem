using Incht.BusinessLogic.Controller;
using Incht.BusinessLogic.ViewModel;
using Incht.Windows;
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
    public partial class FormModifyPassword : Form
    {
        private ViewModel<ModifyPasswordModel> vm;
        public FormModifyPassword()
        {
            InitializeComponent();
            vm = ViewModel<ModifyPasswordModel>.Create();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            vm.Render(panelContent, new Padding(0, 15, 15, 0), "100%", true);
        }

        private void btSave_Click(object sender, EventArgs e)
        {
            var validate = vm.Validate();
            if (validate.HasError)
            {
                validate.ShowErrorMessage("保存失败");
                return;
            }
            if (vm.Model.NewPassword != vm.Model.NewPassword2)
            {
                AppFramework.Context.ShowError("保存失败", "新密码与确认密码不同。");
                return;
            }

            this.GetService<SystemController>().ExecuteAsync(
              c => c.ModifyPassWord(vm.Model.OldPassword, vm.Model.NewPassword),
              (result) =>
              {
                  if (!result.Status)
                  {
                      AppFramework.Context.ShowError(result.Message, result.Data);
                  }
                  else
                  {
                      AppFramework.Context.ShowAlert(result.Message, result.Data);
                      this.Close();
                  }
              });
        }
    }
}
