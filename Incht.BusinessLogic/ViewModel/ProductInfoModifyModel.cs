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
    public class ProductInfoModifyModel : NotifyModel
    {
        [Display(Name = "主键"), Required(ErrorMessage = "{0}不能为空")]
        public virtual Guid ProductID { set; get; }

        [Display(Name = "产品类型"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox)]
        public virtual Guid ProductTypeID { set; get; }

        [Display(Name = "产品规格"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox)]
        public virtual Guid ProductClassID { set; get; }

        [Display(Name = "产品代码"), Required(ErrorMessage = "{0}不能为空"), LegacyMaxLengthAttribute(255, ErrorMessage = "{0} 长度不能大于 {1}"), Render(RenderType.Text)]
        public virtual string ProductCode { set; get; }

        [Display(Name = "产品名称"), Required(ErrorMessage = "{0}不能为空"), LegacyMaxLengthAttribute(255, ErrorMessage = "{0} 长度不能大于 {1}"), Render(RenderType.Text)]
        public virtual string ProductName { set; get; }

        [Display(Name = "产品备注"), LegacyMaxLengthAttribute(500, ErrorMessage = "{0} 长度不能大于 {1}"), Render(RenderType.MultilineText)]
        public virtual string ProductRemark { set; get; }

        [Display(Name = "ProductTagCurve")]
        public virtual string ProductTagCurve { set; get; }
    }
}
