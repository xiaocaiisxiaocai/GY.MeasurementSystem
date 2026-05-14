using System;

namespace Incht.BusinessLogic.DomainModel
{
    public class StationInfo
    {
        public Guid StationID { set; get; }
        public Guid ProductTypeID { set; get; }
        public string StationCode { set; get; }
        public string StationName { set; get; }
        public int OrderID { set; get; }
        public int EnableStation { set; get; }
    }
}
