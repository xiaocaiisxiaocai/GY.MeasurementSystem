using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Incht.MeasurementSystem.Framework.Calculate;
using Incht.MeasurementSystem.Framework.BaseSettings;
using Incht.BusinessLogic.Model;
using Incht.Windows;

namespace Incht.WinForm.MeasurementSystem
{
    public partial class UserControlTestSystemItem : UserControl
    {
        public string[] TempSetting { private set; get; }
        public BusinessLogic.DomainModel.TestSystem BindingTestSystem {private set; get; }

        public UserControlTestSystemItem()
        {
            InitializeComponent();
        }

        public void SetTestSystem(string[] temps, BusinessLogic.DomainModel.TestSystem testSystem)
        {
            TempSetting = temps;
            BindingTestSystem = testSystem;

            if (TempSetting == null || BindingTestSystem == null)
                return;

            gbPanel.Text = $"{BindingTestSystem.SystemName}设置";
            if (BindingTestSystem.PortSetting > 0)
                gbPanel.Text += $" (Port{BindingTestSystem.PortSetting})";
            else if (BindingTestSystem.PortSetting < 0)
                gbPanel.Text += $" (In{-1 * BindingTestSystem.PortSetting})";

            cbSpec.ValueMember = "Key";
            cbSpec.DisplayMember = "Value";
            cbSpec.DataSource = new BindingCollection<KeyValuePair<string, string>>(OperatorManager.GetComputeDataSource());
            cbSpec.Text = BindingTestSystem.DefaultComputeSign;
            //tbSetting.Text = BindingTestSystem.DefaultSetting;

            CreateTestSystemItemEditor();
        }

        private void CreateTestSystemItemEditor()
        {
            var r = 0;
            foreach (var resultitem in BaseSettingsManager.Get<ResultSettings>().NeedSettingResult)
            {
                for (int i = 0; i < TempSetting.Length; i++)
                {
                    if ((resultitem.ResultType == 3 || BindingTestSystem.TemperatureSetting == 1) && i > 0)
                        continue;

                    var temp = TempSetting[i];
                    if (string.IsNullOrEmpty(temp))
                        continue;

                    var lbSpec = new Label()
                    {
                        Name = string.Format("lbSpec{0}_t{1}", resultitem.ResultID, i),
                        AutoSize = true,
                        Location = new Point(320 + 115 * i, 22 + 45 * r),
                        Text = resultitem.ResultType == 3 ? resultitem.ResultName : string.Format("{0}{1}", resultitem.ResultName, TempSetting.Length > 1 ? "(" + temp + "℃)" : "")
                    };
                    var tbSpec = new TextBox()
                    {
                        Name = string.Format("tbSpec{0}_t{1}", resultitem.ResultID, i),
                        Size = new Size(100, 21),
                        Location = new Point(320 + 115 * i, 40 + 45 * r),
                    };
                    gbPanel.Controls.Add(lbSpec);
                    gbPanel.Controls.Add(tbSpec);
                }
                r++;
            }
        }

        public string[] GetSetting(bool withCheck = true)
        {
            var settings = MeasuringManager.GetSettings(tbSetting.Text);
            if (!withCheck)
                return settings;

            foreach (var setting in settings)
            {
                var errorString = string.Empty;
                if (!MeasuringManager.CheckSetting(BindingTestSystem.SystemTypeID, setting, out errorString))
                {
                    tbSetting.Focus();
                    throw new Exception(string.Format("{0} 设置 {1} 格式错误,\r\n{2},请检查设置。", BindingTestSystem.SystemName, setting, errorString));
                }
            }
            return settings;
        }
        
        public void SetSetting(string setting)
        {
            var testSetting = MeasuringManager.GetSettings(tbSetting.Text).ToList();
            if (!testSetting.Exists(q => q.IndexOf(setting, StringComparison.OrdinalIgnoreCase) != -1))
            {
                testSetting.Add(setting);
            }
            tbSetting.Text = string.Join(",", testSetting);
        }

        public Dictionary<int, ComputeSettingItem> GetSpec(int temp)
        {
            var result = new Dictionary<int, ComputeSettingItem>();

            if (temp < 0 || temp > TempSetting.Length)
            {
                throw new Exception("温度设置错误");
            }

            var tempString = TempSetting[temp];
            if (string.IsNullOrEmpty(tempString))
                return result;

            if (cbNoCheck.Checked)
            {
                foreach (var resultitem in BaseSettingsManager.Get<ResultSettings>().NeedSettingResult)
                {
                    var tbSpec = GetSpecTextBox(resultitem.ResultID, temp);

                    result[resultitem.ResultID] = new ComputeSettingItem()
                    {
                        ComputeSign = "≥,≤",
                        ComputeValue = "-10086,10086"
                    };
                }

                return result;

            }

            foreach (var resultitem in BaseSettingsManager.Get<ResultSettings>().NeedSettingResult)
            {
                var tbSpec = GetSpecTextBox(resultitem.ResultID, temp);

                if (resultitem.ResultType == 1 && (tbSpec == null || string.IsNullOrEmpty(tbSpec.Text)))
                {
                    return new Dictionary<int, ComputeSettingItem>();
                }
                var spec = cbSpec.SelectedValue;
                if (spec == null)
                {
                    cbSpec.Focus();
                    throw new Exception("请选择计算符号");
                }
                if (tbSpec != null && !string.IsNullOrEmpty(tbSpec.Text))
                {
                    var specCompute = OperatorManager.GetOperator(spec.ToString());
                    if (!specCompute.Validation(tbSpec.Text))
                    {
                        tbSpec.Focus();
                        throw new Exception(string.Format("{0} 规格设置 {1} 格式错误,请检查。", BindingTestSystem.SystemName, tbSpec.Text));
                    }
                }
                result[resultitem.ResultID] = new ComputeSettingItem()
                {
                    ComputeSign = spec.ToString(),
                    ComputeValue = tbSpec == null ? "" : tbSpec.Text
                };
            }

            return result;
        }

        public void SetSpec(int temp, Dictionary<int, ComputeSettingItem> data)
        {
            if (temp < 0 || temp > TempSetting.Length)
                return;
            var tempString = TempSetting[temp];
            if (string.IsNullOrEmpty(tempString))
                return;

            foreach (var item in data)
            {
                if (string.IsNullOrEmpty(item.Value.ComputeValue))
                    continue;

                var tbSpec = GetSpecTextBox(item.Key, temp);
                if (tbSpec == null)
                    continue;

                if (item.Value.ComputeSign == "≥,≤" &&
                    item.Value.ComputeValue == "-10086,10086")
                {
                    cbNoCheck.Checked = true;
                }
                else
                {
                    cbSpec.Text = item.Value.ComputeSign;
                    tbSpec.Text = item.Value.ComputeValue;
                }
            }
        }

        private TextBox GetSpecTextBox(int resultID, int temp)
        {
            var c = this.gbPanel.Controls.Find(string.Format("tbSpec{0}_t{1}", resultID, temp), true).FirstOrDefault();
            return c == null ? default(TextBox) : (c as TextBox);
        }

        private void cbNoCheck_CheckedChanged(object sender, EventArgs e)
        {
            foreach (var resultitem in BaseSettingsManager.Get<ResultSettings>().NeedSettingResult)
            {
                for (int i = 0; i < TempSetting.Length; i++)
                {
                    cbSpec.Enabled = !cbNoCheck.Checked;
                    var tbSpec = GetSpecTextBox(resultitem.ResultID, i);
                    if (tbSpec != null)
                        tbSpec.Enabled = !cbNoCheck.Checked;
                }

            }
        }
    }
}
