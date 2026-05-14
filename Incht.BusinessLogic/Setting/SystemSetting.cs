using Incht.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.Setting
{
    [ProfileClass("Setting.ini", "System")]
    public class SystemSetting
    {
        /// <summary>
        /// 安全秘钥
        /// </summary>
        [ProfileFeild("Secretkey")]
        public string Secretkey { set; get; } = "";
        
        /// <summary>
        /// 系统标题
        /// </summary>
        [ProfileFeild("AppTitle")]
        public string AppTitle { set; get; } = "自动测试平台系统";

        /// <summary>
        /// 客户名称
        /// </summary>
        [ProfileFeild("CustomerName")]
        public string CustomerName { set; get; } = "演示版本";
        
        /// <summary>
        /// 客户Logo
        /// </summary>
        [ProfileFeild("CustomerLogo")]
        public string CustomerLogo { set; get; } = "logo.bmp";

        /// <summary>
        /// 启用系统类型
        /// </summary>
        [ProfileFeild("EnabledSystemTypes")]
        public int[] EnabledSystemTypes { set; get; } = new int[] { 1, 2, 3, 10, 0 };

        /// <summary>
        /// 同时测试数量
        /// </summary>
        [ProfileFeild("SimultaneousNumber")]
        public int SimultaneousNumber { set; get; } = 4;


        /// <summary>
        /// 回损读取时间s
        /// </summary>
        [ProfileFeild("RetrunLosssTime")]
        public double RetrunLosssTime { set; get; } = 3D;

        /// <summary>
        /// 回损补偿3dB
        /// </summary>
        [ProfileFeild("RetrunLosssCompensation")]
        public double RetrunLosssCompensation { set; get; } = 3D;

        /// <summary>
        /// 归零值超时时间
        /// </summary>
        [ProfileFeild("ReferencesTimeOut")]
        public double ReferencesTimeOut { set; get; } = 120;
        
        /// <summary>
        /// 补偿
        /// </summary>
        [ProfileFeild("CompensationRange")]
        public double CompensationRange { set; get; } = 0.00D;

        /// <summary>
        /// 启用光源检查
        /// </summary>
        [ProfileFeild("CheckOpticalSource")]
        public bool CheckOpticalSource { set; get; } = false;

        /// <summary>
        /// 光源阈值
        /// </summary>
        [ProfileFeild("OpticalSourceThreshold")]
        public double OpticalSourceThreshold { set; get; } = -10D;

        /// <summary>
        /// 检查插损
        /// </summary>
        [ProfileFeild("CheckInsertionLoss")]
        public bool CheckInsertionLoss { set; get; } = false;

        /// <summary>
        /// 插损阈值
        /// </summary>
        [ProfileFeild("InsertionLossThreshold")]
        public double InsertionLossThreshold { set; get; } = -0.01D;

        /// <summary>
        /// SN重复扫描类型
        /// </summary>
        [ProfileFeild("DuplicationCheckType")]
        public int DuplicationCheckType { set; get; } = 0;

        /// <summary>
        /// 启用规格审核
        /// </summary>
        [ProfileFeild("EnabledAudit")]
        public bool EnabledAudit  { set; get; } = true;

        /// <summary>
        /// 温度设置
        /// </summary>
        [ProfileFeild("TemperatureSetting")]
        public int[] TemperatureSetting { set; get; } = new int[] { 0, 0, 0 };

        /// <summary>
        /// Chip检查数量
        /// </summary>
        [ProfileFeild("ChipCount")]
        public int ChipCount { set; get; } = 1000;

        /// <summary>
        /// 显示失败框 0,继续测试 1,提示框 2,直接停止测试
        /// </summary>

        [ProfileFeild("TestFailTreatmentType")]
        public int TestFailTreatmentType { get; set; } = 0;

        /// <summary>
        /// 插损计算类型
        /// </summary>
        [ProfileFeild("CalculateILType")]
        public int CalculateILType { set; get; } = 0;
        /// <summary>
        /// 隔离度计算类型
        /// </summary>
        [ProfileFeild("CalculateISOType")]
        public int CalculateISOType { set; get; } = 0;

        /// <summary>
        /// 回损度计算类型
        /// </summary>
        [ProfileFeild("CalculateRLType")]
        public int CalculateRLType { set; get; } = 0;

        /// <summary>
        /// 启用PDL扫描
        /// </summary>
        [ProfileFeild("EnabledPDLSweep")]
        public bool EnabledPDLSweep { set; get; } = true;

        /// <summary>
        /// 附加损耗补偿
        /// </summary>
        [ProfileFeild("ExtraLosssCompensation")]
        public double ExtraLosssCompensation { set; get; } = 0D;

        public string SaveExcelPath { set; get; }

    }
}
