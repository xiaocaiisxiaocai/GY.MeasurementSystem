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

namespace Incht.WinForm.Framework
{
    public partial class FormLicensing : Form
    {
        private ViewModel<LicensingModel> vm;
        public FormLicensing()
        {
            InitializeComponent();
            vm = ViewModel<LicensingModel>.Create();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (Program.SystemData == null)
                return;

            vm.Model.MachineCode = Program.SystemData.MachineCode;
            vm.Model.License = "";
            if (Program.SystemData.SecretData != null)
            {
                vm.Model.FtpServer = Program.SystemData.SecretData.Ftp.Server;
                vm.Model.FtpPort = Program.SystemData.SecretData.Ftp.Port;
                vm.Model.FtpUserName = Program.SystemData.SecretData.Ftp.UserID;
                vm.Model.FtpPassword = Program.SystemData.SecretData.Ftp.Password;
                vm.Model.SaveDataType = (int)Program.SystemData.SecretData.DataType;
            }
            else
            {
                vm.Model.FtpServer = "127.0.0.1";
                vm.Model.FtpPort = 21;
                vm.Model.FtpUserName = "ftp";
                vm.Model.FtpPassword = "ftp";
                vm.Model.SaveDataType = 0;
            }

            if (Program.SystemData.SecretData != null && Program.SystemData.SecretData.Database != null && Program.SystemData.SecretData.Database.ContainsKey(BusinessLogic.DbClientType.MsSql))
            {
                vm.Model.Provider = Program.SystemData.SecretData.Database[BusinessLogic.DbClientType.MsSql].Provider;
                vm.Model.ConnectionString = Program.SystemData.SecretData.Database[BusinessLogic.DbClientType.MsSql].ConnectionString;
            }
            else
            {
                vm.Model.Provider = "System.Data.SqlClient";
                vm.Model.ConnectionString = "";
            }

            var source = new Dictionary<int, string>()
            {
                { 0, "本地文件 - 仅可以在本机查询数据"},
                { 1, "SQL数据库"},
                { 2, "文件服务器"}
            };

            lbSaveType.BindingDataSource(source);
            
            vm.LabelFor(label1, m => m.MachineCode);
            vm.EditorFor(tbMachineCode, m => m.MachineCode, c => c.Text);
            vm.LabelFor(label7, m => m.License);
            vm.EditorFor(tbLicense, m => m.License, c => c.Text);
            vm.LabelFor(label2, m => m.ConnectionString);
            vm.EditorFor(tbConnectionString, m => m.ConnectionString, c => c.Text);
            vm.LabelFor(label6, m => m.ConnectionStringDemo);
            vm.EditorFor(tbDemo, m => m.ConnectionStringDemo, c => c.Text);
            vm.LabelFor(label8, m => m.SaveDataType);
            vm.EditorFor(lbSaveType, m => m.SaveDataType, c => c.SelectedValue);
            vm.LabelFor(label3, m => m.FtpServer);
            vm.EditorFor(tbFtpServer, m => m.FtpServer, c => c.Text);
            vm.LabelFor(label9, m => m.FtpPort);
            vm.EditorFor(tbFtpPort, m => m.FtpPort, c => c.Text);
            vm.LabelFor(label4, m => m.FtpUserName);
            vm.EditorFor(tbFtpUser, m => m.FtpUserName, c => c.Text);
            vm.LabelFor(label5, m => m.FtpPassword);
            vm.EditorFor(tbFtpPassword, m => m.FtpPassword, c => c.Text);
        }

        private void btOK_Click(object sender, EventArgs e)
        {
            var validate = vm.Validate();
            if (validate.HasError)
            {
                validate.ShowErrorMessage("授权错误");
                return;
            }
            
            this.GetService<SystemController>().ExecuteAsync(
                c => c.SaveLicense(Program.SystemData.Token, vm.Model),
                (result) =>
                {
                    if (!result.Status)
                    {
                        AppFramework.Context.ShowError(result.Message, "授权失败");
                    }
                    else
                    {
                        var v = WebBrowserFeatures.GetBrowserVersion();
                        WebBrowserFeatures.SetWebBrowserFeatures(v);

                        AppFramework.Context.ShowAlert("授权成功，需要重启软件系统生效", "授权成功");
                        AppFramework.Exit();
                    }
                });
        }
    }
}
