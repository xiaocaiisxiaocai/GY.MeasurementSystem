using System;

namespace Incht.BusinessLogic.DomainModel
{
    public class ProductInfo
    {
        public Guid ProductID { set; get; }
        public Guid ProductTypeID { set; get; }
        public Guid ProductClassID { set; get; }
        public string ProductCode { set; get; }
        public string ProductName { set; get; }
        public string ProductRemark { set; get; }
        public string ProductTagCurve { set; get; }
    }
}
