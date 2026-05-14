using Incht.BusinessLogic;
using Incht.BusinessLogic.Controller;
using Incht.Common.Extensions;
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
    public partial class FormProductTypeManage : Form
    {
        private Guid selectedProductType = Guid.Empty;
        private Guid selectedProductClass = Guid.Empty;
        private Guid selectedTestGroup = Guid.Empty;
        
        public FormProductTypeManage()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            NotificationCenter.Instance.AddNotification(pvProductType, pvProductType.ReloadData_EventHandler);
            NotificationCenter.Instance.AddNotification(pvTestGroup, pvTestGroup.ReloadData_EventHandler);
            NotificationCenter.Instance.AddNotification(pvTestItem, pvTestItem.ReloadData_EventHandler);

          
            btAddType.Image = StaticImage.ManageAdd;
            btModifyType.Image = StaticImage.ManageModify;
            btDeleteType.Image = StaticImage.ManageDelete;

            btAddGroup.Image = StaticImage.ManageAdd;
            btModifyGroup.Image = StaticImage.ManageModify;
            btDeleteGroup.Image = StaticImage.ManageDelete;

            btAddTest.Image = StaticImage.ManageAdd;
            btModifyTest.Image = StaticImage.ManageModify;
            btDeleteTest.Image = StaticImage.ManageDelete;

            btAddProductClass.Image = StaticImage.ManageAdd;
            btModifyProductClass.Image = StaticImage.ManageModify;
            btDeleteProductClass.Image = StaticImage.ManageDelete;

            BindingTypeButton();
            BindingTestGroupButton();
            BindingTestItemButton();

            LoadProductType();
        }

        private void BindingTypeButton()
        {
            pvProductType.BindingButtonNoneOrManySelectedAction<Guid>(
              btAddType,
              0,
              (data) =>
              {
                  AppFramework.Context.LoadSubForm<FormProductTypeModify>(
                     true,
                     Size.Empty,
                     Point.Empty,
                     (o, args) =>
                     {
                         var form = o as FormProductTypeModify;
                         form.LoadData(Guid.Empty, Guid.Empty, () =>
                         {
                             NotificationCenter.Instance.PostNotification(pvProductType);
                             form.Close();
                         });
                     });
              });

            pvProductType.BindingButtonOneSelectedAction<Guid>(
                btModifyType,
                0,
                (data) =>
                {
                    AppFramework.Context.LoadSubForm<FormProductTypeModify>(
                       true,
                       Size.Empty,
                       Point.Empty,
                       (o, args) =>
                       {
                           var form = o as FormProductTypeModify;
                           form.LoadData(data, Guid.Empty, () =>
                           {
                               NotificationCenter.Instance.PostNotification(pvProductType);
                               form.Close();
                           });
                       });
                },
                true);


            pvProductType.BindingButtonManySelectedAction<Guid>(
                btDeleteType,
                0,
                (data) =>
                {
                    if (!AppFramework.Context.ShowConfirm($"是否删除选择{ModifyProductType.ItemName}? 这个操作不可恢复"))
                        return;

                    this.GetService<ModifyProductType>().ExecuteAsync(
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
                                   NotificationCenter.Instance.PostNotification(pvProductType);
                               }
                           });
                });
        }
        
        private void BindingTestGroupButton()
        {
             pvTestGroup.BindingButtonNoneOrManySelectedAction<Guid>(
              btAddGroup,
              0,
              (data) =>
              {
                  AppFramework.Context.LoadSubForm<FormTestSystemGroupModify>(
                     true,
                     Size.Empty,
                     Point.Empty,
                     (o, args) =>
                     {
                         var form = o as FormTestSystemGroupModify;
                         form.LoadData(Guid.Empty, selectedProductClass, () =>
                         {
                             NotificationCenter.Instance.PostNotification(pvTestGroup);
                             BaseSettingsManager.Clear<SystemGroupSetting>();
                             form.Close();
                         });
                     });
              });

            pvTestGroup.BindingButtonOneSelectedAction<Guid>(
                btModifyGroup,
                0,
                (data) =>
                {
                    AppFramework.Context.LoadSubForm<FormTestSystemGroupModify>(
                       true,
                       Size.Empty,
                       Point.Empty,
                       (o, args) =>
                       {
                           var form = o as FormTestSystemGroupModify;
                           form.LoadData(data, selectedProductClass, () =>
                           {
                               NotificationCenter.Instance.PostNotification(pvTestGroup);
                               BaseSettingsManager.Clear<SystemGroupSetting>();
                               form.Close();
                           });
                       });
                },
                true);


            pvTestGroup.BindingButtonManySelectedAction<Guid>(
                btDeleteGroup,
                0,
                (data) =>
                {
                    if (!AppFramework.Context.ShowConfirm($"是否删除选择{ModifyTestSystemGroup.ItemName}? 这个操作不可恢复"))
                        return;

                    this.GetService<ModifyTestSystemGroup>().ExecuteAsync(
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
                                   NotificationCenter.Instance.PostNotification(pvTestGroup);
                                   BaseSettingsManager.Clear<SystemGroupSetting>();
                               }
                           });
                });
        }

        private void BindingTestItemButton()
        {
            pvTestItem.BindingButtonNoneOrManySelectedAction<Guid>(
              btAddTest,
              0,
              (data) =>
              {
                  AppFramework.Context.LoadSubForm<FormTestSystemModify>(
                     true,
                     Size.Empty,
                     Point.Empty,
                     (o, args) =>
                     {
                         var form = o as FormTestSystemModify;
                         form.LoadData(Guid.Empty, selectedTestGroup, () =>
                         {
                             NotificationCenter.Instance.PostNotification(pvTestItem);
                             BaseSettingsManager.Clear<SystemGroupSetting>();
                             form.Close();
                         });
                     });
              });

            pvTestItem.BindingButtonOneSelectedAction<Guid>(
                btModifyTest,
                0,
                (data) =>
                {
                    AppFramework.Context.LoadSubForm<FormTestSystemModify>(
                       true,
                       Size.Empty,
                       Point.Empty,
                       (o, args) =>
                       {
                           var form = o as FormTestSystemModify;
                           form.LoadData(data, selectedTestGroup, () =>
                           {
                               NotificationCenter.Instance.PostNotification(pvTestItem);
                               BaseSettingsManager.Clear<SystemGroupSetting>();
                               form.Close();
                           });
                       });
                },
                true);


            pvTestItem.BindingButtonManySelectedAction<Guid>(
                btDeleteTest,
                0,
                (data) =>
                {
                    if (!AppFramework.Context.ShowConfirm($"是否删除选择{ModifyTestSystem.ItemName}? 这个操作不可恢复"))
                        return;

                    this.GetService<ModifyTestSystem>().ExecuteAsync(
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
                                   NotificationCenter.Instance.PostNotification(pvTestItem);
                                   BaseSettingsManager.Clear<SystemGroupSetting>();
                               }
                           });
                });
        }
        private void LoadProductType()
        {
            var sql = new SqlQuery("ProductType")
                            .Select("ProductTypeID")
                            .Select("ProductTypeName")
                            .OrderBy("ProductTypeName", true);

            pvProductType.SetColumnName("", "产品类型");
            pvProductType.BindCommand(
                        Framework.Program.GetDbManager(),
                        sql,
                        500,
                        1);
        }
        
        private void LoadProductClass(Guid typeID)
        {
            selectedProductType = typeID;
            
            tabControl1.TabPages.Clear();
            tabControl1.SuspendLayout();
             var sql = new SqlQuery("ProductClass")
                           .Select("ProductClassID")
                           .Select("ProductClassName")
                           .Where("ProductTypeID", typeID)
                           .OrderBy("OrderID", true);

            var list = Framework.Program.GetDbManager().ExecuteList(sql);
            if (list == null || list.Count < 1)
            {
                var tabNone = new TabPage() { Name = "None", Text = "没有规格" };
                tabControl1.TabPages.Add(tabNone);
                tabControl1.ResumeLayout();

                return;
            }

            foreach (var item in list)
            {
                var tabNew = new TabPage() { Name = item[0].ToString(), Text = item[1].ToString(),Tag = item[0] };
                tabControl1.TabPages.Add(tabNew);
            }
            tabControl1.ResumeLayout();
            tabControl1_SelectedIndexChanged(tabControl1, EventArgs.Empty);
        }
        
        private void LoadSystemGroup(Guid productClassID)
        {
            selectedProductClass = productClassID;

            var sql = new SqlQuery("TestSystemGroup")
                           .Select("TestGroupID")
                           .Select("TestGroupName")
                           .Select("OrderID")
                           .Where("ProductClassID", productClassID)
                           .OrderBy("OrderID", true);

            pvTestGroup.SetColumnName(string.Empty, "组名称", "排序");
            pvTestGroup.BindCommand(
                        Framework.Program.GetDbManager(),
                        sql,
                        500,
                        1);
        }

        private void LoadTestSystem(Guid testGroupID)
        {
            selectedTestGroup = testGroupID;

            var sql = new SqlQuery("TestSystem")
                           .Select("SystemID")
                           .Select("SystemName")
                           .Select("PortSetting")
                           .Select("OrderID")
                           .Where("TestGroupID", testGroupID)
                           .OrderBy("OrderID", true);

            pvTestItem.SetColumnName(string.Empty, "测试项目", "端口", "排序");
            pvTestItem.BindCommand(
                        Framework.Program.GetDbManager(),
                        sql,
                        500,
                        1);
        }

        private void pvProductType_PageSelectChanged(object sender, EventArgs e)
        {
            var id = pvProductType.GetSelectedValue<Guid>(0);
            if (id == null)
                id = Guid.Empty;

            LoadProductClass(id);

        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            var id = Guid.Empty;
            if (tabControl1.SelectedTab != null && tabControl1.SelectedTab.Tag != null)
            {
                id = tabControl1.SelectedTab.Tag.CastTo<Guid>();
            }

            if (id == Guid.Empty)
            {
                btModifyProductClass.Enabled = false;
                btDeleteProductClass.Enabled = false;
                btAddGroup.Enabled = false;

                btAddTest.Enabled = false;
                btModifyTest.Enabled = false;
                btDeleteTest.Enabled = false;
            }
            else
            {
                btModifyProductClass.Enabled = true;
                btDeleteProductClass.Enabled = true;
                btAddGroup.Enabled = true;
                btAddTest.Enabled = true;
            }

            LoadSystemGroup(id);
            if (id == Guid.Empty)
            {
                LoadTestSystem(id);
            }
        }

        private void pvTestGroup_PageSelectChanged(object sender, EventArgs e)
        {
            var id = pvTestGroup.GetSelectedValue<Guid>(0);
            if (id == null)
                id = Guid.Empty;

            LoadTestSystem(id);
        }

        private void btAddProductClass_Click(object sender, EventArgs e)
        {
            if (selectedProductType == Guid.Empty)
                return;

            AppFramework.Context.LoadSubForm<FormProductClassModify>(
                       true,
                       Size.Empty,
                       Point.Empty,
                       (o, args) =>
                       {
                           var form = o as FormProductClassModify;
                           form.LoadData(Guid.Empty, selectedProductType, () =>
                           {
                               LoadProductClass(selectedProductType);
                               form.Close();
                           });
                       });
        }

        private void btModifyProductClass_Click(object sender, EventArgs e)
        {
            if (selectedProductClass == Guid.Empty)
                return;

            AppFramework.Context.LoadSubForm<FormProductClassModify>(
                      true,
                      Size.Empty,
                      Point.Empty,
                      (o, args) =>
                      {
                          var form = o as FormProductClassModify;
                          form.LoadData(selectedProductClass, selectedProductType, () =>
                          {
                              LoadProductClass(selectedProductType);
                              form.Close();
                          });
                      });

        }

        private void btDeleteProductClass_Click(object sender, EventArgs e)
        {
            if (selectedProductClass == Guid.Empty)
                return;

            if (!AppFramework.Context.ShowConfirm($"是否删除选择{ModifyProductClass.ItemName}? 这个操作不可恢复。"))
                return;

            this.GetService<ModifyProductClass>().ExecuteAsync(
                          c => c.DeleteData(new List<Guid>() { selectedProductClass }),
                          (result) =>
                          {
                              if (!result.Status)
                              {
                                  AppFramework.Context.ShowError(result.Message, result.Data);
                              }
                              else
                              {
                                  AppFramework.Context.ShowAlert(result.Message, result.Data);
                                  LoadProductClass(selectedProductType);
                              }
                          });
        }
    }
}
