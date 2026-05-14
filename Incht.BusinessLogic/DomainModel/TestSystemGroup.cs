using System;

namespace Incht.BusinessLogic.DomainModel
{
    public class TestSystemGroup
    {
        public Guid TestGroupID { set; get; }
        public string TestGroupName { set; get; }
        public string TestGroupText { set; get; }
        public string TestGroupSetting { set; get; }
        public string TestGroupTestType { set; get; }
        public Guid ProductClassID { set; get; }
        public int OrderID { set; get; }
    }
}
