using Incht.Windows.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.ViewModel
{
    public class WorkOrderDetailModifyModel : NotifyModel
    {
        [Display(Name = "主键"), Required(ErrorMessage = "{0}不能为空")]
        public virtual Guid DetailID { set; get; }
        [Display(Name = "WorkOrderID"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string WorkOrderID { set; get; }
        [Display(Name = "SN"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string SN { set; get; }
        [Display(Name = "CreateTime"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.DateTime)]
        public virtual DateTime CreateTime { set; get; }
        [Display(Name = "TestCount"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual int TestCount { set; get; }
    }
}
