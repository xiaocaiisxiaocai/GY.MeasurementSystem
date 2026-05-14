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
    public class WorkSelectModel : NotifyModel
    {
        [Display(Name = "作业员"), NotDisplayRequired(), Required(ErrorMessage = "{0}不能为空"), LegacyMaxLengthAttribute(255, ErrorMessage = "{0}长度不能大于{1}"), Render(RenderType.Text)]
        public virtual string Operator { set; get; }

        [Display(Name = "工单号码"), NotDisplayRequired(), Required(ErrorMessage = "{0}不能为空"), LegacyMaxLengthAttribute(255, ErrorMessage = "{0}长度不能大于{1}"), Render(RenderType.Text)]
        public virtual string WorkOrderID { set; get; }

        [Display(Name = "产品类型"), NotDisplayRequired(), Required(ErrorMessage = "{0}不能为空"), GuidCheck(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox)]
        public virtual Guid ProductTypeID { set; get; }

        [Display(Name = "产品代码"), NotDisplayRequired(), Required(ErrorMessage = "{0}不能为空"), GuidCheck(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox)]
        public virtual Guid ProductID { set; get; }

        [Display(Name = "测试站点"), NotDisplayRequired(), Required(ErrorMessage = "{0}不能为空"), GuidCheck(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox)]
        public virtual Guid StationID { set; get; }

        [Display(Name = "测试序列"), NotDisplayRequired(), Required(ErrorMessage = "{0}不能为空"), GuidCheck(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox)]
        public virtual Guid SpecID { set; get; }
    }
}
