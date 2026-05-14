using Incht.Windows.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.ViewModel
{
    public class SpecInfoLogModifyModel : NotifyModel
    {
        [Display(Name = "主键"), Required(ErrorMessage = "{0}不能为空")]
        public virtual Guid LogID { set; get; }
        [Display(Name = "SeqID"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox)]
        public virtual Guid SeqID { set; get; }
        [Display(Name = "SeqVersion"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual int SeqVersion { set; get; }
        [Display(Name = "UserID"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox)]
        public virtual Guid UserID { set; get; }
        [Display(Name = "ApprovalUserID"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox)]
        public virtual Guid ApprovalUserID { set; get; }
        [Display(Name = "SeqInfo"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string SeqInfo { set; get; }
        [Display(Name = "CreateTime"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.DateTime)]
        public virtual DateTime CreateTime { set; get; }
        [Display(Name = "ApprovalTime"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.DateTime)]
        public virtual DateTime ApprovalTime { set; get; }
    }
}
