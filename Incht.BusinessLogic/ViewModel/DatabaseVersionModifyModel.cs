using Incht.Windows.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.ViewModel
{
    /// <summary>
    /// 版本模型
    /// </summary>
    public class DatabaseVersionModifyModel : NotifyModel
    {
        [Display(Name = "主键"), Required(ErrorMessage = "{0}不能为空")]
        public virtual string Version { set; get; }
        [Display(Name = "VersionDate"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.DateTime)]
        public virtual DateTime VersionDate { set; get; }
        [Display(Name = "ModifyDate"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.DateTime)]
        public virtual DateTime ModifyDate { set; get; }
    }
}
