using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.ViewModel
{
    public class SerialNumberInfoModel
    {
        public virtual Guid ItemID { set; get; }
        public virtual Guid ProductID { set; get; }
        public virtual string SN { set; get; }
        public virtual string CustomerSN { set; get; }
    }
}
