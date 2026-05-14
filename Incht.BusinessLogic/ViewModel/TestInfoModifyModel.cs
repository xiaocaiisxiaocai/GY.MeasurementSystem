using Incht.Windows.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.ViewModel
{
    public class TestInfoModifyModel : NotifyModel
    {
        [Display(Name = "主键"), Required(ErrorMessage = "{0}不能为空")]
        public virtual Guid TestID { set; get; }
        [Display(Name = "WorkInfoID"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox)]
        public virtual Guid WorkInfoID { set; get; }
        [Display(Name = "SN"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string SN { set; get; }
        [Display(Name = "TempSetting"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string TempSetting { set; get; }
        [Display(Name = "TestSaveType"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual int TestSaveType { set; get; }
        [Display(Name = "TestItemSetting"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string TestItemSetting { set; get; }
        [Display(Name = "TestSourceSetting"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string TestSourceSetting { set; get; }
        [Display(Name = "TestResult"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual int TestResult { set; get; }
        [Display(Name = "StartTestDateTime"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.DateTime)]
        public virtual DateTime StartTestDateTime { set; get; }
        [Display(Name = "EndTestDateTime"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.DateTime)]
        public virtual DateTime EndTestDateTime { set; get; }
    }
}
