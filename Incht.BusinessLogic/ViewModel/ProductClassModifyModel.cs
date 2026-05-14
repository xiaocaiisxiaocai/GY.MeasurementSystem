using Incht.Windows.Identity;
using Incht.Windows.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.ViewModel
{
    public class ProductClassModifyModel : NotifyModel
    {
        [Display(Name = "主键"), Required(ErrorMessage = "{0}不能为空")]
        public virtual Guid ProductClassID { set; get; }
        [Display(Name = "产品类型"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox), EditRoles("D3690C62-0B4E-45B4-B157-5B51FC871332")]
        public virtual Guid ProductTypeID { set; get; }
        [Display(Name = "产品规格"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string ProductClassName { set; get; }
        [Display(Name = "排序"), Required(ErrorMessage = "{0}不能为空")]
        public virtual int OrderID { set; get; }
    }
}
