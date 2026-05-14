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

namespace Incht.WinForm.PointTestSystem
{
    public partial class FormSystemSetting : Form
    {
        private ViewModel<SystemSettingModel> vm;
        public FormSystemSetting()
        {
            InitializeComponent();
            vm = ViewModel<SystemSettingModel>.Create();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);


            var ds = new BindingList<KeyValuePair<int, string>>();
            ds.Add(new KeyValuePair<int, string>(0, "不启用"));
            ds.Add(new KeyValuePair<int, string>(1, "进行提示"));
            comboBox1.BindingDataSource(ds);

            var ds2 = new BindingList<KeyValuePair<int, string>>();
            ds2.Add(new KeyValuePair<int, string>(1, "最大值"));
            ds2.Add(new KeyValuePair<int, string>(2, "最小值"));
            ds2.Add(new KeyValuePair<int, string>(3, "平均值"));
            comboBox2.BindingDataSource(ds2);

            var ds3 = new BindingList<KeyValuePair<int, string>>();
            ds3.Add(new KeyValuePair<int, string>(0, "继续测试"));
            ds3.Add(new KeyValuePair<int, string>(1, "提示框"));
            ds3.Add(new KeyValuePair<int, string>(2, "直接停止测试"));
            comboBox3.BindingDataSource(ds3);

            var profile = Framework.Program.SystemData.Setting.Profile;
            vm.Model.AppTitle = profile.AppTitle;
            vm.Model.CustomerName = profile.CustomerName;
            vm.Model.CustomerLogo = profile.CustomerLogo;
            vm.Model.RetrunLosssTime = profile.RetrunLosssTime;
            vm.Model.RetrunLosssCompensation = profile.RetrunLosssCompensation;
            vm.Model.ReferencesTimeOut = profile.ReferencesTimeOut;
            vm.Model.CompensationRange = profile.CompensationRange;
            vm.Model.CheckOpticalSource = profile.CheckOpticalSource;
            vm.Model.OpticalSourceThreshold = profile.OpticalSourceThreshold;
            vm.Model.CheckInsertionLoss = profile.CheckInsertionLoss;
            vm.Model.InsertionLossThreshold = profile.InsertionLossThreshold;
            vm.Model.DuplicationCheckType = profile.DuplicationCheckType;
            vm.Model.EnabledAudit = profile.EnabledAudit;
            vm.Model.TemperatureSetting1 = profile.TemperatureSetting[0];
            vm.Model.TemperatureSetting2 = profile.TemperatureSetting[1];
            vm.Model.TemperatureSetting3 = profile.TemperatureSetting[2];
            vm.Model.TestFailTreatmentType = profile.TestFailTreatmentType;
            vm.Model.CalculateILType = profile.CalculateILType;
            vm.Model.ExtraLosssCompensation = profile.ExtraLosssCompensation;

            vm.EditorFor(numericUpDown1, m => m.ReferencesTimeOut, c => c.Value);
            vm.EditorFor(checkBox2, m => m.CheckOpticalSource, c => c.Checked);
            vm.EditorFor(numericUpDown4, m => m.OpticalSourceThreshold, c => c.Value);
            vm.EditorFor(checkBox1, m => m.CheckInsertionLoss, c => c.Checked);
            vm.EditorFor(numericUpDown5, m => m.InsertionLossThreshold, c => c.Value);
            vm.EditorFor(comboBox1, m => m.DuplicationCheckType, c => c.SelectedValue);
            vm.EditorFor(checkBox3, m => m.EnabledAudit, c => c.Checked);
            vm.EditorFor(numericUpDown3, m => m.TemperatureSetting1, c => c.Value);
            vm.EditorFor(numericUpDown9, m => m.TemperatureSetting2, c => c.Value);
            vm.EditorFor(numericUpDown10, m => m.TemperatureSetting3, c => c.Value);
            vm.EditorFor(comboBox2, m => m.CalculateILType, c => c.SelectedValue);
            vm.EditorFor(comboBox3, m => m.TestFailTreatmentType, c => c.SelectedValue);
            vm.EditorFor(numericUpDown6, m => m.ExtraLosssCompensation, c => c.Value);

        }

        private void btSave_Click(object sender, EventArgs e)
        {
            var validate = vm.Validate();
            if (validate.HasError)
            {
                validate.ShowErrorMessage("保存失败");
                return;
            }

            var profile = Framework.Program.SystemData.Setting.Profile;
            profile.AppTitle = vm.Model.AppTitle;
            profile.CustomerName = vm.Model.CustomerName;
            profile.CustomerLogo = vm.Model.CustomerLogo;
            profile.RetrunLosssTime = vm.Model.RetrunLosssTime;
            profile.RetrunLosssCompensation = vm.Model.RetrunLosssCompensation;
            profile.ReferencesTimeOut = vm.Model.ReferencesTimeOut;
            profile.CompensationRange = vm.Model.CompensationRange;
            profile.CheckOpticalSource = vm.Model.CheckOpticalSource;
            profile.OpticalSourceThreshold = vm.Model.OpticalSourceThreshold;
            profile.CheckInsertionLoss = vm.Model.CheckInsertionLoss;
            profile.InsertionLossThreshold = vm.Model.InsertionLossThreshold;
            profile.DuplicationCheckType = vm.Model.DuplicationCheckType;
            profile.EnabledAudit = vm.Model.EnabledAudit;
            profile.TemperatureSetting[0] = vm.Model.TemperatureSetting1;
            profile.TemperatureSetting[1] = vm.Model.TemperatureSetting2;
            profile.TemperatureSetting[2] = vm.Model.TemperatureSetting3;
            profile.TestFailTreatmentType = vm.Model.TestFailTreatmentType;
            profile.CalculateILType = vm.Model.CalculateILType;
            profile.ExtraLosssCompensation = vm.Model.ExtraLosssCompensation;


            Framework.Program.SystemData.Setting.Save();
            AppFramework.Context.ShowAlert("保存成功");
            this.Close();
        }
    }
}
