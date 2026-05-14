using Incht.BusinessLogic.Controller;
using Incht.BusinessLogic.ViewModel;
using Incht.Windows.FontImages;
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
    public partial class FormLogin : Form
    {
        private ViewModel<LoginModel> vm;
        public FormLogin()
        {
            InitializeComponent();
            vm = ViewModel<LoginModel>.Create();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            pictureBox1.Image = FontAwesome.GetFontAwesomeImage(FontAwesomeType.FA_KEY, 200, Color.SkyBlue);

            vm.Model.IsPersistent = false;
            vm.LabelFor(label1, m => m.UserName);
            vm.EditorFor(tbUserName, m => m.UserName, c => c.Text);
            vm.LabelFor(label2, m => m.Password);
            vm.EditorFor(tbPassword, m => m.Password, c => c.Text);
        }

        private void btLogin_Click(object sender, EventArgs e)
        {
            var validate = vm.Validate();
            if (validate.HasError)
            {
                validate.ShowErrorMessage("登陆失败");
                return;
            }

            this.GetService<SystemController>().ExecuteAsync(
            c => c.Login(vm.Model),
            (result) =>
            {
                if (!result.Status)
                {
                    AppFramework.Context.ShowError(result.Message, "登陆失败");
                }
                else
                {
                    AppFramework.Context.GetMainForm<Framework.FormMain>().SetUserName(vm.Model.UserName);
                    //AppFramework.Context.ShowAlert("登陆成功", "登陆成功");
                    this.Close();
                }
            });
        }
    }
}
