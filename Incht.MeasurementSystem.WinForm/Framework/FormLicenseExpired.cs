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

namespace Incht.WinForm.Framework
{
    public partial class FormLicenseExpired : Form
    {
        private ViewModel<LicenseExpiredModel> vm;
        public FormLicenseExpired()
        {
            InitializeComponent();
            vm = ViewModel<LicenseExpiredModel>.Create();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (Program.SystemData == null)
                return;

            vm.Model.MachineCode = Program.SystemData.MachineCode;
            vm.Model.License = "";


            vm.LabelFor(label1, m => m.MachineCode);
            vm.EditorFor(tbMachineCode, m => m.MachineCode, c => c.Text);
            vm.LabelFor(label2, m => m.License);
            vm.EditorFor(tbLicense, m => m.License, c => c.Text);
        }

        private void btEnter_Click(object sender, EventArgs e)
        {
            var validate = vm.Validate();
            if (validate.HasError)
            {
                validate.ShowErrorMessage("授权错误");
                return;
            }

            this.GetService<SystemController>().ExecuteAsync(
               c => c.SaveExpirationDate(Program.SystemData.Token, vm.Model),
               (result) =>
               {
                   if (!result.Status)
                   {
                       AppFramework.Context.ShowError(result.Message, "授权失败");
                   }
                   else
                   {
                       AppFramework.Context.ShowAlert("授权成功，需要重启软件系统生效", "授权成功");
                       AppFramework.Exit();
                   }
               });
        }
    }
}
