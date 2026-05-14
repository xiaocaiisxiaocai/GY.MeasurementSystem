using Incht.BusinessLogic.DomainModel;
using Incht.BusinessLogic.Model;
using Incht.Common.Extensions;
using Incht.MeasurementSystem.Framework.BaseSettings;
using Incht.MeasurementSystem.Framework.Calculate;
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
    public partial class FormSpecInfoModify_AutoCreate : Form
    {
        private Guid classID;
        private SpecInfo specInfo;
        private Action<List<SpecItem>> callback;

        public FormSpecInfoModify_AutoCreate()
        {
            InitializeComponent();
        }
        
        private UserControlTestSystemItem GetTestSystemItemControl(Guid systemID)
        {
            var c = flowLayoutPanel1.Controls.Find(string.Format("testSystemItem_{0:N}", systemID), true).FirstOrDefault();
            return c as UserControlTestSystemItem;
        }

        public void CreateTestSystemItemControls(Guid classID, SpecInfo specInfo, Action<List<SpecItem>> callback = null)
        {
            this.classID = classID;
            this.specInfo = specInfo;
            this.callback = callback;

            var tempSetting = specInfo.TempSetting.Split(",");
            var wls = specInfo.CenterWavelenghs.Split(",").Select(q => q.CastTo(double.MinValue)).ToArray();
            var testSystemGroups = BaseSettingsManager.Get<SystemGroupSetting>().GetTestGroupByProductClass(classID);
            flowLayoutPanel1.Visible = false;
            flowLayoutPanel1.Controls.Clear();
            flowLayoutPanel1.SuspendLayout();
            foreach (var order in testSystemGroups)
            {
                foreach (var testSystem in BaseSettingsManager.Get<SystemGroupSetting>().GetTestItemByGroup(order.TestGroupID))
                {
                    var testSystemItem = new UserControlTestSystemItem()
                    {
                        Name = string.Format("testSystemItem_{0:N}", testSystem.SystemID)
                    };
                    testSystemItem.SetTestSystem(tempSetting, testSystem);
                    flowLayoutPanel1.Controls.Add(testSystemItem);
                    testSystemItem.SendToBack();

                    if (specInfo.SpecItems.Count < 1)
                    {
                        var settingString = FormatDefaultSetting(testSystem.DefaultSetting, wls, specInfo);
                        testSystemItem.SetSetting(settingString);
                        continue;
                    }

                    var testSpecItems = specInfo.SpecItems.Where(q => q.SystemID == testSystem.SystemID).ToList();
                    foreach (var item in testSpecItems)
                    {
                        testSystemItem.SetSetting(item.TestInfo);
                        testSystemItem.SetSpec(Array.IndexOf(tempSetting, item.TestTemp), item.ComputeSetting.FromJsonString<Dictionary<int, ComputeSettingItem>>());
                    }
                }
            }
            flowLayoutPanel1.ResumeLayout();
            flowLayoutPanel1.Visible = true;
        }

        private string FormatDefaultSetting(string setting, double[] wls, SpecInfo specInfo)
        {
            var newSetting = setting;
            var matchs =  setting.Matches(@"\{([^{]*)\}");
            foreach (System.Text.RegularExpressions.Match match in matchs)
            {
                var text = match.Groups[0].Value;
                var tag = match.Groups[1].Value;
                var value = MeasuringManager.GetFormatTag(tag, wls);
                newSetting = newSetting.Replace(text, value);

            }
            return newSetting;
        }
        
        private void GetTestSystemItemControlsSpecItems(List<SpecItem> newSpecItems)
        {
            var tempSetting = specInfo.TempSetting.Split(",");
            var testSystemGroups = BaseSettingsManager.Get<SystemGroupSetting>().GetTestGroupByProductClass(classID);
            var groups = SystemGroupSetting.GroupSystemByTempGroup(testSystemGroups);
            foreach (var group in groups)
            { //规格组
                for (int temp = 0; temp < tempSetting.Length; temp++)
                { //温度
                    var tempstring = tempSetting[temp];
                    if (string.IsNullOrEmpty(tempstring))
                        continue;

                    foreach (var systemGroup in group.Value)
                    {//测试组
                        var list = new List<SpecItem>();
                        foreach (var testSystem in BaseSettingsManager.Get<SystemGroupSetting>().GetTestItemByGroup(systemGroup.TestGroupID))
                        {//测试指标
                            if (testSystem.TemperatureSetting != 0 && temp > 0)
                                continue;

                            var testSystemItemControl = GetTestSystemItemControl(testSystem.SystemID);
                            if (testSystemItemControl == null)
                                continue;

                            var settings = testSystemItemControl.GetSetting();
                            if (settings == null || settings.Length < 1)
                                continue;

                            var specs = testSystemItemControl.GetSpec(temp);
                            if (specs == null)
                                continue;

                            if (specs.Count < 1)
                                continue;

                            foreach (var setting in settings)
                            {
                                if (string.IsNullOrEmpty(setting))
                                    continue;

                                var olditem = specInfo.SpecItems.FirstOrDefault(
                                   q => q.SystemID == testSystem.SystemID &&
                                        q.TestTemp == tempstring &&
                                        q.TestInfo == setting
                                   );

                                if (olditem != null &&
                                    (newSpecItems.Any(q => q.SpecItemID == olditem.SpecItemID) ||
                                    list.Any(q => q.SpecItemID == olditem.SpecItemID)))
                                    olditem = null;

                                list.Add(
                                   new SpecItem()
                                   {
                                       SpecItemID = olditem == null ? Guid.NewGuid() : olditem.SpecItemID,
                                       SeqID = specInfo.SeqID,
                                       SystemID = testSystem.SystemID,
                                       ItemName = MeasuringManager.GetSettingItemName(testSystem.DisplayName, setting, testSystem.PortSetting),
                                       TestTemp = tempstring,
                                       TestInfo = setting,
                                       ComputeSetting = specs.ToJsonString(),
                                       OrderID = list.Count + 1
                                   });
                            }
                        }

                        /*
                        if (systemGroup.TestGroupTestType == "Point" || 
                            systemGroup.TestGroupTestType == "PointPDL" ||
                            systemGroup.TestGroupTestType == "RL")
                        {
                            list.Sort((x, y) =>
                            {
                                var compare = x.TestInfo.CompareTo(y.TestInfo);
                                if (compare == 0)
                                    compare = x.OrderID.CompareTo(y.OrderID);
                                return compare;
                            });
                        }
                        */
                        foreach (var item in list)
                        {
                            item.OrderID = newSpecItems.Count + 1;
                            newSpecItems.Add(item);
                        }

                    }

                }
            }
        }
        

        private void btSave_Click(object sender, EventArgs e)
        {
            var specItem = new List<SpecItem>();
            try
            {
                GetTestSystemItemControlsSpecItems(specItem);
            }
            catch (Exception ex)
            {
                AppFramework.Context.ShowError(ex.Message, "生成失败");
                return;
            }
            if (specItem.Count < 1)
            {
                AppFramework.Context.ShowError("请至少设置一个测试规格项", "生成失败");
                return;
            }
            callback?.Invoke(specItem);
            this.Close();
        }
    }
}
