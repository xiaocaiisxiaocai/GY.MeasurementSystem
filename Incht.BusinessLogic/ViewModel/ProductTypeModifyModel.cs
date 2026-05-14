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
    public class ProductTypeModifyModel : NotifyModel
    {
        [Display(Name = "主键"), Required(ErrorMessage = "{0}不能为空")]
        public virtual Guid ProductTypeID { set; get; }

        [Display(Name = "类型名称"), Required(ErrorMessage = "{0}不能为空"), LegacyMaxLengthAttribute(255, ErrorMessage = "{0}长度不能大于{1}"), Render(RenderType.Text)]
        public virtual string ProductTypeName { set; get; }
    }
}
