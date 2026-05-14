extern alias CPITWindowsLegacy;
using Incht.BusinessLogic.Controller;
using Incht.BusinessLogic.ViewModel;
using Incht.Windows.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using LegacyMinLengthAttribute = CPITWindowsLegacy::System.ComponentModel.DataAnnotations.MinLengthAttribute;

namespace Incht.BusinessLogic.ViewModel
{
    /// <summary>
    /// 修改密码
    /// </summary>
    public class ModifyPasswordModel : NotifyModel
    {
        [Display(Name = "旧密码")]
        [Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Password)]
        public virtual string OldPassword { set; get; }

        [Display(Name = "新密码")]
        [Required(ErrorMessage = "{0}不能为空"), LegacyMinLengthAttribute(2, ErrorMessage = "{0}不能小于{1}个字符"), Render(RenderType.Password)]
        public virtual string NewPassword { set; get; }

        [Display(Name = "确认新密码")]
        [Required(ErrorMessage = "{0}不能为空"), LegacyMinLengthAttribute(2, ErrorMessage = "{0}不能小于{1}个字符"), Render(RenderType.Password)]
        public virtual string NewPassword2 { set; get; }
    }
}
