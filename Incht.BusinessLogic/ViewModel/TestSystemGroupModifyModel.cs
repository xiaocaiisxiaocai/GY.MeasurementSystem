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
    /// <summary>
    /// 测试组
    /// </summary>
    public class TestSystemGroupModifyModel : NotifyModel
    {
        [Display(Name = "所属规格"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox), EditRoles("D3690C62-0B4E-45B4-B157-5B51FC871332")]
        public virtual Guid ProductClassID { set; get; }

        [Display(Name = "主键"), Required(ErrorMessage = "{0}不能为空")]
        public virtual Guid TestGroupID { set; get; }

        [Display(Name = "测试组名称"), Required(ErrorMessage = "{0}不能为空"), LegacyMaxLengthAttribute(100, ErrorMessage = "{0} 长度不能大于 {1}"), Render(RenderType.Text)]
        public virtual string TestGroupName { set; get; }

        [Display(Name = "测试组描述/提示"), LegacyMaxLengthAttribute(500, ErrorMessage = "{0} 长度不能大于 {1}"), Render(RenderType.MultilineText)]
        public virtual string TestGroupText { set; get; }

        [Display(Name = "测试设置"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox)]
        public virtual string TestGroupSetting { set; get; }

        [Display(Name = "测试类型"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox)]
        public virtual string TestGroupTestType { set; get; }

        [Display(Name = "排序"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Custom, "UserControlTestGroupOrder")]
        public virtual int OrderID { set; get; }
    }
}
