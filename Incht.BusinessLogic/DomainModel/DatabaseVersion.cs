using System;

namespace Incht.BusinessLogic.DomainModel
{
    public class DatabaseVersion
    {
        public string Version { set; get; }
        public DateTime VersionDate { set; get; }
        public DateTime ModifyDate { set; get; }
    }
}
