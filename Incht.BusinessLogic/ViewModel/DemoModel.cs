using Incht.Windows.Identity;
using Incht.Windows.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.ViewModel
{
    /// <summary>
    /// 演示内容
    /// </summary>
    public class DemoModel : NotifyModel
    {
        [Display(Name = "可编辑文本", Order = 3), Render(RenderType.Text)]
        public virtual string Text1 { set; get; } = "test";
        [Display(Name = "禁止编辑文本", Order = 1), EditRoles("8186a302-4dd2-4e3e-a37c-1c62528d05e7"), Render(RenderType.ComboBox)]
        public virtual string Text2 { set; get; } = "test";
        [Display(Name = "禁止查看文本", Order = 2), ViewRoles("8186a302-4dd2-4e3e-a37c-1c62528d05e7"), Render(RenderType.Text)]
        public virtual string Text3 { set; get; } = "test";
    }
}
