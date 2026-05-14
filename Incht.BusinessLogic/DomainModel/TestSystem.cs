using System;

namespace Incht.BusinessLogic.DomainModel
{
    public class TestSystem
    {
        public Guid SystemID { set; get; }
        public Guid TestGroupID { set; get; }
        public string SystemName { set; get; }
        public string DisplayName { set; get; }
        public string SystemTypeID { set; get; }
        public string DefaultSetting { set; get; }
        public string DefaultComputeSign { set; get; }
        public int TemperatureSetting { set; get; }
        public int PortSetting { set; get; }
        public int OrderID { set; get; }
    }
}
