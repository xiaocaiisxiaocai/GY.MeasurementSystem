using Incht.Windows.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;


namespace Incht.BusinessLogic.ViewModel
{
    /// <summary>
    /// 授权过期模型
    /// </summary>
    public class LicenseExpiredModel : NotifyModel
    {
        [Display(Name = "机器识别码"), Required]
        public virtual string MachineCode { set; get; }

        [Display(Name = "授权序列号"), Required(ErrorMessage = "{0}不能为空")]
        public virtual string License { set; get; }
    }
}
