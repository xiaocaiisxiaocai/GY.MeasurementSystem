using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.Model
{
    public class TestSource
    {
        public string SourceType { set; get; }
        public Dictionary<string, Dictionary<int, SortedList<double, TPointTestItem>>> SourceData { set; get; }
    }
}
