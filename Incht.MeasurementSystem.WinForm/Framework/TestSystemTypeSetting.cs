using Incht.BusinessLogic.ViewModel;
using Incht.Windows;
using Incht.WinForm.MeasurementSystem;
using Incht.WinForm.MeasurementSystem.CPIT;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Incht.WinForm.Framework
{
    public class TestSystemTypeSetting
    {
        public class TestSystemTypeItem
        {
            public string SystemName { set; get; }
            public Action LoadAciton { set; get; }
        }

        public static MdiClient Client { set; get; }

        private static readonly Dictionary<int, TestSystemTypeItem> testSystemTypes = new Dictionary<int, TestSystemTypeItem>();
        

        static TestSystemTypeSetting()
        {
            testSystemTypes[0] = new TestSystemTypeItem()
            {
                SystemName = "系统管理",
                LoadAciton = new Action(() =>
                {
                    AppFramework.Context.LoadSubForm<FormCPITLogin>(true, Size.Empty, Point.Empty);
                })
            };
            testSystemTypes[1] = new TestSystemTypeItem()
            {
                SystemName = "FBT自动测试系统",
                LoadAciton = new Action(() =>
                {
                    AppFramework.Context.LoadSubForm<FormSelectWorkInfo>(true, Size.Empty, Point.Empty, (obj, args) =>
                    {
                        var f = obj as FormSelectWorkInfo;
                        f.Text = $"{f.Text} - FBT自动测试系统";
                        f.SelectTestSystem(LoadPointTestSytem);
                    });
                })
            };
            testSystemTypes[2] = new TestSystemTypeItem()
            {
                SystemName = "FBT自动测试系统",
                LoadAciton = new Action(() =>
                {
                    AppFramework.Context.LoadSubForm<FormSelectWorkInfo>(true, Size.Empty, Point.Empty, (obj, args) =>
                    {
                        var f = obj as FormSelectWorkInfo;
                        f.Text = $"{f.Text} - FBT自动测试系统";
                        f.SelectTestSystem(LoadSwetpTestSytem);
                    });
                })
            };
            testSystemTypes[9] = new TestSystemTypeItem()
            {
                SystemName = "钢管号码绑定",
                LoadAciton = new Action(() =>
                {
                    var size = Size.Empty;
                    if (Client != null)
                        size = Client.ClientSize;
                    AppFramework.Context.LoadSubForm<BindingSNSystem.FormBindingSN>(true, size, Point.Empty);
                })
            };
            testSystemTypes[10] = new TestSystemTypeItem()
            {
                SystemName = "绑定SN管理",
                LoadAciton = new Action(() =>
                {
                    var size = Size.Empty;
                    if (Client != null)
                        size = Client.ClientSize;
                    AppFramework.Context.LoadSubForm<BindingSNSystem.FormSerialNumberManage>(true, size, Point.Empty);
                })
            };
            testSystemTypes[11] = new TestSystemTypeItem()
            {
                SystemName = "报表打印作业",
                LoadAciton = new Action(() =>
                {
                    var size = Size.Empty;
                    if (Client != null)
                        size = Client.ClientSize;
                    AppFramework.Context.LoadSubForm<PrintReportSystem.FormPrintReports>(true, size, Point.Empty);
                })
            };
        }

        public static int[] GetSupportSystemIDs()
        {
            return testSystemTypes.Keys.ToArray();
        }

        public static string GetSystemName(int id)
        {
            var item = default(TestSystemTypeItem);
            if (testSystemTypes.TryGetValue(id, out item))
            {
                return item.SystemName;
            }
            return "";
        }

        public static bool LoadSystem(int id)
        {
            var item = default(TestSystemTypeItem);
            if (testSystemTypes.TryGetValue(id, out item))
            {
                item.LoadAciton?.Invoke();
                return true;
            }
            return false;
        }

        /// <summary>
        /// 载入点测系统
        /// </summary>
        /// <param name="select"></param>
        /// <returns></returns>
        private static bool LoadPointTestSytem(WorkSelectModel select)
        {
            var size = Size.Empty;
            if (Client != null)
                size = Client.ClientSize;
            AppFramework.Context.LoadSubForm<PointTestSystem.FormMeasurementTest>(
                       true,
                       size,
                       Point.Empty,
                       (o, ea) =>
                       {
                           var formTest = o as PointTestSystem.FormMeasurementTest;

                           formTest.LoadWorkInfo(
                               select.Operator,
                               select.WorkOrderID,
                               select.ProductID,
                               select.StationID,
                               select.SpecID);
                       });
            return true;
        }

        ///// <summary>
        /// 载入扫描系统
        /// </summary>
        /// <param name="select"></param>
        /// <returns></returns>
        private static bool LoadSwetpTestSytem(WorkSelectModel select)
        {

            return true;
        }
    }
}
