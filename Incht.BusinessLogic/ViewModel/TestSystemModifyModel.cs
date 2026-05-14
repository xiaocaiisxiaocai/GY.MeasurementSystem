extern alias CPITWindowsLegacy;
using Incht.Windows.Identity;
using Incht.Windows.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using LegacyMaxLengthAttribute = CPITWindowsLegacy::System.ComponentModel.DataAnnotations.MaxLengthAttribute;

namespace Incht.BusinessLogic.ViewModel
{
    public class TestSystemModifyModel : NotifyModel
    {
        [Display(Name = "主键"), Required(ErrorMessage = "{0}不能为空")]
        public virtual Guid SystemID { set; get; }

        [Display(Name = "所属测试组"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox), EditRoles("D3690C62-0B4E-45B4-B157-5B51FC871332")]
        public virtual Guid TestGroupID { set; get; }

        [Display(Name = "测试项名称"), Required(ErrorMessage = "{0}不能为空"), LegacyMaxLengthAttribute(255, ErrorMessage = "{0}长度不能大于{1}"), Render(RenderType.Text)]
        public virtual string SystemName { set; get; }

        [Display(Name = "友好名称"), Required(ErrorMessage = "{0}不能为空"), LegacyMaxLengthAttribute(255, ErrorMessage = "{0}长度不能大于{1}"), Render(RenderType.Text)]
        public virtual string DisplayName { set; get; }

        [Display(Name = "计算函数"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox)]
        public virtual string SystemTypeID { set; get; }

        [Display(Name = "默认设置"), Render(RenderType.Text), LegacyMaxLengthAttribute(500, ErrorMessage = "{0}长度不能大于{1}")]
        public virtual string DefaultSetting { set; get; }

        [Display(Name = "默认符号"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox)]
        public virtual string DefaultComputeSign { set; get; }

        [Display(Name = "温度设置"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox)]
        public virtual int TemperatureSetting { set; get; }

        [Display(Name = "端口"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Custom, "UserControlPortSetting")]
        public virtual int PortSetting { set; get; }

        [Display(Name = "排序"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.NumericUpDown)]
        public virtual int OrderID { set; get; }
    }
}
