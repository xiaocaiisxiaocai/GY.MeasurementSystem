using Incht.Common.Extensions;
using Incht.MeasurementSystem.Framework.BaseSettings;
using Incht.MeasurementSystem.Framework.Calculate.TestData;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Framework.Calculate.Measuring
{
    public static class PointTestMeasuring
    {
        public static bool IsRegisred { private set; get; } = false;
        public static void Regisry()
        {
            if (IsRegisred)
                return;

            IsRegisred = true;
            MeasuringManager.RegisryCalculate("TestPointIL", TestPointIL);
            MeasuringManager.RegisryCalculate("TestPointPDL", TestPointPDL);
            MeasuringManager.RegisryCalculate("TestPointEL", TestPointEL);
            MeasuringManager.RegisryCalculate("TestPointCR", TestPointCR);
            MeasuringManager.RegisryCalculate("TestPointUniformity", TestPointUniformity);
            MeasuringManager.RegisryCalculate("TestPointWDL", TestPointWDL);
            MeasuringManager.RegisryCalculate("TestPointTDL", TestPointTDL);
            MeasuringManager.RegisryCalculate("TestPointRL", TestPointRL);
        }

        /// <summary>
        /// 回损测试
        /// </summary>
        /// <param name="testDataCollection"></param>
        /// <param name="temp"></param>
        /// <param name="port"></param>
        /// <param name="pSetting"></param>
        /// <returns></returns>
        [Display(Name = "点测 回波损耗 测试")]
        private static double TestPointRL(ReferenceData referenceData, TestDataCollection testDataCollection, string testType, string temp, int port, string pSetting)
        {
            var rlTestData = testDataCollection.GetTestData(testType, "Point");
            if (rlTestData == null)
            {
                throw new MeasuringException("没有计算RL所需测试数据");
            }

            var wl = pSetting.CastTo(double.MaxValue);
            if (wl == double.MinValue)
                throw new MeasuringException("波长设置错误");

            var item = rlTestData.GetDataItem(temp, port, wl);
            var refR = referenceData.GetReference(2, 1, wl);
            if (item == null || refR == null)
            {
                throw new MeasuringException("没有计算RL所需测试数据");
            }

            var value = double.MinValue; //回损结果
            var valueR = item.IL; //读取回损
            var valueS = refR.IL; //系统回损
            var AbsS = Math.Abs(valueS); //系统回损绝对值
            if (Math.Abs(valueR) > AbsS)
            {
                //RL读取值小于系统值时候，
                if (AbsS >= 60D)
                    value = 60d;
                else if (AbsS >= 58D)
                    value = 58d;
                else
                    value = Math.Round(AbsS, 1);
            }
            else
            {
                var cR = MeasuringManager.Convert_dBm2mW(valueR + Windows.IniProfile<BusinessLogic.Setting.SystemSetting>.Instance.Profile.RetrunLosssCompensation);
                var cS = MeasuringManager.Convert_dBm2mW(valueS + Windows.IniProfile<BusinessLogic.Setting.SystemSetting>.Instance.Profile.RetrunLosssCompensation);
                var rl = MeasuringManager.Convert_mW2dBm(cR - cS);

                value = Math.Round(
                        Math.Min(Math.Abs(rl), AbsS),
                        1);

            }
            return value;
        }


        /// <summary>
        /// 插损
        /// </summary>
        /// <param name="testDataCollection"></param>
        /// <param name="temp"></param>
        /// <param name="port"></param>
        /// <param name="pSetting"></param>
        /// <returns></returns>
        [Display(Name = "点测 插入损耗测试")]
        private static double TestPointIL(ReferenceData referenceData, TestDataCollection testDataCollection, string testType, string temp, int port, string pSetting)
        {
            var pointTestData = testDataCollection.GetTestData(testType, "Point", "PointPDL");
            if (pointTestData == null)
            {
                throw new MeasuringException("没有计算IL所需测试数据");
            }

            var wl = pSetting.CastTo(double.MinValue);
            if (wl == double.MinValue)
                throw new MeasuringException("波长设置错误");

            var item = pointTestData.GetDataItem(temp, port, wl);
            if (item == null)
            {
                throw new MeasuringException("没有计算IL所需测试数据");
            }

            var value = item == null ? double.MinValue : Math.Round(Math.Abs(item.IL), 3);
            return value;
        }

        [Display(Name = "点测 偏振损耗测试")]
        private static double TestPointPDL(ReferenceData referenceData, TestDataCollection testDataCollection, string testType, string temp, int port, string pSetting)
        {
            var pointTestData = testDataCollection.GetTestData(testType, "PointPDL");
            if (pointTestData == null)
            {
                throw new MeasuringException("没有计算PDL所需测试数据");
            }
            var wl = pSetting.CastTo(double.MaxValue);

            if (wl == double.MinValue)
                throw new MeasuringException("波长设置错误");
            var item = pointTestData.GetDataItem(temp, port, wl);
            var value = (item == null || item.PDL == double.MinValue) ? double.MinValue : Math.Round(Math.Abs(item.PDL), 3);
            return value;
        }

        [Display(Name = "点测 附加损耗测试")]
        private static double TestPointEL(ReferenceData referenceData, TestDataCollection testDataCollection, string testType, string temp, int port, string pSetting)
        {
            var pointTestData = testDataCollection.GetTestData(testType, "Point", "PointPDL");
            if (pointTestData == null)
            {
                throw new MeasuringException("没有计算EL所需测试数据");
            }

            var wl = pSetting.CastTo(double.MaxValue);
            if (wl == double.MinValue)
                throw new MeasuringException("波长设置错误");

            var testData = pointTestData.GetTestData();
            if (!testData.ContainsKey(temp))
            {
                throw new MeasuringException("没有计算EL所需测试数据");
            }
            var data = testData[temp];
            var el = 0D;
            var setting = TestPortSetting.Get(port);
            foreach (var item in data)
            {
                var ch = item.Key;
                if (ch < 1 || !item.Value.ContainsKey(wl))
                    continue;

                var chSetting = TestPortSetting.Get(ch);
                if (chSetting.DataID != setting.DataID)
                    continue;

                var testItem = item.Value[wl];
                if (testItem.IL == double.MinValue)
                    continue;

                el += MeasuringManager.Convert_dBm2mW(testItem.IL);
            }
            el = -1 * MeasuringManager.Convert_mW2dBm(el) + Windows.IniProfile<BusinessLogic.Setting.SystemSetting>.Instance.Profile.ExtraLosssCompensation;

            //return Math.Abs(Math.Round(el, 3));
            return Math.Round(el, 3);
        }

        [Display(Name = "点测 分光比测试")]
        private static double TestPointCR(ReferenceData referenceData, TestDataCollection testDataCollection, string testType, string temp, int port, string pSetting)
        {
            var pointTestData = testDataCollection.GetTestData(testType, "Point", "PointPDL");
            if (pointTestData == null)
            {
                throw new MeasuringException("没有计算CR所需测试数据");
            }

            /*
            var wl = pSetting.CastTo(double.MinValue);
            if (wl == double.MinValue)
                throw new MeasuringException("波长设置错误");

            var item = pointTestData.GetDataItem(temp, port, wl);
            if (item == null)
            {
                throw new MeasuringException("没有计算CR所需测试数据");
            }
            var refpower = referenceData.GetReference(1, port, wl);
            var power = item.Power + Windows.IniProfile<BusinessLogic.Setting.SystemSetting>.Instance.Profile.ExtraLosssCompensation;
            var cr = MeasuringManager.Convert_dBm2mW(power - refpower.Power);
            cr = Math.Round(cr * 100D, 2);
            */

            var wl = pSetting.CastTo(double.MaxValue);
            if (wl == double.MinValue)
                throw new MeasuringException("波长设置错误");

            var testData = pointTestData.GetTestData();
            if (!testData.ContainsKey(temp))
            {
                throw new MeasuringException("没有计算CL所需测试数据");
            }
            var data = testData[temp];
            var inPower = 0D;
            var allPower = 0D;

            var setting = TestPortSetting.Get(port);
            foreach (var item in data)
            {
                var ch = item.Key;
                if (ch < 1 || !item.Value.ContainsKey(wl))
                    continue;

                var chSetting = TestPortSetting.Get(ch);
                if (chSetting.DataID != setting.DataID)
                    continue;

                var testItem = item.Value[wl];
                if (testItem.Power == double.MinValue)
                    continue;

                var power = MeasuringManager.Convert_dBm2mW(testItem.IL);
                if (port == ch)
                    inPower = power;

                allPower += power;
            }
            var cr = allPower == 0D ? 0D : inPower / allPower;
            cr = Math.Round(cr * 100D, 2);
            return cr;
        }


        [Display(Name = "点测 均一性测试")]
        private static double TestPointUniformity(ReferenceData referenceData, TestDataCollection testDataCollection, string testType, string temp, int port, string pSetting)
        {
            var pointTestData = testDataCollection.GetTestData(testType, "Point", "PointPDL");
            if (pointTestData == null)
            {
                throw new MeasuringException("没有计算Uniformity所需测试数据");
            }

            var wl = pSetting.CastTo(double.MaxValue);
            if (wl == double.MinValue)
                throw new MeasuringException("波长设置错误");

            var testData = pointTestData.GetTestData();
            if (!testData.ContainsKey(temp))
            {
                throw new MeasuringException("没有计算Uniformity所需测试数据");
            }
            var data = testData[temp];

            var setting = TestPortSetting.Get(port);
            var powers = new List<double>();
            foreach (var item in data)
            {
                var ch = item.Key;
                if (ch < 1 || !item.Value.ContainsKey(wl))
                    continue;

                var chSetting = TestPortSetting.Get(ch);
                if (chSetting.DataID != setting.DataID)
                    continue;

                var testItem = item.Value[wl];
                if (testItem.IL == double.MinValue)
                    continue;

                powers.Add(testItem.IL);
            }

            var value = powers.Count < 1 ?
                double.MinValue :
                Math.Round(powers.Max() - powers.Min(), 3);
            return value;
        }

        [Display(Name = "点测 波长相关损耗测试")]
        private static double TestPointWDL(ReferenceData referenceData, TestDataCollection testDataCollection, string testType, string temp, int port, string pSetting)
        {
            var pointTestData = testDataCollection.GetTestData(testType, "Point", "PointPDL");
            //var pointTestData = testDataCollection.GetTestData(testType, "None");
            if (pointTestData == null)
            {
                throw new MeasuringException("没有计算WDL所需测试数据");
            }
            var testData = pointTestData.GetTestData();
            if (!testData.ContainsKey(temp))
            {
                throw new MeasuringException("没有计算WDL所需测试数据");
            }
            if (!testData[temp].ContainsKey(port))
            {
                throw new MeasuringException("没有计算WDL所需测试数据");
            }
            var data = testData[temp][port];

            //foreach (var d in data)
            //{
            //    if (d.Value.PDL == 999)
            //}


            var max = double.MinValue;
            var min = double.MaxValue;

            foreach (var item in data)
            {
                if (item.Value.PDL != 999)
                    continue;
                var testItem = item.Value;
                if (testItem.IL == double.MinValue)
                    continue;
                //max = Math.Max(max, testItem.IL);
                //min = Math.Min(min, testItem.IL);

                max = Math.Max(max, Math.Abs(testItem.IL));
                min = Math.Min(min, Math.Abs(testItem.IL));
            }
            var value = max == double.MinValue || min == double.MinValue ?
                double.MinValue : Math.Round(max - min, 3);

            return value;
        }

        [Display(Name = "点测 温度相关损耗测试")]
        private static double TestPointTDL(ReferenceData referenceData, TestDataCollection testDataCollection, string testType, string temp, int port, string pSetting)
        {
            var pointTestData = testDataCollection.GetTestData(testType, "Point", "PointPDL");
            if (pointTestData == null)
            {
                throw new MeasuringException("没有计算TDL所需测试数据");
            }
            var testData = pointTestData.GetTestData();
            if (!testData.ContainsKey(temp))
            {
                throw new MeasuringException("没有计算TDL所需测试数据");
            }

            var wl = pSetting.CastTo(double.MaxValue);
            if (wl == double.MinValue)
                throw new MeasuringException("波长设置错误");

            var max = double.MinValue;
            var min = double.MaxValue;
            foreach (var data in testData.Values)
            {
                if (!data.ContainsKey(port))
                {
                    throw new MeasuringException("没有计算TDL所需测试数据");
                }
                var item = data[port];
                if (!item.ContainsKey(wl))
                    continue;
                var testItem = item[wl];
                if (testItem.Power == double.MinValue || testItem.IL == double.MinValue)
                    continue;
                max = Math.Max(max, testItem.Power);
                min = Math.Min(min, testItem.Power);
            }

            var value = max == double.MinValue || min == double.MinValue ?
                double.MinValue : Math.Round(max - min, 3);

            return value;
        }
    }
}
