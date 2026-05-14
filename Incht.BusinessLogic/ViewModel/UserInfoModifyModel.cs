using Incht.Windows.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.ViewModel
{
    public class UserInfoModifyModel : NotifyModel
    {
        [Display(Name = "主键"), Required(ErrorMessage = "{0}不能为空")]
        public virtual Guid UserID { set; get; }
        [Display(Name = "用户名"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string UserName { set; get; }

        [Display(Name = "密码"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Password)]
        public virtual string Password { set; get; }

        [Display(Name = "真实姓名"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string TrueName { set; get; }
        [Display(Name = "备注"), Render(RenderType.MultilineText)]
        public virtual string Remark { set; get; }
    }
}
