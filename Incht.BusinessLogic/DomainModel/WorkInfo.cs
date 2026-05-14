using System;

namespace Incht.BusinessLogic.DomainModel
{
    public class WorkInfo
    {
        public Guid WorkInfoID { set; get; }
        public string WorkInfoOperator { set; get; }
        public string WorkOrderID { set; get; }
        public Guid ProductID { set; get; }
        public Guid StationID { set; get; }
        public Guid SpecID { set; get; }
        public string ClientName { set; get; }
        public string WorkInfoData { set; get; }
        public DateTime LoginDateTime { set; get; }
        public DateTime LogoutDateTime { set; get; }
    }
}
