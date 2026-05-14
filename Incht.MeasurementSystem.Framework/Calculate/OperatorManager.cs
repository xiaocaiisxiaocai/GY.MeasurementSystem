using Incht.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Framework.Calculate
{
    public static class OperatorManager
    {
        private static readonly Dictionary<string, Operator> computeDictionary;

        static OperatorManager()
        {
            computeDictionary = new Dictionary<string, Operator>();
            computeDictionary.AddOperator(
                 "＝",
                 (testValue, dSpec1, dSpec2) =>
                 {
                    return (testValue == dSpec1);
                 });
            computeDictionary.AddOperator(
                "＜",
                (testValue, dSpec1, dSpec2) =>
                {
                    return (testValue < dSpec1);
                });
            computeDictionary.AddOperator(
                "＞",
                (testValue, dSpec1, dSpec2) =>
                {
                    return (testValue > dSpec1);
                });
            computeDictionary.AddOperator(
                "≤",
                (testValue, dSpec1, dSpec2) =>
                {
                    return (testValue <= dSpec1);
                });
            computeDictionary.AddOperator(
                "≥",
                (testValue, dSpec1, dSpec2) =>
                {
                    return (testValue >= dSpec1);
                });
            computeDictionary.AddOperator(
                "≠",
                (testValue, dSpec1, dSpec2) =>
                {
                    return (testValue != dSpec1);
                });
            computeDictionary.AddOperator(
                 "≥,≤",
                 (testValue, dSpec1, dSpec2) =>
                 {
                     return (testValue >= dSpec1 && testValue <= dSpec2);
                 });
            computeDictionary.AddOperator(
                "≥,＜",
                (testValue, dSpec1, dSpec2) =>
                {
                    return (testValue >= dSpec1 && testValue < dSpec2);
                });
            computeDictionary.AddOperator(
                "＞,≤",
                (testValue, dSpec1, dSpec2) =>
                {
                    return (testValue > dSpec1 && testValue <= dSpec2);
                });
            computeDictionary.AddOperator(
                "≤,≥",
                (testValue, dSpec1, dSpec2) =>
                {
                    return (testValue <= dSpec1 && testValue >= dSpec2);
                });
            computeDictionary.AddOperator(
                 "＜,≥",
                 (testValue, dSpec1, dSpec2) =>
                 {
                     return (testValue < dSpec1 && testValue >= dSpec2);
                 } );
            computeDictionary.AddOperator(
                "≤,＞",
                (testValue, dSpec1, dSpec2) =>
                {
                    return (testValue <= dSpec1 && testValue > dSpec2);
                });
            computeDictionary.AddOperator(
                "＜,＞",
                (testValue, dSpec1, dSpec2) =>
                {
                    return (testValue < dSpec1 && testValue > dSpec2);
                });
            computeDictionary.AddOperator(
                "＞,＜",
                (testValue, dSpec1, dSpec2) =>
                {
                    return (testValue > dSpec1 && testValue < dSpec2);
                });
        }

        private static void AddOperator(this Dictionary<string, Operator> computeDictionary, string pComputeSign, Func<double, double, double, bool> pComputeFunc)
        {
            computeDictionary.Add(pComputeSign, new Operator(pComputeSign, pComputeFunc));
        }

        public static List<KeyValuePair<string, string>> GetComputeDataSource()
        {
            return computeDictionary.Select(q => new KeyValuePair<string, string>(q.Key, q.Key)).ToList();
        }

        public static Operator GetOperator(string pComputeSign)
        {
            var oper = default(Operator);
            if (!computeDictionary.TryGetValue(pComputeSign, out oper))
                return default(Operator);

            return oper;
        }

        public class Operator
        {
            private string computeSign;
            private Func<double, double, double, bool> computeFunc;
            internal Operator(string pComputeSign, Func<double, double, double, bool> pComputeFunc)
            {
                computeSign = pComputeSign;
                computeFunc = pComputeFunc;
            }

            public string GetDisplayString(string computeValue)
            {
                if (computeSign == "≥,≤" &&
                          computeValue == "-10086,10086")
                {
                    return "不判定";
                }
                var result = string.Empty;
                var arrayOper = computeSign.ExtendSplit(",");
                var arraySpec = computeValue.ExtendSplit(",");
                if (arrayOper.Length == arraySpec.Length)
                {
                    if (arraySpec.Length == 1)
                        result = string.Format("{0} {1}", computeSign, computeValue);
                    else
                        result = string.Format("{0} {1}, {2} {3}", arrayOper[0], arraySpec[0], arrayOper[1], arraySpec[1]);
                }
                return result;
            }

            public bool Validation(string computeValue)
            {
                var arrayOper = computeSign.ExtendSplit(",");
                var arraySpec = computeValue.ExtendSplit(",");
                foreach (var spec in arraySpec)
                {
                    if (!spec.IsDouble())
                        return false;
                }
                return arrayOper.Length == arraySpec.Length;
            }

            public bool GetComputeResult(string computValue, string testValue)
            {
                return GetComputeResult(computValue, testValue.ExtendToDouble());
            }

            public bool GetComputeResult(string computeValue, double testValue)
            {
                var dSpec1 = 0D;
                var dSpec2 = 0D;

                var arraySpec = computeValue.ExtendSplit(",");
                dSpec1 = arraySpec[0].ExtendToDouble();
                if (arraySpec.Length > 1)
                    dSpec2 = arraySpec[1].ExtendToDouble();

                return Compute(computeSign, testValue, dSpec1, dSpec2);
            }

            private bool Compute(string computeSign, double testValue, double dSpec1, double dSpec2)
            {
                return computeFunc(testValue, dSpec1, dSpec2);
            }
        }

    }
}
