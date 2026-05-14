using Incht.Common.Excel;
using Incht.Common.Extensions;
using Microsoft.Office.Interop.Excel;
using System.Collections.Generic;
using System.Linq;

namespace Incht.MeasurementSystem.Templates
{
    public class ExcelTemplate : ITemplate
    {
        private static ExcelHelper excel;
        private Worksheet dataSheet;
        private Worksheet tplSheet;
        private int pageProductCount = 1;
        private int curPage = 1;
        private const int fieldNameCol = 1;
        private const int fieldTagCol = 2;
        private const int fieldValueCol = 3;
        private const string dataSheetName = "data";
        private const string tplSheetName = "template";
        private const string tempFile = "temp.xls";

        private readonly Dictionary<int, Dictionary<int, string>> fields = new Dictionary<int, Dictionary<int, string>>();
        public string ErrorString { private set; get; }

        public bool Close()
        {
            tplSheet = null;
            dataSheet = null;
            if (excel != null)
            {
                try
                {
                    excel.Close();
                }
                catch
                {

                }
            }
            return true;
        }

        public bool Exit()
        {
            tplSheet = null;
            dataSheet = null;
            if (excel != null)
            {
                try
                {
                    excel.Dispose();
                    excel = null;
                }
                catch
                {

                }
            }
            return true;
        }

        public bool Compile(TemplateData testData)
        {
            if (dataSheet == null || tplSheet == null || excel == null)
            {
                ErrorString = "模板文件格式错误";
                return false;
            }
            Dictionary<int, string> fieldtags;

            if (!fields.TryGetValue(curPage, out fieldtags))
            {
                ErrorString = $"第 {curPage} 个产品未定义标签";
                return false;
            }

            if (!testData.InitializeFields(fieldtags.Values.ToList()))
            {
                ErrorString = "编译模板字段错误";
                return false;
            }

            var fieldata = testData.GetFields();
            foreach (var field in fieldtags)
            {
                string value;
                if (fieldata.TryGetValue(field.Value, out value))
                {
                    dataSheet.Cells[field.Key, fieldValueCol] = value;
                }
            }

            return true;
        }

        public bool Open(string tplFile, Dictionary<int, Dictionary<int, string>> newFields = null)
        {
            if (tplSheet != null && dataSheet != null)
            {
                return true;
            }

            if (excel != null && excel.WorkbookCount > 0)
                excel.Close();

            if (OpenExcel(tplFile))
            {
                CreateFields();
                SetFileds(newFields);
                return true;
            }

            Close();
            return false;
        }

        private bool OpenExcel(string tplFile)
        {
            if (!System.IO.File.Exists(tplFile))
            {
                ErrorString = "模版文件不存在";
                return false;
            }

            var file = new System.IO.FileInfo(tempFile);
            System.IO.File.Copy(tplFile, file.FullName, true);

            if (excel == null)
                excel = new ExcelHelper();
            if (!excel.Open(file.FullName))
            {
                ErrorString = excel.ErrorString;
                return false;
            }
            try
            {
                dataSheet = excel.GetSheet(dataSheetName);
            }
            catch
            {
            }
            if (dataSheet == null)
            {
                ErrorString = "模板文件格式错误";
                return false;
            }
            foreach (Worksheet ws in excel.WorkBook.Worksheets)
            {
                if (ws.Name != dataSheetName)
                {
                    tplSheet = ws;
                    break;
                }
            }
            if (tplSheet == null)
            {
                tplSheet = excel.AddSheet(tplSheetName);
            }

            return true;
        }

        private void SetFileds(Dictionary<int, Dictionary<int, string>> newFields)
        {
            if (newFields == null)
                return;

            foreach (var item in newFields)
            {
                if (!fields.ContainsKey(item.Key))
                    fields.Add(item.Key, new Dictionary<int, string>());

                foreach (var subItem in item.Value)
                {
                    fields[item.Key][subItem.Key] = subItem.Value;
                }
            }
        }

        private void CreateFields()
        {
            pageProductCount = 1;
            fields.Clear();
            for (int i = 2; i < 65535; i++)
            {
                var r1 = dataSheet.Cells[i, fieldNameCol] as Range;
                var r2 = dataSheet.Cells[i, fieldTagCol] as Range;

                var value = GetStringValue(r1);
                if (!value.IsNumeric())
                    break;

                int num = value.CastTo<int>();

                if (num > pageProductCount)
                {
                    pageProductCount = num;
                }
                if (!fields.ContainsKey(num))
                    fields.Add(num, new Dictionary<int, string>());

                fields[num][i] = GetStringValue(r2);
            }
        }

        private string GetStringValue(Range range)
        {
            return range.Value2 == null ? "" : range.Value2.ToString();
        }

        private void SetStringValue(Range range, string value)
        {
            range.Value2 = value;
        }

        public bool Print(bool mandatory)
        {
            if (tplSheet == null || excel == null)
            {
                ErrorString = "模板文件格式错误";
                return false;
            }
            curPage += 1;
            if (curPage > pageProductCount || mandatory)
            {
                if (!excel.Print(tplSheet))
                {
                    ErrorString = excel.ErrorString;
                }
                curPage = 1;
                excel.PasteValues(tplSheet);
                //excel.DeleteSheet(dataSheet);
                //dataSheet = null;
            }
            return true;
        }

        public bool SaveAs(string filepath)
        {
            if (excel == null)
            {
                ErrorString = "模板文件格式错误";
                return false;
            }
            //if (dataSheet != null)
            //    return true;

            var fi = new System.IO.FileInfo(filepath);
            if (!fi.Directory.Exists)
            {
                fi.Directory.Create();
            }
            if (fi.Exists)
            {
                fi.Delete();
            }
            if (!excel.Save(fi.FullName))
            {
                ErrorString = excel.ErrorString;
            }
            return true;
        }
    }
}
