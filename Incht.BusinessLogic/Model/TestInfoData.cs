using Incht.BusinessLogic.DomainModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.Model
{
    public class TestInfoData
    {
        public string CustomerSN { set; get; }
        public TestInfo TestInfo { set; get; }
        public WorkInfo WorkInfo { set; get; }
        public ProductInfo ProductInfo { set; get; }
        public StationInfo StationInfo { set; get; }
        public SpecInfo SpecInfo { set; get; }
        public List<TestSource> TestSources { set; get; }
        public List<Dictionary<int, SortedList<double, TPointTestItem>>> ReferenceData { set; get; }
    }
}
