using System;

namespace Incht.BusinessLogic.DomainModel
{
    public class WorkOrderDetail
    {
        public Guid DetailID { set; get; }
        public string WorkOrderID { set; get; }
        public string SN { set; get; }
        public DateTime CreateTime { set; get; }
        public int TestCount { set; get; }
    }
}
