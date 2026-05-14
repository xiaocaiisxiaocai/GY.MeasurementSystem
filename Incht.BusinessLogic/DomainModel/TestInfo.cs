using System;
using System.Collections.Generic;

namespace Incht.BusinessLogic.DomainModel
{
    public class TestInfo
    {
        public Guid TestID { set; get; }
        public Guid WorkInfoID { set; get; }
        public string SN { set; get; }
        public string TempSetting { set; get; }
        public int TestSaveType { set; get; }
        public string TestItemSetting { set; get; }
        public string TestSourceSetting { set; get; }
        public int TestResult { set; get; }
        public DateTime StartTestDateTime { set; get; }
        public DateTime EndTestDateTime { set; get; }
        public List<TestItem> TestItems { set; get; }
    }
}
