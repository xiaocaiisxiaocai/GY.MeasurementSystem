extern alias CPITWindowsLegacy;
using Incht.Windows.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using LegacyMaxLengthAttribute = CPITWindowsLegacy::System.ComponentModel.DataAnnotations.MaxLengthAttribute;

namespace Incht.BusinessLogic.ViewModel
{
    public class LoginModel : NotifyModel
    {
        [Display(Name = "用户名"), Required(ErrorMessage = "{0}不能为空"), LegacyMaxLengthAttribute(255, ErrorMessage = "{0}长度不能大于{1}")]
        public virtual string UserName { set; get; }

        [Display(Name = "密码"), Required(ErrorMessage = "{0}不能为空"), LegacyMaxLengthAttribute(255, ErrorMessage = "{0}长度不能大于{1}")]
        public virtual string Password { set; get; }

        [Display(Name = "保存账号密码")]
        public virtual bool IsPersistent { set; get; }
    }
}
