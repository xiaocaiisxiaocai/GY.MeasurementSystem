using System;
using System.Collections.Generic;

namespace Incht.BusinessLogic.DomainModel
{
    public class SpecInfo
    {
        public Guid SeqID { set; get; }
        public string SeqName { set; get; }
        public Guid StationID { set; get; }
        public Guid ProductID { set; get; }
        public string CenterWavelenghs { set; get; }
        public double WavelenghStart { set; get; }
        public double WavelenghEnd { set; get; }
        public double WavelenghStep { set; get; }
        public string TempSetting { set; get; }
        public string SeqData { set; get; }
        public DateTime CreateTime { set; get; }
        public DateTime UpdateTime { set; get; }
        public int SeqVersion { set; get; }
        public int SeqStatus { set; get; }
        public List<SpecItem> SpecItems { set; get; }
    }
}
