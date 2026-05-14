using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.Model
{
    public class ReferenceTestItem
    {
        public Guid ItemID { set; get; }
        public Guid TestTypeID { set; get; }
        public string ItemName { set; get; }
        public double Wavelenght { set; get; }
        public int Channel { set; get; }
        public int ReferenceType { set; get; }
        public List<TPointTestItem> ReferenceData { set; get; }
        public string LastValueString { set; get; }
        public string ValueString { set; get; }
        public int ReferenceResult { set; get; }
        public int OrderID { set; get; }
    }
}
