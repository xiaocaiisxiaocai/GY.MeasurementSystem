using System;

namespace Incht.BusinessLogic.DomainModel
{
    public class TestItem
    {
        public Guid TestItemID { set; get; }
        public Guid TestID { set; get; }
        public Guid SystemID { set; get; }
        public string ItemName { set; get; }
        public string TestTemp { set; get; }
        public string TestInfo { set; get; }
        public string ComputeSetting { set; get; }
        public string ItemValue { set; get; }
        public int ItemResult { set; get; }
        public int OrderID { set; get; }
    }
}
