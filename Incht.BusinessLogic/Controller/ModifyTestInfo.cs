using Incht.BusinessLogic.DomainModel;
using Incht.BusinessLogic.Model;
using Incht.BusinessLogic.Repository;
using Incht.BusinessLogic.ViewModel;
using Incht.Common.Extensions;
using Incht.Common.Web;
using Incht.Data.Sql;
using Incht.Windows.Controller;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.Controller
{
    [Controller("TestInfo操作", LifetimeStyle.Scoped)]
    public class ModifyTestInfo : IController
    {
        public const string ItemName = "TestInfo";
        private TestInfoRepository repository;
        public ModifyTestInfo()
        {
            repository = DbFactory.Repository<TestInfoRepository>(false);
        }

        [Action("获取数据", Message = "正在获取数据...")]
        public ActionResult<TestInfo> GetData(Guid pTestID)
        {
            try
            {
                return ActionResult<TestInfo>.SetSuccess("", repository.GetData(pTestID));
            }
            catch (Exception ex)
            {
                return ActionResult<TestInfo>.SetError(ex.Message, null);
            }
        }

        [Action("保存数据", Message = "正在保存数据...")]
        public ActionResult<string> SetData(TestInfoModifyModel data)
        {
            var newData = new TestInfo()
            {
                TestID = data.TestID,
                WorkInfoID = data.WorkInfoID,
                SN = data.SN,
                TempSetting = data.TempSetting,
                TestSaveType = data.TestSaveType,
                TestItemSetting = data.TestItemSetting,
                TestSourceSetting = data.TestSourceSetting,
                TestResult = data.TestResult,
                StartTestDateTime = data.StartTestDateTime,
                EndTestDateTime = data.EndTestDateTime
            };
            try
            {
                if (repository.SaveData(newData))
                    return ActionResult<string>.SetSuccess($"保存 {ItemName} 成功", "保存成功");
                else
                    return ActionResult<string>.SetError($"{ItemName} 已经被删除", "保存失败");
            }
            catch (Exception ex)
            {
                return ActionResult<string>.SetError(ex.Message, "保存失败");
            }
        }

        [Action("删除数据", Message = "正在删除数据...")]
        public ActionResult<string> DeleteData(List<Guid> pTestIDs)
        {
            try
            {
                if (repository.Delete(pTestIDs))
                    return ActionResult<string>.SetSuccess($"删除 {ItemName} 成功", "删除成功");
                else
                    return ActionResult<string>.SetError($"{ItemName} 已经被删除", "删除失败");
            }
            catch (Exception ex)
            {
                return ActionResult<string>.SetError(ex.Message, "删除失败");
            }
        }

        [Action("获取数据", Message = "正在获取数据...")]
        public ActionResult<Guid> GetLastTestInfo(Guid productID, Guid stationID, Guid specID, string SN, bool passed)
        {
            var testID = repository.GetTestID(productID, stationID, specID, SN, passed);
            if (testID == null || testID == Guid.Empty)
                return ActionResult<Guid>.SetError("找不到测试数据", testID);
            return ActionResult<Guid>.SetSuccess("", testID);
        }


        private string GetTextFileContent(string path)
        {
            if (!System.IO.File.Exists(path))
                return null;
            var txt = System.IO.File.ReadAllText(path);
            if (string.IsNullOrEmpty(txt))
                return null;

            return txt;
        }


        [Action("获取数据", Message = "正在获取数据...")]
        public ActionResult<Guid> GetLastTestInfo(Guid productID, Guid stationID, string SN, bool passed)
        {
            var testID = repository.GetTestID(productID, stationID, SN, passed);
            if (testID == null || testID == Guid.Empty)
                return ActionResult<Guid>.SetError("找不到测试数据", testID);
            return ActionResult<Guid>.SetSuccess("", testID);
        }



        public static bool SaveTestInfo(TestInfo testInfo, Dictionary<string, string> source)
        {
            var path = testInfo.TestSourceSetting;
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            //测试信息
            File.WriteAllText($"{path}Result.json", testInfo.ToJsonString());

            var dbSource = new Dictionary<string, string>();
            foreach (var item in source)
            {
                File.WriteAllText(
                   $"{path}{item.Key}.json",
                   item.Value);

                if (testInfo.TestSaveType == 1)
                {
                    dbSource[item.Key] = item.Value;
                }
            }

            if (testInfo.TestSaveType == 2)
            {
                Upload(path, path);
            }

            var db = DbFactory.Repository<TestInfoRepository>(false);
            if (dbSource.Count > 0)
                db.SaveTestSource(testInfo.TestID, dbSource);

            if (!db.SaveData(testInfo))
                return false;
            return true;
        }

        [Action("获取数据", Message = "正在获取数据...")]
        public ActionResult<TestInfoData> GetTestInfo(Guid pTestID)
        {
            try
            {
                var info = new TestInfoData();
                info.TestInfo = repository.GetData(pTestID);
                if (info.TestInfo == null)
                    return ActionResult<TestInfoData>.SetError("找不到数据", null);
                info.WorkInfo = DbFactory.Repository<WorkInfoRepository>(false).GetData(info.TestInfo.WorkInfoID);
                info.ProductInfo = DbFactory.Repository<ProductInfoRepository>(false).GetData(info.WorkInfo.ProductID);
                info.StationInfo = DbFactory.Repository<StationInfoRepository>(false).GetData(info.WorkInfo.StationID);
                info.SpecInfo = DbFactory.Repository<SpecInfoRepository>(false).GetData(info.WorkInfo.SpecID);
                info.TestSources = new List<TestSource>();
                var obj = DbFactory.MsSql.ExecuteScalar(
                                 new SqlQuery("SerialNumberInfo")
                                     .Select("CustomerSN")
                                     .Where("SN", info.TestInfo.SN)
                                     .Where("ProductID", info.WorkInfo.ProductID)
                                 );
                info.CustomerSN = obj == null ? "" : obj.ToString();
                Dictionary<string, string> source = new Dictionary<string, string>();

                if (!Directory.Exists(info.TestInfo.TestSourceSetting))
                {
                    if (info.TestInfo.TestSaveType == 1) //数据库
                    {
                        var tSource = repository.GetTestSource(pTestID);

                        if (tSource.Count > 0)
                        {
                            if (!Directory.Exists(info.TestInfo.TestSourceSetting))
                                Directory.CreateDirectory(info.TestInfo.TestSourceSetting);
                            foreach (var item in tSource)
                            {
                                File.WriteAllText($"{info.TestInfo.TestSourceSetting}{item.Key}.json", item.Value);
                            }
                        }
                    }
                    else if (info.TestInfo.TestSaveType == 2)
                    {
                        Download(info.TestInfo.TestSourceSetting, info.TestInfo.TestSourceSetting);
                    }
                }
                var di = new DirectoryInfo(info.TestInfo.TestSourceSetting);
                if (di.Exists)
                {
                    foreach (var item in di.GetFiles("Source_*.json"))
                    {
                        var txt = GetTextFileContent(item.FullName);
                        if (string.IsNullOrEmpty(txt))
                            continue;

                        var data = txt.FromJsonString<Dictionary<string, Dictionary<int, SortedList<double, TPointTestItem>>>>();
                        if (data == null)
                            continue;
                        var t = item.Name.Split(".")[0].Split("_")[1];
                        info.TestSources.Add(new TestSource()
                        {
                            SourceType = t,
                            SourceData = data
                        });
                    }
                }
               
                info.ReferenceData = new List<Dictionary<int, SortedList<double, TPointTestItem>>>();
                for (int i = 0; i < 3; i++)
                {
                    var rfPath = $"{info.TestInfo.TestSourceSetting}Reference{i}.json";
                    var data = default(Dictionary<int, SortedList<double, TPointTestItem>>);

                    var txt = GetTextFileContent(rfPath);
                    if (!string.IsNullOrEmpty(txt))
                        data = txt.FromJsonString<Dictionary<int, SortedList<double, TPointTestItem>>>();

                    if (data == null)
                    {
                        data = new Dictionary<int, SortedList<double, TPointTestItem>>();
                    }
                    info.ReferenceData.Add(data);
                }

                return ActionResult<TestInfoData>.SetSuccess("成功", info);
            }
            catch (Exception ex)
            {
                return ActionResult<TestInfoData>.SetError(ex.Message, null);
            }
        }

        private static bool Upload(string localDir, string remoteDir)
        {
            var ftp = new FtpWeb(
                        DbFactory.FTPSetting.Server,
                        DbFactory.FTPSetting.Port,
                        DbFactory.FTPSetting.UserID,
                        DbFactory.FTPSetting.Password);

            var sdir = remoteDir.ExtendSplit("/");
            var changeDir = "";
            for (int i = 0; i < sdir.Length; i++)
            {
                if (sdir[i] == "")
                {
                    continue;
                }
                if (!ftp.DirectoryExist(changeDir, sdir[i]))
                {
                    ftp.CreateDirectory(string.Format("{0}{1}/", changeDir, sdir[i]));
                }
                changeDir = string.Format("{0}{1}/", changeDir, sdir[i]);
            }

            var di = new DirectoryInfo(localDir);
            if (!di.Exists)
                return false;

            foreach (FileInfo fi in di.GetFiles())
            {
                if (!ftp.Upload(remoteDir + fi.Name, fi.FullName))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool Download(string remoteDir, string localDir)
        {
            var ftp = new FtpWeb(
                           DbFactory.FTPSetting.Server,
                           DbFactory.FTPSetting.Port,
                           DbFactory.FTPSetting.UserID,
                           DbFactory.FTPSetting.Password);

            string[] files;
            if (!ftp.DirectoryListSimple(remoteDir, out files))
                return false;

            if (!Directory.Exists(localDir))
                Directory.CreateDirectory(localDir);

            foreach (var file in files)
            {
                ftp.Download(remoteDir + file, localDir + file);
            }
            return true;
        }
    }
}
