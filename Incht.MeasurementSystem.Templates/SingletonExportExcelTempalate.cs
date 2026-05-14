using Incht.Common.Excel;
using NPOI.SS.UserModel;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Incht.MeasurementSystem.Templates
{
    public class SingletonExportExcelTempalate : ITemplate
    {
        private readonly List<object[]> data;
        private int tempRow = 1;
        private Dictionary<int, string> fields;
        private const string tempFile = "export.xls";

        public string ErrorString { private set; get; }

        public SingletonExportExcelTempalate() => this.data = new List<object[]>();

        public bool Close()
        {
            if (this.data != null)
                this.data.Clear();
            return true;
        }

        public bool Exit() => true;

        public bool Compile(TemplateData testData)
        {
            if (this.fields == null)
            {
                this.ErrorString = "模板文件格式错误";
                return false;
            }
            if (!testData.InitializeFields(this.fields.Values.ToList<string>()))
            {
                this.ErrorString = "编译模板字段错误";
                return false;
            }
            Dictionary<string, string> fields = testData.GetFields();
            List<object> objectList = new List<object>();
            foreach (KeyValuePair<int, string> field in this.fields)
            {
                string str;
                if (fields.TryGetValue(field.Value, out str))
                    ;
                if (string.IsNullOrEmpty(str))
                    str = "/";
                objectList.Add((object)str);
            }
            this.data.Add(objectList.ToArray());
            return true;
        }

        public bool Open(string tplFile, Dictionary<int, Dictionary<int, string>> newFields = null)
        {
            if (!File.Exists(tplFile))
            {
                this.ErrorString = "模版文件不存在";
                return false;
            }
            FileInfo fileInfo = new FileInfo("export.xls");
            File.Copy(tplFile, fileInfo.FullName, true);
            using (NPOIHelper npoiHelper = new NPOIHelper(fileInfo.FullName))
            {
                ISheet sheetAt = npoiHelper.GetSheetAt(0);
                if (sheetAt == null)
                {
                    this.ErrorString = "模版文件错误";
                    return false;
                }
                this.fields = new Dictionary<int, string>();
                for (int lastRowNum = sheetAt.LastRowNum; lastRowNum >= this.tempRow; --lastRowNum)
                {
                    IRow row = npoiHelper.GetRow(sheetAt, lastRowNum);
                    if (lastRowNum == this.tempRow)
                    {
                        for (int index = 0; index < (int)row.LastCellNum; ++index)
                        {
                            ICell cell = row.GetCell(index);
                            if (cell != null)
                            {
                                object obj = npoiHelper.GetValue(cell);
                                this.fields[index] = obj == null ? "" : obj.ToString();
                            }
                        }
                    }
                    sheetAt.RemoveRow(row);
                }
                npoiHelper.Save();
            }
            return true;
        }

        public bool Print(bool mandatory) => true;

        public bool SaveAs(string filepath)
        {
            if (this.fields == null)
            {
                this.ErrorString = "模板文件格式错误";
                return false;
            }
            FileInfo fileInfo = new FileInfo(filepath);
            if (!fileInfo.Directory.Exists)
                fileInfo.Directory.Create();
            if (!fileInfo.Exists)
                File.Copy(new FileInfo("export.xls").FullName, fileInfo.FullName, true);
            using (NPOIHelper npoiHelper = new NPOIHelper(fileInfo.FullName))
            {
                ISheet sheetAt = npoiHelper.GetSheetAt(0);
                npoiHelper.SetList(sheetAt, this.data, true);
                npoiHelper.Save();
                this.data.Clear();
            }
            return true;
        }
    }
}
