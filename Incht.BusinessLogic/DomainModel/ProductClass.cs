using System;

namespace Incht.BusinessLogic.DomainModel
{
    public class ProductClass
    {
        public Guid ProductClassID { set; get; }
        public Guid ProductTypeID { set; get; }
        public string ProductClassName { set; get; }
        public int OrderID { set; get; }
    }
}
