using Incht.Windows.Identity;
using Incht.Windows.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.ViewModel
{
    public class StationInfoModifyModel : NotifyModel
    {
        [Display(Name = "主键"), Required(ErrorMessage = "{0}不能为空")]
        public virtual Guid StationID { set; get; }

        [Display(Name = "产品类型"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox)]
        public virtual Guid ProductTypeID { set; get; }

        [Display(Name = "站点代码"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string StationCode { set; get; }

        [Display(Name = "站点名称"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string StationName { set; get; }

        [Display(Name = "排序"), Required(ErrorMessage = "{0}不能为空") ]
        public virtual int OrderID { set; get; }

        [Display(Name = "是否启用"), Required(ErrorMessage = "{0}不能为空")]
        public virtual int EnableStation { set; get; }
    }
}
