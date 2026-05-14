using Incht.BusinessLogic.Model;
using Incht.Common.Extensions;
using Incht.Common.Secutiry;
using Incht.MeasurementSystem.Framework.Calculate.TestData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Incht.MeasurementSystem.Framework.Calculate
{
    public class ReferenceData
    {
        class ReferenceInfo
        {
            public string Key { private set; get; }
            public string Extension { private set; get; }
            public Dictionary<int, SortedList<double, PointTestItem>> ReferenceItems { private set; get; }
            public ReferenceInfo(string key, string ext)
            {
                Key = key;
                Extension = ext;
                ReferenceItems = new Dictionary<int, SortedList<double, PointTestItem>>();
            }
        }

        private const string path = "ReferenceData";
        public DateTime WorkReferenceTime { private set; get; }

        private readonly List<ReferenceInfo> referenceInfo;
        private bool saveRefFile = false;
        private static string[] rtypes = new[] { ".swetp", ".il", ".rl" };

        public ReferenceData(Guid id, bool saveFile = true)
        {
            saveRefFile = saveFile;
            WorkReferenceTime = DateTime.MinValue;
            referenceInfo = new List<ReferenceInfo>();
            var key = $"{Environment.MachineName}{id}".ToMd5Hash();
            foreach (var t in rtypes)
            {
                referenceInfo.Add(new ReferenceInfo(key, t));
            }
            
            if (!saveRefFile)
                return;

            var di = new System.IO.DirectoryInfo(path);
            if (!di.Exists)
                System.IO.Directory.CreateDirectory(path);

            var times = new string[referenceInfo.Count];
            var datas = new Dictionary<int, SortedList<double, TPointTestItem>>[referenceInfo.Count];

            for (int i = 0; i < referenceInfo.Count; i++)
            {
                var file = GetFiles(di, "*" + referenceInfo[i].Extension, referenceInfo[i].Key);
                if (string.IsNullOrEmpty(file))
                    return;

                times[i] = new System.IO.FileInfo(file).Name.Split('_')[0];
                var data = System.IO.File.ReadAllText(file);
                try
                {
                    datas[i] = data.FromJsonString<Dictionary<int, SortedList<double, TPointTestItem>>>();
                }
                catch
                {
                }
                if (string.IsNullOrEmpty(times[i]) || datas[i] == null)
                    return;
            }

            if (times.Count(q => q == times[0]) != times.Length)
                return;


            for (int i = 0; i < referenceInfo.Count; i++)
            {
                foreach (var item1 in datas[i])
                {
                    referenceInfo[i].ReferenceItems[item1.Key] = new SortedList<double, PointTestItem>();
                    foreach (var item2 in item1.Value)
                    {
                        referenceInfo[i].ReferenceItems[item1.Key][item2.Key] = new PointTestItem(item2.Value);
                    }
                }
            }
            
            WorkReferenceTime = new DateTime(long.Parse(times.FirstOrDefault()));
        }

        private string GetFiles(System.IO.DirectoryInfo di, string ext, string key)
        {
            var delfile = new List<string>();
            var selectFile = default(string);
            foreach (var file in di.GetFiles(ext))
            {
                var s = file.Name.Split('_');
                if (s.Length != 2)
                {
                    delfile.Add(file.FullName);
                    continue;
                }
                var l = s[0].ExtendToDouble();
                if (DateTime.Now.Ticks - l > 864000000000L)
                {
                    delfile.Add(file.FullName);
                    continue;
                }

                if (s[1].StartsWith(key))
                    selectFile = file.FullName;
            }
            foreach (var del in delfile)
            {
                System.IO.File.Delete(del);
            }
            return selectFile;
        }
        
        private void SaveRefrenceFile(bool updateTime)
        {
            if (updateTime)
                WorkReferenceTime = DateTime.Now;


            if (!saveRefFile)
                return;

            var di = new System.IO.DirectoryInfo(path);
            if (!di.Exists)
                System.IO.Directory.CreateDirectory(path);

            var rftime = WorkReferenceTime.Ticks.ToString();

            var delfile = new List<string>();
            foreach (var file in di.GetFiles("*.*"))
            {
                if(referenceInfo.Any(q=> file.Name.IndexOf(q.Key) > -1))
                    delfile.Add(file.FullName);
            }
            foreach (var del in delfile)
            {
                System.IO.File.Delete(del);
            }

            foreach (var item in referenceInfo)
            {
                var file = $"{di.FullName}/{rftime}_{item.Key}{item.Extension}";
                var data = item.ReferenceItems.ToJsonString();
                System.IO.File.WriteAllText(file, data);
            }
        }

        public void ResetReferenceTimeOut()
        {
            WorkReferenceTime = DateTime.MinValue;

            foreach (var item in referenceInfo)
            {
                item.ReferenceItems.Clear();
            }
        }

        public void CompleteReference(bool updateTime)
        {
            SaveRefrenceFile(updateTime);
        }


        public double GetReferenceTimeOutCount(double validTime)
        {
            return WorkReferenceTime.AddMinutes(validTime).Subtract(DateTime.Now).TotalMinutes;
        }
        
        public bool AddReference(int type, int port, PointTestItem data)
        {
            if (type < 0 || type >= referenceInfo.Count)
                return false;
            var info = referenceInfo[type].ReferenceItems;
            if (!info.ContainsKey(port))
                info[port] = new SortedList<double, PointTestItem>();

            if (info[port].ContainsKey(data.WaveLength))
                info[port].Remove(data.WaveLength);

            info[port].Add(data.WaveLength, data);

            return true;
        }

        public bool AddReferences(int type, int port, IList<PointTestItem> data)
        {
            if (type < 0 || type >= referenceInfo.Count)
                return false;

            var info = referenceInfo[type].ReferenceItems;
            if (!info.ContainsKey(port))
                info[port] = new SortedList<double, PointTestItem>();

            foreach (var item in data)
            {
                if (info[port].ContainsKey(item.WaveLength))
                   info[port].Remove(item.WaveLength);

                info[port].Add(item.WaveLength, item);
            }

            return true;
        }
        
        public IList<PointTestItem> GetReferences(int type, int port)
        {
            if (type < 0 || type >= referenceInfo.Count)
                return new List<PointTestItem>();

            var info = referenceInfo[type].ReferenceItems;
            if (!info.ContainsKey(port))
                return new List<PointTestItem>();

            return info[port].Values;
        }

        public PointTestItem GetReference(int type, int port, double waveLenght)
        {
            if (type < 0 || type >= referenceInfo.Count)
                return default(PointTestItem);

            var info = referenceInfo[type].ReferenceItems;
            if (!info.ContainsKey(port))
                return default(PointTestItem);


            if (!info[port].ContainsKey(waveLenght))
            {
                if (type == 0) //扫描
                {
                    return GetPointTestItemSlope(info[port].Values.ToList(), waveLenght);
                }
                return default(PointTestItem);
            }


            return info[port][waveLenght];
        }
        

        private static PointTestItem GetPointTestItemSlope(List<PointTestItem> data, double wl)
        {
            if (data.Count < 2)
                return default(PointTestItem);

            var waveLengthStep = Math.Round(data[1].WaveLength - data[0].WaveLength, 3);
            var minWaveLength = data[0].WaveLength;
            var maxWaveLength = data[data.Count - 1].WaveLength;

            if (wl < minWaveLength || wl > maxWaveLength || waveLengthStep == 0D)
                return default(PointTestItem);

            var interval = Math.Round(wl - minWaveLength, 3);
            var diffWL = Math.Round((interval * 1000D) % (waveLengthStep * 1000D) / 1000D, 3);
            var index = (int)Math.Truncate(interval / waveLengthStep);
            var result = default(PointTestItem);
            if (diffWL == 0D)
            {
                result = data[index];
            }
            else
            {
                if (index + 1 >= data.Count)
                {
                    result = data[data.Count - 1];
                }
                else
                {
                    var value = MeasuringManager.GetSlopeValue(
                           0,
                           data[index].Power,
                           waveLengthStep,
                           data[index + 1].Power,
                           diffWL);

                    if (value != double.MinValue)
                    {
                        result = new PointTestItem(
                            wl,
                            data[index].MonitorPower,
                            value,
                            data[index].IL,
                            data[index].PDL,
                            data[index].MaxPower,
                            data[index].MinPower,
                            data[index].AvgPower,
                            data[index].ExtendData);
                    }
                }
            }

            return result;
        }

        public string ToSerializableData(int type)
        {
            return referenceInfo[type].ReferenceItems.ToJsonString();
        }
    }
}
