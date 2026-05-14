using Incht.Windows.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.ViewModel
{
    public class WorkInfoModifyModel : NotifyModel
    {
        [Display(Name = "主键"), Required(ErrorMessage = "{0}不能为空")]
        public virtual Guid WorkInfoID { set; get; }
        [Display(Name = "WorkInfoOperator"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string WorkInfoOperator { set; get; }
        [Display(Name = "WorkOrderID"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string WorkOrderID { set; get; }
        [Display(Name = "ProductID"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox)]
        public virtual Guid ProductID { set; get; }
        [Display(Name = "StationID"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox)]
        public virtual Guid StationID { set; get; }
        [Display(Name = "SpecID"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox)]
        public virtual Guid SpecID { set; get; }
        [Display(Name = "ClientName"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string ClientName { set; get; }
        [Display(Name = "WorkInfoData"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string WorkInfoData { set; get; }
        [Display(Name = "LoginDateTime"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.DateTime)]
        public virtual DateTime LoginDateTime { set; get; }
        [Display(Name = "LogoutDateTime"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.DateTime)]
        public virtual DateTime LogoutDateTime { set; get; }
    }
}
