using Incht.Windows.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.ViewModel
{
    public class SpecItemModifyModel : NotifyModel
    {
        [Display(Name = "主键"), Required(ErrorMessage = "{0}不能为空")]
        public virtual Guid SpecItemID { set; get; }
        [Display(Name = "SeqID"), Required(ErrorMessage = "{0}不能为空")]
        public virtual Guid SeqID { set; get; }
        [Display(Name = "SystemID"), Required(ErrorMessage = "{0}不能为空")]
        public virtual Guid SystemID { set; get; }
        [Display(Name = "项目名称"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string ItemName { set; get; }
        [Display(Name = "测试温度"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox)]
        public virtual string TestTemp { set; get; }
        [Display(Name = "测试设置"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string TestInfo { set; get; }
        [Display(Name = "测试内容"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string ComputeSetting { set; get; }
        [Display(Name = "排序"), Required(ErrorMessage = "{0}不能为空")]
        public virtual int OrderID { set; get; }
    }
}
