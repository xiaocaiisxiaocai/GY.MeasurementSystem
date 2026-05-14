using Incht.Common.Extensions;
using Incht.MeasurementSystem.Framework.Calculate.TestData;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Framework.Calculate.Measuring
{
    public static class SwetpTestMeasuring
    {
        private const double bwSetting = 6.5D;
        public static bool IsRegisred { private set; get; } = false;
        public static void Regisry()
        {
            if (IsRegisred)
                return;

            IsRegisred = true;

            MeasuringManager.RegisryCalculate("TestCWL", TestCWL);
            MeasuringManager.RegisryCalculate("TestCWLAccuracy", TestCWLAccuracy);
            MeasuringManager.RegisryCalculate("TestBandwidth", TestBandwidth);
            MeasuringManager.RegisryCalculate("TestRipple", TestRipple);
            MeasuringManager.RegisryCalculate("TestInsertionLoss", TestInsertionLoss);
            MeasuringManager.RegisryCalculate("TestPeakIL", TestPeakIL);
            MeasuringManager.RegisryCalculate("TestIsolation", TestIsolation);
            MeasuringManager.RegisryCalculate("TestChannelUniformity", TestChannelUniformity);
            MeasuringManager.RegisryCalculate("TestChipUniformity", TestChipUniformity);
            MeasuringManager.RegisryCalculate("TestPolarizationDependentLoss", TestPolarizationDependentLoss);
            MeasuringManager.RegisryCalculate("TestReturnLossOut", TestReturnLoss);
        }

        [Display(Name = "扫描 CWL测试")]
        private static double TestCWL(ReferenceData referenceData, TestDataCollection testDataCollection, string testType, string temp, int port, string pSetting)
        {
            var testData = testDataCollection.GetTestData(testType, "Swept", "SweptPDL");
            if (testData == null)
            {
                throw new MeasuringException("没有计算CWL所需测试数据");
            }
            var list = testData.GetDataList(temp, port);
            if (list.Count < 1)
            {
                throw new MeasuringException("没有计算CWL所需测试数据");
            }

            var items = MeasuringManager.GetItemSettings(pSetting);
            var type = GetSettingType(items);
            var cw = GetSettingCenterWaveLength(items);
            var db = GetSettingDB(items);
            var wl = GetCenterWaveLength(list.ToList(), type, cw, db, bwSetting);
            return wl;
        }


        /// <summary>
        /// 计算中心波长
        /// </summary>
        /// <param name="referenceData"></param>
        /// <param name="testDataCollection"></param>
        /// <param name="temp"></param>
        /// <param name="port"></param>
        /// <param name="pSetting"></param>
        /// <returns></returns>
        [Display(Name = "扫描 CWL Accuracy测试")]
        private static double TestCWLAccuracy(ReferenceData referenceData, TestDataCollection testDataCollection, string testType, string temp, int port, string pSetting)
        {
            var testData = testDataCollection.GetTestData(testType, "Swept", "SweptPDL");
            if (testData == null)
            {
                throw new MeasuringException("没有计算CWL所需测试数据");
            }
            var list = testData.GetDataList(temp, port);
            if (list.Count < 1)
            {
                throw new MeasuringException("没有计算CWL所需测试数据");
            }

            var items = MeasuringManager.GetItemSettings(pSetting);
            var type = GetSettingType(items);
            var cw = GetSettingCenterWaveLength(items);
            var db = GetSettingDB(items);
            var wl = GetCenterWaveLength(list.ToList(), type, cw, db, bwSetting);
            if (cw < 1 || wl == double.MinValue)
                return double.MinValue;

            return Math.Round(Math.Abs(wl - cw), 3);
        }


        /// <summary>
        /// 计算带宽
        /// </summary>
        /// <param name="referenceData"></param>
        /// <param name="testDataCollection"></param>
        /// <param name="temp"></param>
        /// <param name="port"></param>
        /// <param name="pSetting"></param>
        /// <returns></returns>
        [Display(Name = "扫描 Bandwidth测试")]
        private static double TestBandwidth(ReferenceData referenceData, TestDataCollection testDataCollection, string testType, string temp, int port, string pSetting)
        {
            var testData = testDataCollection.GetTestData(testType, "Swept", "SweptPDL");
            if (testData == null)
            {
                throw new MeasuringException("没有计算Bandwidth所需测试数据");
            }
            var list = testData.GetDataList(temp, port);
            if (list.Count < 1)
            {
                throw new MeasuringException("没有计算Bandwidth所需测试数据");
            }

            var items = MeasuringManager.GetItemSettings(pSetting);
            var type = GetSettingType(items);
            var cw = GetSettingCenterWaveLength(items);
            var db = GetSettingDB(items);
            var wl = GetBandwidth(list.ToList(), type, cw, db, bwSetting);
            return wl;
        }

        /// <summary>
        /// 计算Ripple
        /// </summary>
        /// <param name="referenceData"></param>
        /// <param name="testDataCollection"></param>
        /// <param name="temp"></param>
        /// <param name="port"></param>
        /// <param name="pSetting"></param>
        /// <returns></returns>
        [Display(Name = "扫描 Ripple测试")]
        private static double TestRipple(ReferenceData referenceData, TestDataCollection testDataCollection, string testType, string temp, int port, string pSetting)
        {
            var testData = testDataCollection.GetTestData(testType, "Swept", "SweptPDL");
            if (testData == null)
            {
                throw new MeasuringException("没有计算Ripple所需测试数据");
            }
            var data = testData.GetDataList(temp, port);
            if (data.Count < 1)
            {
                throw new MeasuringException("没有计算Ripple所需测试数据");
            }

            var list = GetSettingData(data.ToList(), pSetting, 0);
            if (list.Count < 1)
                return double.MinValue;
            var maxIL = list.Max();
            var minIL = list.Min();
            if (maxIL == double.MinValue || minIL == double.MinValue)
                return double.MinValue;

            return Math.Round((maxIL - minIL), 3);
        }

        /// <summary>
        /// 计算插损
        /// </summary>
        /// <param name="referenceData"></param>
        /// <param name="testDataCollection"></param>
        /// <param name="temp"></param>
        /// <param name="port"></param>
        /// <param name="pSetting"></param>
        /// <returns></returns>
        [Display(Name = "扫描 Insertion Loss测试")]
        private static double TestInsertionLoss(ReferenceData referenceData, TestDataCollection testDataCollection, string testType, string temp, int port, string pSetting)
        {
            var testData = testDataCollection.GetTestData(testType, "Swept", "SweptPDL");
            if (testData == null)
            {
                throw new MeasuringException("没有计算IL所需测试数据");
            }
            var data = testData.GetDataList(temp, port);
            if (data.Count < 1)
            {
                throw new MeasuringException("没有计算IL所需测试数据");
            }
            var list = GetSettingData(data.ToList(), pSetting, 0);
            if (list.Count < 1)
                return double.MinValue;

            var il = list.Min();
            if (il == double.MinValue)
                return double.MinValue;
            il = Math.Round(Math.Abs(il), 3);

            return il;
        }

        [Display(Name = "扫描 PeakIL测试")]
        private static double TestPeakIL(ReferenceData referenceData, TestDataCollection testDataCollection, string testType, string temp, int port, string pSetting)
        {
            var testData = testDataCollection.GetTestData(testType, "Swept", "SweptPDL");
            if (testData == null)
            {
                throw new MeasuringException("没有计算IL所需测试数据");
            }
            var data = testData.GetDataList(temp, port);
            if (data.Count < 1)
            {
                throw new MeasuringException("没有计算IL所需测试数据");
            }
            var list = GetSettingData(data.ToList(), pSetting, 0);
            if (list.Count < 1)
                return double.MinValue;

            var il = list.Max();
            if (il == double.MinValue)
                return double.MinValue;
            il = Math.Round(Math.Abs(il), 3);

            return il;
        }

        /// <summary>
        /// 计算隔离度
        /// </summary>
        /// <param name="referenceData"></param>
        /// <param name="testDataCollection"></param>
        /// <param name="temp"></param>
        /// <param name="port"></param>
        /// <param name="pSetting"></param>
        /// <returns></returns>
        [Display(Name = "扫描 Isolation测试")]
        private static double TestIsolation(ReferenceData referenceData, TestDataCollection testDataCollection, string testType, string temp, int port, string pSetting)
        {
            var testData = testDataCollection.GetTestData(testType, "Swept", "SweptPDL");
            if (testData == null)
            {
                throw new MeasuringException("没有计算ISO所需测试数据");
            }
            var data = testData.GetDataList(temp, port);
            if (data.Count < 1)
            {
                throw new MeasuringException("没有计算ISO所需测试数据");
            }
            var list = GetSettingData(data.ToList(), pSetting, 1);
            if (list.Count < 1)
                return double.MinValue;

            var iso = list.Max();
            if (iso == double.MinValue)
                return double.MinValue;

            var minIL = data.Select(q => GetPointItemValue(q, 0)).Max();
            iso = Math.Round(Math.Abs(iso - minIL), 3);

            return iso;
        }

        [Display(Name = "扫描 Total Isolation测试")]
        private static double TestTotalIsolation(ReferenceData referenceData, TestDataCollection testDataCollection, string testType, string temp, int port, string pSetting)
        {
            var testData = testDataCollection.GetTestData(testType, "Swept", "SweptPDL");
            if (testData == null)
            {
                throw new MeasuringException("没有计算ISO所需测试数据");
            }
            var tdata = testData.GetTestData();
            if (!tdata.ContainsKey(temp))
            {
                throw new MeasuringException("没有计算ISO所需测试数据");
            }
            var data = tdata[temp];
            if (data.Count < 1)
            {
                throw new MeasuringException("没有计算ISO所需测试数据");
            }

            var totaliso = double.MaxValue;
            foreach (var portData in data)
            {
                if (portData.Key == port)
                    continue;
                var pdata = portData.Value.Values.ToList();

                var list = GetSettingData(pdata, pSetting, 1);
                if (list.Count < 1)
                    continue;

                var iso = list.Max();
                if (iso == double.MinValue)
                    continue;

                var minIL = pdata.Select(q => GetPointItemValue(q, 0)).Max();
                iso = Math.Round(Math.Abs(iso - minIL), 3);
                totaliso = Math.Min(totaliso, iso);
            }
            if (totaliso == double.MaxValue)
                return double.MinValue;

            return totaliso;
        }

        /// <summary>
        /// 计算均匀性
        /// </summary>
        /// <param name="referenceData"></param>
        /// <param name="testDataCollection"></param>
        /// <param name="temp"></param>
        /// <param name="port"></param>
        /// <param name="pSetting"></param>
        /// <returns></returns>
        [Display(Name = "扫描 Channel Uniformity测试")]
        private static double TestChannelUniformity(ReferenceData referenceData, TestDataCollection testDataCollection, string testType, string temp, int port, string pSetting)
        {
            var testData = testDataCollection.GetTestData(testType, "Swept", "SweptPDL");
            if (testData == null)
            {
                throw new MeasuringException("没有计算Uniformity所需测试数据");
            }
            var list = new List<double>();
            var parallels = MeasuringManager.GetParallelSettings(pSetting);
            foreach (var parallel in parallels)
            {
                var items = MeasuringManager.GetItemSettings(parallel);
                var sport = GetSetingPort(items);
                var data = testData.GetData(temp, sport).Values.ToList();
                if (data.Count < 1)
                {
                    throw new MeasuringException("没有计算Uniformity所需测试数据");
                }

                var tempData = GetRangeData(data, items, 0);

                if (tempData.Count < 1)
                {
                    throw new MeasuringException("没有计算Uniformity所需测试数据");
                }
                list.Add(tempData.Min());
            }

            if (list.Count < 1)
            {
                throw new MeasuringException("没有计算Uniformity所需测试数据");
            }
            var max = list.Max();
            var min = list.Min();
            if (max == double.MinValue || min == double.MinValue)
                return double.MinValue;
            return Math.Abs(Math.Round(max - min, 3));
        }

        private static Dictionary<string, List<double>> uniformity;
        private const string uniformityFile = "Uniformity.data";
        /// <summary>
        /// 计算均匀性
        /// </summary>
        /// <param name="referenceData"></param>
        /// <param name="testDataCollection"></param>
        /// <param name="temp"></param>
        /// <param name="port"></param>
        /// <param name="pSetting"></param>
        /// <returns></returns>
        [Display(Name = "扫描 Chip Uniformity测试")]
        private static double TestChipUniformity(ReferenceData referenceData, TestDataCollection testDataCollection, string testType, string temp, int port, string pSetting)
        {

            var testData = testDataCollection.GetTestData(testType, "Swept", "SweptPDL");
            if (testData == null)
            {
                throw new MeasuringException("没有计算Uniformity所需测试数据");
            }

            if (uniformity == null)
            {
                if (System.IO.File.Exists(uniformityFile))
                {
                    var data = System.IO.File.ReadAllText(uniformityFile);
                    try
                    {
                        uniformity = data.FromJsonString<Dictionary<string, List<double>>>();
                    }
                    catch
                    {
                    }
                }
                if (uniformity == null)
                    uniformity = new Dictionary<string, List<double>>();
            }
            if (!uniformity.ContainsKey(pSetting))
                uniformity[pSetting] = new List<double>();

            var list = uniformity[pSetting];
            if (list.Count >= Windows.IniProfile<BusinessLogic.Setting.SystemSetting>.Instance.Profile.ChipCount)
                list.RemoveAt(0);

            var parallels = MeasuringManager.GetParallelSettings(pSetting);
            foreach (var parallel in parallels)
            {
                var items = MeasuringManager.GetItemSettings(parallel);
                var sport = GetSetingPort(items);
                var data = testData.GetData(temp, sport).Values.ToList();
                if (data.Count < 1)
                {
                    throw new MeasuringException("没有计算Uniformity所需测试数据");
                }

                var tempData = GetRangeData(data, items, 0);
                if (tempData.Count < 1)
                {
                    throw new MeasuringException("没有计算Uniformity所需测试数据");
                }
                list.Add(tempData.Min());
            }

            if (list.Count < 1)
            {
                throw new MeasuringException("没有计算Uniformity所需测试数据");
            }

            try
            {
                System.IO.File.WriteAllText(uniformityFile, uniformity.ToJsonString());
            }
            catch
            {

            }

            var max = list.Max();
            var min = list.Min();
            if (max == double.MinValue || min == double.MinValue)
                return double.MinValue;
            return Math.Abs(Math.Round(max - min, 3));
        }

        /// <summary>
        /// 计算PDL
        /// </summary>
        /// <param name="referenceData"></param>
        /// <param name="testDataCollection"></param>
        /// <param name="temp"></param>
        /// <param name="port"></param>
        /// <param name="pSetting"></param>
        /// <returns></returns>
        [Display(Name = "扫描 Polarization Dependent Loss测试")]
        private static double TestPolarizationDependentLoss(ReferenceData referenceData, TestDataCollection testDataCollection, string testType, string temp, int port, string pSetting)
        {
            var testData = testDataCollection.GetTestData(testType, "Swept", "SweptPDL");
            if (testData == null)
            {
                throw new MeasuringException("没有计算PDL所需测试数据");
            }
            var data = testData.GetData(temp, port).Values.ToList();
            if (data.Count < 1)
            {
                throw new MeasuringException("没有计算PDL所需测试数据");
            }
            var list = GetSettingData(data, pSetting, 3);
            if (list.Count < 1)
                return double.MinValue;

            var pdl = list.Max();
            if (pdl == double.MinValue)
                return double.MinValue;
            pdl = Math.Round(Math.Abs(pdl), 3);
            return pdl;
        }

        /// <summary>
        /// 计算出端回损
        /// </summary>
        /// <param name="referenceData"></param>
        /// <param name="testDataCollection"></param>
        /// <param name="temp"></param>
        /// <param name="port"></param>
        /// <param name="pSetting"></param>
        /// <returns></returns>
        [Display(Name = "扫描 Return Loss测试")]
        private static double TestReturnLoss(ReferenceData referenceData, TestDataCollection testDataCollection, string testType, string temp, int port, string pSetting)
        {
            var testData = testDataCollection.GetTestData(testType, "Swept", "SweptPDL");
            if (testData == null)
            {
                throw new MeasuringException("没有计算RL所需测试数据");
            }
            var data = testData.GetData(temp, port).Values.ToList();
            if (data.Count < 1)
            {
                throw new MeasuringException("没有计算RL所需测试数据");
            }
            var list = GetSettingData(data, pSetting, 2);
            if (list.Count < 1)
                return double.MinValue;
            var rl = list.Max();
            if (rl == double.MinValue)
                return double.MinValue;

            rl = Math.Round(Math.Abs(rl) + Windows.IniProfile<BusinessLogic.Setting.SystemSetting>.Instance.Profile.RetrunLosssCompensation, 3);
            return rl;
        }
        /// <summary>
        /// 回损测试
        /// </summary>
        /// <param name="testDataCollection"></param>
        /// <param name="temp"></param>
        /// <param name="port"></param>
        /// <param name="pSetting"></param>
        /// <returns></returns>
        [Display(Name = "点测 Return Loss测试")]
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


        private static int GetSetingPort(string[] settings)
        {
            var p = settings.FirstOrDefault(q => q.StartsWith("#"));
            if (string.IsNullOrEmpty(p))
                return 0;

            return p.Substring(1, p.Length - 1).CastTo(0);
        }

        private static string GetSettingType(string[] settings)
        {
            var type = settings.FirstOrDefault(q => q.StartsWith("type", StringComparison.OrdinalIgnoreCase));
            if (string.IsNullOrEmpty(type))
                type = "type1";

            return type.ToLower();
        }

        private static double GetSettingCenterWaveLength(string[] settings)
        {
            var setting = settings.FirstOrDefault(
                q => q.EndsWith("nm", StringComparison.OrdinalIgnoreCase) &&
                MeasuringManager.FormatSetting(q).IsDouble() &&
                MeasuringManager.FormatSetting(q).CastTo(double.MinValue) > 100D);
            if (string.IsNullOrEmpty(setting))
                setting = settings.FirstOrDefault(q => q.IsDouble() && q.CastTo(double.MinValue) > 100D);

            if (string.IsNullOrEmpty(setting))
                return 0D;

            return MeasuringManager.FormatSetting(setting).CastTo(double.MinValue);
        }

        private static double GetSettingDB(string[] settings)
        {
            var setting = settings.FirstOrDefault(
                q => q.EndsWith("db", StringComparison.OrdinalIgnoreCase));
            if (string.IsNullOrEmpty(setting))
                setting = settings.FirstOrDefault(q => q.IsDouble() && q.CastTo(double.MinValue) <= 100D);

            if (string.IsNullOrEmpty(setting))
                return 3D;

            return MeasuringManager.FormatSetting(setting).CastTo(3D);
        }

        private static double[] GetWaveLengths(List<PointTestItem> list, string type, double cw, double db, double bw)
        {
            var wls = new double[] { double.MinValue, double.MinValue };
            var tempData = list;
            if (cw > 0D) //在中心波长周围找
            {
                tempData = TakeData(list, cw - bw, cw + bw);
            }
            var maxItem = default(PointTestItem);
            if (type == "type1") //最小插损
            {
                maxItem = tempData.OrderByDescending(q => GetPointItemValue(q, 0)).FirstOrDefault();
            }
            else if (type == "type2") //波长
            {
                maxItem = tempData.FirstOrDefault(q => q.WaveLength == cw);
            }
            if (maxItem == null)
                return wls;
            var maxIL = GetPointItemValue(maxItem, 0);
            var index = list.FindIndex(q => q.WaveLength == maxItem.WaveLength);

            if (index == -1)
                return wls;
            var findIL = Math.Round(maxIL - db, 3);
            wls[0] = GetWaveLength(list, findIL, true, index);  //往左找
            wls[1] = GetWaveLength(list, findIL, false, index); //往右找

            return wls;
        }

        private static double GetCenterWaveLength(List<PointTestItem> list, string type, double cw, double db, double bw)
        {
            var wls = GetWaveLengths(list, type, cw, db, bw);
            if (wls[0] == double.MinValue || wls[1] == double.MinValue)
                return double.MinValue;
            return Math.Round((wls[0] + wls[1]) / 2, 3);
        }

        private static double GetBandwidth(List<PointTestItem> list, string type, double cw, double db, double bw)
        {
            var wls = GetWaveLengths(list, type, cw, db, bw);
            if (wls[0] == double.MinValue || wls[1] == double.MinValue)
                return double.MinValue;
            return Math.Abs(Math.Round((wls[0] - wls[1]), 3));
        }

        private static List<double> GetRangeData(List<PointTestItem> data, string[] settings, int dataType)
        {
            var tempData = new List<double>();
            var wls = new double[1];
            var ranges = MeasuringManager.GetRangeSettings(settings[0]);

            for (int i = 0; i < ranges.Length; i++)
            {
                var range = ranges[i];
                if (range.Equals("itu", StringComparison.OrdinalIgnoreCase))
                {
                    var type = GetSettingType(settings);
                    var cw = GetSettingCenterWaveLength(settings);
                    var db = GetSettingDB(settings);
                    var wl = GetCenterWaveLength(data, type, cw, db, bwSetting);
                    if (wl == double.MinValue)
                        throw new MeasuringException("ITU计算错误");

                    ranges[i] = wl.ToString();
                }
            }

            if (ranges.Length > 1)
            {
                wls = new double[2];
                wls[0] = MeasuringManager.GetWavelengthNm(ranges[0]);
                if (settings[0].IndexOf("±") > -1)
                {
                    wls = MeasuringManager.GetWavelengthRange(wls[0], "±", ranges[1]);
                }
                else
                {
                    wls[1] = MeasuringManager.GetWavelengthNm(ranges[1]);
                }
            }
            else
            {
                wls[0] = MeasuringManager.GetWavelengthNm(ranges[0]);
            }


            if (wls.Length > 1)
            {
                var wl1 = wls.Min();
                var wl2 = wls.Max();
                var taskData = TakeData(data, wl1, wl2);
                tempData.AddRange(taskData.Select(q => GetPointItemValue(q, dataType)));
            }
            else
            {
                var wl = wls[0];
                var taskData = GetPointItemSlopeValue(data, wl, dataType);
                tempData.Add(taskData);
            }

            return tempData;
        }

        private static List<double> GetSettingData(List<PointTestItem> data, string pSetting, int dataType = 0)
        {
            var datas = new List<double>();
            foreach (var setting in MeasuringManager.GetParallelSettings(pSetting))
            {
                var items = MeasuringManager.GetItemSettings(setting);
                datas.AddRange(GetRangeData(data, items, dataType));
            }

            return datas;
        }

        private static List<PointTestItem> TakeData(List<PointTestItem> data, double minWl, double maxWl)
        {
            return data.Where(q => q.WaveLength >= minWl && q.WaveLength <= maxWl).ToList();
        }

        private static double GetPointItemSlopeValue(List<PointTestItem> data, double wl, int dataType)
        {
            if (data.Count < 2)
                return double.MinValue;

            var waveLengthStep = Math.Round(data[1].WaveLength - data[0].WaveLength, 3);
            var minWaveLength = data[0].WaveLength;
            var maxWaveLength = data[data.Count - 1].WaveLength;

            if (wl < minWaveLength || wl > maxWaveLength || waveLengthStep == 0D)
                return double.MinValue;

            var interval = Math.Round(wl - minWaveLength, 3);
            var diffWL = Math.Round((interval * 1000D) % (waveLengthStep * 1000D) / 1000D, 3);
            var index = (int)Math.Truncate(interval / waveLengthStep);
            var result = double.MinValue;
            if (diffWL == 0D)
            {
                result = GetPointItemValue(data[index], dataType);
            }
            else
            {
                if (index + 1 >= data.Count)
                {
                    result = GetPointItemValue(data[data.Count - 1], 0);
                }
                else
                {
                    result = MeasuringManager.GetSlopeValue(
                           0,
                           GetPointItemValue(data[index], dataType),
                           waveLengthStep,
                           GetPointItemValue(data[index + 1], dataType),
                           diffWL);
                }
            }

            return result == double.MinValue ? result : Math.Round(result, 3);
        }

        private static double GetPointItemValue(PointTestItem item, int dataType)
        {
            var value = 0D;
            if (dataType < 3) // IL
            {
                var calType = Windows.IniProfile<BusinessLogic.Setting.SystemSetting>.Instance.Profile.CalculateILType;
                if (dataType == 1)
                    calType = Windows.IniProfile<BusinessLogic.Setting.SystemSetting>.Instance.Profile.CalculateISOType;
                else if (dataType == 2)
                    calType = Windows.IniProfile<BusinessLogic.Setting.SystemSetting>.Instance.Profile.CalculateRLType;

                switch (calType)
                {
                    case 1:
                        value = item.MaxPower;
                        break;
                    case 2:
                        value = item.MinPower;
                        break;
                    case 3:
                        value = item.AvgPower;
                        break;
                    default:
                        value = item.IL;
                        break;
                }
            }
            else
                value = item.PDL;

            return value;
        }

        private static double GetWaveLength(List<PointTestItem> data, double findIL, bool dir, int centerIndex)
        {
            var items = (dir ? data.Take(centerIndex).Reverse() : data.Skip(centerIndex)).ToList();

            var w1 = 0D;
            var l1 = 0D;
            var w2 = 0D;
            var l2 = 0D;

            var finded = false;

            w2 = items[0].WaveLength;
            l2 = GetPointItemValue(items[0], 0);

            foreach (var item in items)
            {
                w1 = item.WaveLength;
                l1 = GetPointItemValue(item, 0);
                finded =
                    findIL <= Math.Max(l1, l2) &&
                    findIL >= Math.Min(l1, l2);
                if (finded)
                    break;

                w2 = w1;
                l2 = l1;
            }

            if (!finded)
                return double.MinValue;

            w1 = MeasuringManager.GetSlopeValue(l1, w1, l2, w2, findIL);
            return Math.Round(w1, 3);
        }
    }
}
