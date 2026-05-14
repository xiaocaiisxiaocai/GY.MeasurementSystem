using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.ViewModel
{
    public class LicensingModel : DatabaseModel
    {
        [Display(Name = "机器识别码"),Required]
        public virtual string MachineCode { set; get; }

        [Display(Name = "授权序列号"), Required(ErrorMessage = "{0}不能为空")]
        public virtual string License { set; get; }
        
    }
}
