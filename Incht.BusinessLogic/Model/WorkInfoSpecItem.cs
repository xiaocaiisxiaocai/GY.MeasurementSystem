using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.Model
{
    public class WorkInfoSpecItem
    {
        public Guid SpecItemID { set; get; }
        public Guid TestGroupID { set; get; }
        public string TestGroupTestType { set; get; }
        public Guid SystemID { set; get; }
        public string SystemName { set; get; }
        public string SystemTypeID { set; get; }
        public int PortSetting { set; get; }
        public int TemperatureSetting { set; get; }
        public string ItemName { set; get; }
        public string TestTemp { set; get; }
        public int TestTempOrder { set; get; }
        public string TestSetting { set; get; }
        public Dictionary<int, ComputeSettingItem> ComputeSetting { set; get; }
        public int OrderID { set; get; }
    }
}
