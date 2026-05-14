using Incht.Windows.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.ViewModel
{
    public class RoleInfoModifyModel : NotifyModel
    {
        [Display(Name = "主键"), Required(ErrorMessage = "{0}不能为空")]
        public virtual Guid RoleID { set; get; }

        [Display(Name = "权限代码"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string RoleCode { set; get; }

        [Display(Name = "权限名称"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string RoleName { set; get; }

        [Display(Name = "排序"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual int RoleOrder { set; get; }
    }
}
