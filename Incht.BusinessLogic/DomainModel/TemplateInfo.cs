using System;

namespace Incht.BusinessLogic.DomainModel
{
    public class TemplateInfo
    {
        public Guid TemplateID { set; get; }
        public string TemplateName { set; get; }
        public int TemplateType { set; get; }
        public Guid StationID { set; get; }
        public Guid ProductID { set; get; }
        public string TemplateFile { set; get; }
        public string ExportName { set; get; }
        public DateTime CreateTime { set; get; }
        public DateTime UpdateTime { set; get; }
    }
}
