using Incht.Windows.Identity;
using Incht.Windows.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.ViewModel
{
    public class SystemSettingModel : NotifyModel
    {

        [Display(Name = "系统标题"), Required(ErrorMessage = "{0}不能为空")]
        public virtual string AppTitle { set; get; } = "自动测试平台系统";

        [Display(Name = "客户名称"), Required(ErrorMessage = "{0}不能为空")]
        public virtual string CustomerName { set; get; } = "演示版本";

        [Display(Name = "客户Logo"), Required(ErrorMessage = "{0}不能为空")]
        public virtual string CustomerLogo { set; get; } = "logo.bmp";
        
        [Display(Name = "回损读取时间"), Required(ErrorMessage = "{0}不能为空")]
        public virtual double RetrunLosssTime { set; get; } = 3D;

        [Display(Name = "回损补偿"), Required(ErrorMessage = "{0}不能为空")]
        public virtual double RetrunLosssCompensation { set; get; } = 3D;

        [Display(Name = "归零值有效时间"), Required(ErrorMessage = "{0}不能为空")]
        public virtual double ReferencesTimeOut { set; get; } = 120;

        [Display(Name = "补偿"), Required(ErrorMessage = "{0}不能为空")]
        public virtual double CompensationRange { set; get; } = 0.00D;

        [Display(Name = "启用光源检查"), Required(ErrorMessage = "{0}不能为空")]
        public virtual bool CheckOpticalSource { set; get; } = false;

        [Display(Name = "光源阈值"), Required(ErrorMessage = "{0}不能为空")]
        public virtual double OpticalSourceThreshold { set; get; } = -10D;

        [Display(Name = "检查插损"), Required(ErrorMessage = "{0}不能为空")]
        public virtual bool CheckInsertionLoss { set; get; } = false;

        [Display(Name = "插损阈值"), Required(ErrorMessage = "{0}不能为空")]
        public virtual double InsertionLossThreshold { set; get; } = -0.01D;

        [Display(Name = "SN重复扫描类型"), Required(ErrorMessage = "{0}不能为空")]
        public virtual int DuplicationCheckType { set; get; } = 0;

        [Display(Name = "启用规格审核"), Required(ErrorMessage = "{0}不能为空")]
        public virtual bool EnabledAudit { set; get; } = true;

        [Display(Name = "常温等待设置"), Required(ErrorMessage = "{0}不能为空")]
        public virtual int TemperatureSetting1 { set; get; } = 0;
        [Display(Name = "低温等待设置"), Required(ErrorMessage = "{0}不能为空")]
        public virtual int TemperatureSetting2 { set; get; } = 0;
        [Display(Name = "高温等待设置"), Required(ErrorMessage = "{0}不能为空")]
        public virtual int TemperatureSetting3 { set; get; } = 0;

        [Display(Name = "Chip 测试取样数量"), Required(ErrorMessage = "{0}不能为空")]
        public virtual int ChipCount { set; get; } = 1000;

        [Display(Name = "测试失败处理方法"), Required(ErrorMessage = "{0}不能为空")]
        public virtual int TestFailTreatmentType { set; get; } = 1;

        [Display(Name = "计算插损方法"), Required(ErrorMessage = "{0}不能为空")]
        public virtual int CalculateILType { set; get; } = 0;

        [Display(Name = "计算隔离度方法"), Required(ErrorMessage = "{0}不能为空")]
        public virtual int CalculateISOType { set; get; } = 0;
        [Display(Name = "计算回损方法"), Required(ErrorMessage = "{0}不能为空")]
        public virtual int CalculateRLType { set; get; } = 0;
        [Display(Name = "启用PDL扫描"), Required(ErrorMessage = "{0}不能为空")]
        public virtual bool EnabledPDLSweep { set; get; } = true;

        [Display(Name = "附加损耗补偿"), Required(ErrorMessage = "{0}不能为空")]
        public virtual double ExtraLosssCompensation { set; get; } = 0;
    }
}
