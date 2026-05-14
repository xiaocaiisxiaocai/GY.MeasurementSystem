using Incht.Windows.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.ViewModel
{
    public class SpecInfoModifyModel : NotifyModel
    {
        [Display(Name = "主键"), Required(ErrorMessage = "{0}不能为空")]
        public virtual Guid SeqID { set; get; }
        
        [Display(Name = "测试规格"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string SeqName { set; get; }

        [Display(Name = "所属工站"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox)]
        public virtual Guid StationID { set; get; }

        [Display(Name = "所属产品信息"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.ComboBox)]
        public virtual Guid ProductID { set; get; }

        [Display(Name = "工作波长"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string CenterWavelenghs { set; get; }

        [Display(Name = "开始波长"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual double WavelenghStart { set; get; }

        [Display(Name = "结束波长"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual double WavelenghEnd { set; get; }

        [Display(Name = "步长"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual double WavelenghStep { set; get; }

        [Display(Name = "温度设置"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual string TempSetting { set; get; }

        [Display(Name = "规格数据"), Render(RenderType.Text)]
        public virtual string SeqData { set; get; }

        [Display(Name = "创建时间"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.DateTime)]
        public virtual DateTime CreateTime { set; get; }

        [Display(Name = "更新时间"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.DateTime)]
        public virtual DateTime UpdateTime { set; get; }

        [Display(Name = "规格版本"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual int SeqVersion { set; get; }

        [Display(Name = "规格状态"), Required(ErrorMessage = "{0}不能为空"), Render(RenderType.Text)]
        public virtual int SeqStatus { set; get; }
    }
}
