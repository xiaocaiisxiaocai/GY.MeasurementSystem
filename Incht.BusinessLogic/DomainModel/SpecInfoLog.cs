using System;

namespace Incht.BusinessLogic.DomainModel
{
    public class SpecInfoLog
    {
        public Guid LogID { set; get; }
        public Guid SeqID { set; get; }
        public int SeqVersion { set; get; }
        public Guid UserID { set; get; }
        public Guid ApprovalUserID { set; get; }
        public string SeqInfo { set; get; }
        public DateTime CreateTime { set; get; }
        public DateTime ApprovalTime { set; get; }
    }
}
