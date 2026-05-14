using Incht.Common.Extensions;
using Incht.MeasurementSystem.Framework.Calculate.Measuring;
using Incht.MeasurementSystem.Framework.Calculate.TestData;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Framework.Calculate
{

    public static class MeasuringManager
    {
        /// <summary>
        /// 光速299792458
        /// </summary>
        public const double LightSpeed = 299792458d;

        /// <summary>
        /// 单位
        /// </summary>
        private static string[] units = new[] { "db", "nm", "g", "ghz", "t", "thz" };

        /// <summary>
        /// 波长标签
        /// </summary>

        private static string[] wlTags = new string[] { "itu", "cwl", "ch", "wl", "centerwavelength" };

        /// <summary>
        /// 计算符号
        /// </summary>
        private static string[] calSigns = new string[] { "±", "+", "-" };

        /// <summary>
        /// 计算方法集
        /// </summary>
        public static Dictionary<string, CalculateDelegate> Calculates { private set; get; }

        /// <summary>
        /// 测试项目计算方法
        /// </summary>
        /// <param name="referenceData">归零集合</param>
        /// <param name="testDataCollection">测试数据集合</param>
        /// <param name="testType">测试类型</param>
        /// <param name="temp">测试温度</param>
        /// <param name="port">测试端口</param>
        /// <param name="pSetting">测试设置</param>
        /// <returns></returns>
        public delegate double CalculateDelegate(ReferenceData referenceData, TestDataCollection testDataCollection, string testType, string temp, int port, string pSetting);

        static MeasuringManager()
        {
            Calculates = new Dictionary<string, CalculateDelegate>();
        }

        /// <summary>
        /// 获取计算方法列表
        /// </summary>
        /// <returns></returns>
        public static List<KeyValuePair<string, string>> GetCalculateDataSource()
        {
            var list = new List<KeyValuePair<string, string>>();
            foreach (var Calculate in Calculates)
            {
                var displayName = Calculate.Value.Method.GetAttribute<DisplayAttribute>(false);
                if (displayName == null)
                    list.Add(new KeyValuePair<string, string>(Calculate.Key, Calculate.Value.Method.Name));
                else
                    list.Add(new KeyValuePair<string, string>(Calculate.Key, displayName.Name));
            }
            return list;
        }

        /// <summary>
        /// 注册计算方法
        /// </summary>
        /// <param name="testTypeID"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        public static bool RegisryCalculate(string testTypeID, CalculateDelegate func)
        {
            if (Calculates.ContainsKey(testTypeID))
                return false;

            Calculates[testTypeID] = func;
            return true;
        }

        /// <summary>
        /// 计算测试
        /// </summary>
        /// <param name="referenceData"></param>
        /// <param name="testData"></param>
        /// <param name="calculateType"></param>
        /// <param name="testType"></param>
        /// <param name="testTemp"></param>
        /// <param name="testPort"></param>
        /// <param name="testSetting"></param>
        /// <returns></returns>
        public static MeasurementTestResult Calculate(ReferenceData referenceData, TestDataCollection testData, string calculateType, string testType, string testTemp, int testPort, string testSetting)
        {

            try
            {
                var method = default(CalculateDelegate);
                if (!Calculates.TryGetValue(calculateType, out method))
                {
                    throw new MeasuringException("未支持的计算方法");
                }

                var value = method(
                    referenceData,
                    testData,
                    testType,
                    testTemp,
                    testPort,
                    testSetting);

                return new MeasurementTestResult()
                {
                    Result = 1,
                    Data = value,
                    Message = "计算成功"
                };
            }
            catch (Exception ex)
            {
                Incht.Common.Log.LogHelper.WriteLog("MeasuringManager", ex);
                return new MeasurementTestResult()
                {
                    Result = -1,
                    Message = ex.Message,
                    Data = double.MinValue,
                };
            }

        }

        /// <summary>
        /// 检查设置是否正确
        /// </summary>
        /// <param name="testTypeID"></param>
        /// <param name="data"></param>
        /// <param name="errorString"></param>
        /// <returns></returns>
        public static bool CheckSetting(string testTypeID, string data, out string errorString)
        {
            errorString = "";
            if (!Calculates.ContainsKey(testTypeID))
            {
                errorString = $"测试类型{testTypeID}未定义";
                return false;
            }

            foreach (var item in GetParallelSettings(data)) // &
            {
                var settings = GetItemSettings(item); // /
                foreach (var setting in settings)
                {
                    foreach (var col in GetRangeSettings(setting)) // - ±
                    {
                        if (!CheckSettingItem(col))
                        {
                            errorString = $"测试设置{col}必须为数字";
                            return false;
                        }
                    }
                }
            }
            return true;
        }

        private static bool CheckSettingItem(string data)
        {
            if (data.Equals("tag", StringComparison.OrdinalIgnoreCase) ||
                data.Equals("na", StringComparison.OrdinalIgnoreCase) ||
                data.Equals("itu", StringComparison.OrdinalIgnoreCase))
                return true;

            var validationdata = data;
            if (data.StartsWith("type", StringComparison.OrdinalIgnoreCase)) //Type1, Type2
            {
                validationdata = data.Substring(4, data.Length - 4);
            }
            else if (data.StartsWith("#")) //#Port
            {
                validationdata = data.Substring(1, data.Length - 1);
            }

            validationdata = FormatSetting(validationdata);
            if (!validationdata.IsDouble())
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 获取设置名字
        /// </summary>
        /// <param name="displaySetting"></param>
        /// <param name="setting"></param>
        /// <param name="port"></param>
        /// <returns></returns>
        public static string GetSettingItemName(string displaySetting, string setting, int port)
        {
            var newName = displaySetting;
            var matchs = displaySetting.Matches(@"\{([^{]*)\}");
            var items = GetItemSettings(setting);
            foreach (System.Text.RegularExpressions.Match match in matchs)
            {
                var text = match.Groups[0].Value;
                var tag = match.Groups[1].Value;
                var value = default(string);
                if (tag.Equals("setting", StringComparison.OrdinalIgnoreCase))
                {
                    value = items[0];
                }
                else if (tag.Equals("type", StringComparison.OrdinalIgnoreCase))
                {
                    value = items.FirstOrDefault(q => q.StartsWith("type", StringComparison.OrdinalIgnoreCase));
                }
                else if (tag.Equals("port", StringComparison.OrdinalIgnoreCase))
                {
                    value = port.ToString();
                }
                else if (tag.IsNumeric())
                {
                    var index = tag.CastTo(0);
                    if (index >= 0 && index < items.Length)
                    {
                        value = items[index];
                    }
                }

                if (string.IsNullOrEmpty(value))
                    value = "";
                newName = newName.Replace(text, value);

            }
            return newName;
        }

        /// <summary>
        /// 获取设置设置分割
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string[] GetSettings(string data)
        {
            return data.ExtendSplit(",");
        }

        /// <summary>
        /// 并行测试设置分割
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string[] GetParallelSettings(string data)
        {
            return data.ExtendSplit("&");
        }

        /// <summary>
        /// 范围测试设置分割
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string[] GetRangeSettings(string data)
        {
            if (data.IndexOf("±") > -1)
                return data.ExtendSplit("±");

            return data.ExtendSplit("-");
        }

        /// <summary>
        /// 设置内参数分割
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string[] GetItemSettings(string data)
        {
            if (data.IndexOf("#") > -1)
            {
                var setting = data.ExtendSplit("#");
                var list = setting[0].ExtendSplit("/").ToList();
                list.Add("#" + setting[1]);
                return list.ToArray();
            }
            return data.ExtendSplit("/");
        }

        /// <summary>
        /// 设置去除单位格式化
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string FormatSetting(string data)
        {
            return FormatSetting(data, units);
        }

        /// <summary>
        /// 设置格式化
        /// </summary>
        /// <param name="data"></param>
        /// <param name="strs"></param>
        /// <returns></returns>
        public static string FormatSetting(string data, params string[] strs)
        {
            foreach (var str in strs)
            {
                var len = str.Length;
                if (data.EndsWith(str, StringComparison.OrdinalIgnoreCase))
                {
                    data = data.Remove(data.Length - len, len);
                    break;
                }
            }
            return data;
        }

        /// <summary>
        /// 或者数字设置
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static double GetFormatSetting(string data)
        {
            data = FormatSetting(data);
            return Math.Round(data.ExtendToDouble(), 5);
        }

        /// <summary>
        /// 标签字符串波长转换
        /// </summary>
        /// <param name="data"></param>
        /// <param name="wls"></param>
        /// <returns></returns>
        public static double GetTagWavelength(string data, double[] wls)
        {
            foreach (var sign in wlTags)
            {
                if (!data.StartsWith(sign, StringComparison.OrdinalIgnoreCase))
                    continue;
                var ch = -1;
                data = data.Substring(sign.Length, data.Length - sign.Length).Trim();
                if (string.IsNullOrEmpty(data))
                    ch = 1;
                else
                    ch = data.CastTo(-1);

                if (ch <= 0 || ch > wls.Length)
                    return double.MinValue;

                return wls[ch - 1];

            }
            return GetWavelengthNm(data);
        }

        public static double GetWavelengthNm(string data)
        {
            var wl = double.MinValue;
            if (data.EndsWith("g", StringComparison.OrdinalIgnoreCase) || data.EndsWith("ghz", StringComparison.OrdinalIgnoreCase)) //GHz
            {
                wl = FormatSetting(data).CastTo(double.MinValue);
                if (wl == double.MinValue)
                    return wl;
                wl = Math.Round(Convert_GHz2nm(wl), 3);
            }
            else if (data.EndsWith("t", StringComparison.OrdinalIgnoreCase) || data.EndsWith("thz", StringComparison.OrdinalIgnoreCase)) //THz
            {
                wl = FormatSetting(data).CastTo(double.MinValue);
                if (wl == double.MinValue)
                    return wl;
                wl = Math.Round(Convert_THz2nm(wl), 3);
            }
            else //nm
            {
                wl = FormatSetting(data).CastTo(double.MinValue);
                if (wl == double.MinValue)
                    return wl;
                wl = Math.Round(wl, 3);
            }
            return wl;
        }

        public static double[] GetWavelengthRange(double wl, string sign, string calTag)
        {
            if (string.IsNullOrEmpty(calTag) || string.IsNullOrEmpty(sign))
                return new double[] { wl };
            if (calTag.EndsWith("g", StringComparison.OrdinalIgnoreCase) || calTag.EndsWith("ghz", StringComparison.OrdinalIgnoreCase)) //GHz
            {
                var calValue = FormatSetting(calTag).CastTo(double.MinValue);
                if (calValue == double.MinValue)
                    return new double[] { wl };
                switch (sign)
                {
                    case "±":
                        return new[] { Math.Round(Convert_GHz2nm(Convert_nm2GHz(wl) - calValue), 3), Math.Round(Convert_GHz2nm(Convert_nm2GHz(wl) + calValue), 3) };
                    case "+":
                        return new[] { Math.Round(Convert_GHz2nm(Convert_nm2GHz(wl) + calValue), 3) };
                    case "-":
                        return new[] { Math.Round(Convert_GHz2nm(Convert_nm2GHz(wl) - calValue), 3) };
                }
            }
            else if (calTag.EndsWith("t", StringComparison.OrdinalIgnoreCase) || calTag.EndsWith("thz", StringComparison.OrdinalIgnoreCase)) //THz
            {
                var calValue = FormatSetting(calTag).CastTo(double.MinValue);
                if (calValue == double.MinValue)
                    return new double[] { wl };

                switch (sign)
                {
                    case "±":
                        return new[] { Math.Round(Convert_THz2nm(Convert_nm2THz(wl) - calValue), 3), Math.Round(Convert_THz2nm(Convert_nm2THz(wl) + calValue), 3) };
                    case "+":
                        return new[] { Math.Round(Convert_THz2nm(Convert_nm2THz(wl) + calValue), 3) };
                    case "-":
                        return new[] { Math.Round(Convert_THz2nm(Convert_nm2THz(wl) - calValue), 3) };
                }
            }
            else //nm
            {
                var calValue = FormatSetting(calTag).CastTo(double.MinValue);
                switch (sign)
                {
                    case "±":
                        return new[] { Math.Round(wl - calValue, 3), Math.Round(wl + calValue, 3) };
                    case "+":
                        return new[] { Math.Round(wl + calValue, 3) };
                    case "-":
                        return new[] { Math.Round(wl - calValue, 3) };
                }
            }

            return new double[] { wl };
        }

        /// <summary>
        /// 获取格式波长
        /// </summary>
        /// <param name="data"></param>
        /// <param name="wls"></param>
        /// <returns></returns>
        public static string GetFormatTag(string data, double[] wls)
        {
            var newTag = new string[] { data };
            var tsign = "";
            foreach (var sign in calSigns)
            {
                if (!data.Contains(sign))
                    continue;
                newTag = data.Split(sign);
                tsign = sign;
                break;
            }

            var wl = GetTagWavelength(newTag[0], wls);
            if (wl == double.MinValue)
                return "";

            wl = GetTagWavelength(newTag[0], wls);
            if (wl == double.MinValue)
                return "";
            if (newTag.Length < 2)
                return wl.ToString();
            var calTag = newTag[1];

            var wlrange = GetWavelengthRange(wl, tsign, calTag);
            if (wlrange.Length < 2)
            {
                if (wlrange[0] == double.MinValue)
                    return "";

                return wlrange[0].ToString();
            }

            return $"{wlrange[0] - wlrange[2]}";

        }

        /// <summary>
        /// THz转nm
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static double Convert_THz2nm(double value)
        {
            return LightSpeed / (value * 1000D);
        }

        /// <summary>
        /// nm转THz
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static double Convert_nm2THz(double value)
        {
            return LightSpeed / (value * 1000D);
        }

        /// <summary>
        /// GHz转nm
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static double Convert_GHz2nm(double value)
        {
            return LightSpeed / value;
        }

        /// <summary>
        /// nm转GHz
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static double Convert_nm2GHz(double value)
        {
            return LightSpeed / value;
        }


        /// <summary>
        /// 转换分贝
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private static double Convert2Decibel(double value)
        {
            return 10D * Math.Log10(value);
        }

        /// <summary>
        /// 转换功率
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private static double Conver2Power(double value)
        {
            return Math.Pow(10D, value / 10D);
        }

        /// <summary>
        /// dBW转dBm
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static double Convert_dBW2dBm(double value)
        {
            return value + 30D;
        }

        /// <summary>
        /// dBm转dBW
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static double Convert_dBm2dBW(double value)
        {
            return value - 30D;
        }

        /// <summary>
        /// mW转W
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static double Convert_mW2W(double value)
        {
            return value / 1000D;
        }

        /// <summary>
        /// W转mW
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static double Convert_W2mW(double value)
        {
            return value * 1000D;
        }

        /// <summary>
        /// dBW转W
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static double Convert_dBW2W(double value)
        {
            return Conver2Power(value);
        }

        /// <summary>
        /// dBW转mW
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static double Convert_dBW2mW(double value)
        {
            return Conver2Power(value + 30D);
        }

        /// <summary>
        /// dBm转W
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static double Convert_dBm2W(double value)
        {
            return Conver2Power(value - 30D);
        }

        /// <summary>
        /// dBm转mW
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static double Convert_dBm2mW(double value)
        {
            return Conver2Power(value);
        }

        /// <summary>
        /// W转dBW
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static double Convert_W2dBW(double value)
        {
            return Convert2Decibel(value);
        }

        /// <summary>
        /// W转dBm
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static double Convert_W2dBm(double value)
        {
            return Convert2Decibel(value * 1000D);
        }

        /// <summary>
        /// mW转dBW
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static double Convert_mW2dBW(double value)
        {
            return Convert2Decibel(value / 1000D);
        }

        /// <summary>
        /// mW转dBm
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static double Convert_mW2dBm(double value)
        {
            return Convert2Decibel(value);
        }

        /// <summary>
        /// 计算斜率
        /// </summary>
        /// <param name="x1"></param>
        /// <param name="y1"></param>
        /// <param name="x2"></param>
        /// <param name="y2"></param>
        /// <returns></returns>
        public static double GetSlope(double x1, double y1, double x2, double y2)
        {
            x2 = x2 - x1;
            y2 = y2 - y1;
            return x2 == 0D ? 0D : y2 / x2;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="x1"></param>
        /// <param name="y1"></param>
        /// <param name="x2"></param>
        /// <param name="y2"></param>
        /// <param name="x3"></param>
        /// <returns></returns>
        public static double GetSlopeValue(double x1, double y1, double x2, double y2, double x3)
        {
            if (x1 == x3)
                return y1;
            if (x2 == x3)
                return y2;

            var slope = GetSlope(x1, y1, x2, y2);
            var y3 = (x3 - x1) * slope + y1;
            return y3;
        }

    }
}
