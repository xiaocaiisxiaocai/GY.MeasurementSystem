using System.Collections.Generic;

namespace Incht.MeasurementSystem.Templates
{
    public interface ITemplate
    {
        string ErrorString { get; }

        bool Open(string tplFile, Dictionary<int, Dictionary<int, string>> newFields = null);

        bool Compile(TemplateData testData);

        bool Print(bool mandatory);

        bool SaveAs(string filepath);

        bool Close();

        bool Exit();
    }
}
