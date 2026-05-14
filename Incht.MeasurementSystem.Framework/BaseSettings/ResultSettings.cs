using Incht.BusinessLogic.DomainModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;
using Incht.BusinessLogic;
using Incht.BusinessLogic.Repository;

namespace Incht.MeasurementSystem.Framework.BaseSettings
{
    public class ResultSettings : IEnumerable<ResultSetting>, IBaseSetting
    {
        private readonly List<ResultSetting> settings;

        public ResultSettings()
        {
            settings = DbFactory.Repository<ResultSettingRepository>().GetList();
            NeedSettingResult = settings.Where(q => q.ResultType > 0).ToList();
            var fakeResult = settings.FirstOrDefault(q => q.ResultType == 3);
            if (fakeResult == null)
                FakeResult = int.MaxValue;
            else
                FakeResult = fakeResult.ResultID;
        }

        public IList<ResultSetting> NeedSettingResult { private set; get; }
        
        public int FakeResult { private set; get; }

        public ResultSetting this[int resultID]
        {
            get
            {
                return settings.FirstOrDefault(q => q.ResultID == resultID);
            }
        }

        public IEnumerator<ResultSetting> GetEnumerator()
        {
            return settings.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return settings.GetEnumerator();
        }
    }
}
