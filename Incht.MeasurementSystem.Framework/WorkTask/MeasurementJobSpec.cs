using Incht.BusinessLogic.DomainModel;
using Incht.BusinessLogic.Model;
using Incht.Common.Extensions;
using Incht.MeasurementSystem.Framework.BaseSettings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Framework.WorkTask
{
    public class MeasurementJobSpec
    {
        /// <summary>
        /// ID
        /// </summary>
        public Guid SeqID { private set; get; }

        /// <summary>
        /// 规格名称
        /// </summary>
        public string SeqName { private set; get; }

        /// <summary>
        /// 中心波长
        /// </summary>
        public double[] CenterWavelenghs { private set; get; }

        /// <summary>
        /// 扫描开始波长
        /// </summary>
        public double WavelenghStart { private set; get; }

        /// <summary>
        /// 扫描接收波长
        /// </summary>
        public double WavelenghEnd { private set; get; }

        /// <summary>
        /// 扫描步长
        /// </summary>
        public double WavelenghStep { private set; get; }

        /// <summary>
        /// 问题设置
        /// </summary>
        public string[] TempSetting { private set; get; }

        /// <summary>
        /// 规格扩展数据
        /// </summary>
        public string SeqData { private set; get; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { private set; get; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { private set; get; }

        /// <summary>
        /// 规格版本
        /// </summary>
        public int SeqVersion { private set; get; }

        /// <summary>
        /// 端口列表
        /// </summary>
        public int[] Ports { private set; get; }

        /// <summary>
        /// 测试规格清单信息
        /// </summary>
        public List<WorkInfoSpecItem> WorkInfoSpecItems { private set; get; }

        /// <summary>
        /// 测试组列表
        /// </summary>
        public List<TestSystemGroup> TestSystemGroups { private set; get; }

        /// <summary>
        /// 测试清单 规格组<温度<测试组<测试项目
        /// </summary>
        public List<Dictionary<int, Dictionary<Guid, List<Guid>>>> TestLists { private set; get; }


        public MeasurementJobSpec(SpecInfo specInfo, Guid classID)
        {
            SeqID = specInfo.SeqID;
            SeqName = specInfo.SeqName;
            CenterWavelenghs = specInfo.CenterWavelenghs.Split(',').Select(q=>q.CastTo(1550D)).ToArray();
            WavelenghStart = specInfo.WavelenghStart;
            WavelenghEnd = specInfo.WavelenghEnd;
            WavelenghStep = specInfo.WavelenghStep;
            TempSetting = specInfo.TempSetting.Split(',');
            SeqData = specInfo.SeqData;
            CreateTime = specInfo.CreateTime;
            UpdateTime = specInfo.UpdateTime;
            SeqVersion = specInfo.SeqVersion;

            WorkInfoSpecItems = new List<WorkInfoSpecItem>();

            TestLists = new List<Dictionary<int, Dictionary<Guid, List<Guid>>>>();

            var groupSetting = BaseSettingsManager.Get<SystemGroupSetting>();
            TestSystemGroups = groupSetting.GetTestGroupByProductClass(classID).OrderBy(q => q.OrderID).ToList();
            Ports = groupSetting.GetPorts(classID);
            
            foreach (var item in specInfo.SpecItems)
            {
                var systemItem = groupSetting.GetTestSystemItem(item.SystemID);
                if (systemItem == null)
                    continue;
                var systemGroup = TestSystemGroups.FirstOrDefault(q => q.TestGroupID == systemItem.TestGroupID);
                if (systemGroup == null)
                    continue;

                int tempIndex = Array.IndexOf(TempSetting, item.TestTemp);
                WorkInfoSpecItems.Add(
                    new WorkInfoSpecItem()
                    {
                        SpecItemID = item.SpecItemID,
                        TestGroupID = systemGroup.TestGroupID,
                        TestGroupTestType = systemGroup.TestGroupTestType,
                        SystemID = item.SystemID,
                        SystemName = systemItem.SystemName,
                        SystemTypeID = systemItem.SystemTypeID,
                        PortSetting = systemItem.PortSetting,
                        TemperatureSetting = systemItem.TemperatureSetting,
                        ItemName = item.ItemName,
                        TestTemp = item.TestTemp,
                        TestTempOrder = tempIndex,
                        TestSetting = item.TestInfo,
                        ComputeSetting = item.ComputeSetting.FromJsonString<Dictionary<int, ComputeSettingItem>>(),
                        OrderID = item.OrderID
                    });
            }
            WorkInfoSpecItems.Sort((a, b) => a.OrderID.CompareTo(b.OrderID));

            var groups = SystemGroupSetting.GroupSystemByTempGroup(TestSystemGroups);
            foreach (var group in groups)
            {
                var groupItems = new Dictionary<int, Dictionary<Guid, List<Guid>>>();
                for (int temp = 0; temp < TempSetting.Length; temp++)
                {
                    var tempData = new Dictionary<Guid, List<Guid>>();
                    foreach (var systemGroup in group.Value)
                    {
                        var items = WorkInfoSpecItems.Where(q => q.TestGroupID == systemGroup.TestGroupID).ToList();
                        if (items.Count < 1)
                            continue;
                        
                        var tempList = items.Where(q => q.TestTempOrder == temp).Select(q => q.SpecItemID).ToList();
                        if (tempList.Count < 1)
                            continue;

                        tempData[systemGroup.TestGroupID] = new List<Guid>(tempList);
                    }

                    if (tempData.Count > 0)
                        groupItems[temp] = tempData;

                }
                if (groupItems.Count > 0)
                    TestLists.Add(groupItems);
            }
        }

        /// <summary>
        /// 获取测试项目
        /// </summary>
        /// <param name="specID"></param>
        /// <returns></returns>
        public WorkInfoSpecItem GetWorkInfoSpecItem(Guid specID)
        {
            return WorkInfoSpecItems.FirstOrDefault(q => q.SpecItemID == specID);
        }

        /// <summary>
        /// 获取测试组列表
        /// </summary>
        /// <param name="groupID"></param>
        /// <returns></returns>
        public List<WorkInfoSpecItem> GetTestGroupWorkInfoSpecItems(Guid groupID)
        {
            return WorkInfoSpecItems.Where(q => q.TestGroupID == groupID).ToList();
        }

        /// <summary>
        /// 获取测试组信息
        /// </summary>
        /// <param name="groupID"></param>
        /// <returns></returns>
        public TestSystemGroup GetTestGroup(Guid groupID)
        {
            return TestSystemGroups.FirstOrDefault(q => q.TestGroupID == groupID);
        }
    }
}
