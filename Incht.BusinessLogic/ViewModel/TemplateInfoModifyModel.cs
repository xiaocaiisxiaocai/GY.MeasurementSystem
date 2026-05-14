using Incht.Windows.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.ViewModel
{
    public class TemplateInfoModifyModel : NotifyModel
    {
        [Display(Name = "主键"), Required(ErrorMessage = "{0}不能为空")]
        public virtual Guid TemplateID { set; get; }
        [Display(Name = "TemplateName"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string TemplateName { set; get; }
        [Display(Name = "TemplateType"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual int TemplateType { set; get; }
        [Display(Name = "StationID"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox)]
        public virtual Guid StationID { set; get; }
        [Display(Name = "ProductID"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox)]
        public virtual Guid ProductID { set; get; }
        [Display(Name = "TemplateFile"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string TemplateFile { set; get; }
        [Display(Name = "ExportName"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string ExportName { set; get; }
        [Display(Name = "CreateTime"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.DateTime)]
        public virtual DateTime CreateTime { set; get; }
        [Display(Name = "UpdateTime"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.DateTime)]
        public virtual DateTime UpdateTime { set; get; }
    }
}
