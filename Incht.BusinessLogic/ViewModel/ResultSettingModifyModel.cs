using Incht.Windows.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.ViewModel
{
    public class ResultSettingModifyModel : NotifyModel
    {
        [Display(Name = "结果ID"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.NumericUpDown)]
        public virtual int ResultID { set; get; }
        [Display(Name = "结果类型"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox)]
        public virtual int ResultType { set; get; }
        [Display(Name = "结果名称"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string ResultName { set; get; }
        [Display(Name = "结果文本"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string ResultText { set; get; }
    }
}
