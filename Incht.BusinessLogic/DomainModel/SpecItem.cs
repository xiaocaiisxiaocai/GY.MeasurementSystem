using System;

namespace Incht.BusinessLogic.DomainModel
{
    public class SpecItem
    {
        public Guid SpecItemID { set; get; }
        public Guid SeqID { set; get; }
        public Guid SystemID { set; get; }
        public string ItemName { set; get; }
        public string TestTemp { set; get; }
        public string TestInfo { set; get; }
        public string ComputeSetting { set; get; }
        public int OrderID { set; get; }
    }
}
