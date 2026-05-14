using Incht.Windows.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.ViewModel
{
    public class UserPurviewModifyModel : NotifyModel
    {
        [Display(Name = "主键"), Required(ErrorMessage = "{0}不能为空")]
        public virtual Guid PurviewID { set; get; }
        [Display(Name = "UserID"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox)]
        public virtual Guid UserID { set; get; }
        [Display(Name = "RoleID"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual Guid RoleID { set; get; }
    }
}
