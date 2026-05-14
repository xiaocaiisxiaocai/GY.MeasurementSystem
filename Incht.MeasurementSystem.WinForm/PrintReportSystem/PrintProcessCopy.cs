using Incht.BusinessLogic.Controller;
using Incht.BusinessLogic.DomainModel;
using Incht.BusinessLogic.Model;
using Incht.MeasurementSystem.Templates;
using Incht.Windows;
using Incht.Windows.Controller;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;

namespace Incht.WinForm.PrintReportSystem
{
    internal class PrintProcessCopy : ProcessBase
    {
        private Action<string> errorCallback;
        private Action<string, int, string> printResultCallback;
        private Guid _productID = Guid.Empty;
        private Guid _stationID = Guid.Empty;
        private string _workID = "";
        private string _operatorID = "";
        private string _savePath = "";
        private string tempFile = "";
        private string prodcutCode = "";
        private readonly List<string> _sn;
        private bool _onlySave = false;
        private bool _printPass = true;
        private bool _saveList = false;
        private readonly Dictionary<string, string> exData;
        private ITemplate template;
        private ITemplate listTemp;

        public bool OnlySave
        {
            get { return _onlySave; }
            set { _onlySave = value; }
        }

        public PrintProcessCopy()
        {
            this._sn = new List<string>();
            this.exData = new Dictionary<string, string>();
            this.ProcessItems.Add(new ProcessBase.TestItemSetting()
            {
                ItemID = Guid.NewGuid(),
                ItemName = "打印",
                ItemAction = new Action(this.PrintAction)
            });
            this.template = (ITemplate)new ExcelTemplate();
        }

        public void PrintAction()
        {
            if (this._sn.Count < 1)
            {
                Action<string> errorCallback = this.errorCallback;
                if (errorCallback == null)
                    return;
                errorCallback("请至少输入一个打印的SN号码");
            }
            else
            {
                if (string.IsNullOrEmpty(this.tempFile))
                {
                    Action<string, int, string> printResultCallback1 = this.printResultCallback;
                    if (printResultCallback1 != null)
                        printResultCallback1("", 0, "获取模板信息");
                    ActionResult<ProductInfo> data = new ModifyProductInfo().GetData(this._productID);
                    if (!data.Status)
                    {
                        Action<string, int, string> printResultCallback2 = this.printResultCallback;
                        if (printResultCallback2 != null)
                            printResultCallback2("", 0, "获取模板信息失败");
                        Action<string> errorCallback = this.errorCallback;
                        if (errorCallback == null)
                            return;
                        errorCallback(data.Message);
                        return;
                    }
                    if (data.Data == null)
                    {
                        Action<string, int, string> printResultCallback3 = this.printResultCallback;
                        if (printResultCallback3 != null)
                            printResultCallback3("", 0, "获取模板信息失败");
                        Action<string> errorCallback = this.errorCallback;
                        if (errorCallback == null)
                            return;
                        errorCallback("请选择一个正确的产品");
                        return;
                    }
                    this.prodcutCode = data.Data.ProductCode;
                    FileInfo fileInfo1 = new FileInfo("Template/" + this.prodcutCode + ".xls");
                    if (!fileInfo1.Exists)
                    {
                        Action<string, int, string> printResultCallback4 = this.printResultCallback;
                        if (printResultCallback4 != null)
                            printResultCallback4("", 0, "获取模板信息失败");
                        Action<string> errorCallback = this.errorCallback;
                        if (errorCallback == null)
                            return;
                        errorCallback("当前产品打印模板不存在");
                        return;
                    }
                    this.tempFile = fileInfo1.FullName;
                    if (this._saveList)
                    {
                        Action<string, int, string> printResultCallback5 = this.printResultCallback;
                        if (printResultCallback5 != null)
                            printResultCallback5("", 0, "正在打开Excel清单模板");
                        FileInfo fileInfo2 = new FileInfo("Template/" + this.prodcutCode + "_ListTemp.xls");
                        if (!fileInfo2.Exists)
                            fileInfo2 = new FileInfo("Template/_ListTemp.xls");
                        if (fileInfo2.Exists)
                        {
                            this.listTemp = (ITemplate)new SingletonExportExcelTempalate();
                            if (!this.listTemp.Open(fileInfo2.FullName))
                                this.listTemp = (ITemplate)null;
                        }
                    }
                    else
                        this.listTemp = (ITemplate)null;
                }
                Action<string, int, string> printResultCallback = this.printResultCallback;
                if (printResultCallback != null)
                    printResultCallback("", 0, "正在打开Excel模板");
                for (int index = 0; index < this._sn.Count; ++index)
                    this.Print(this._sn[index], index >= this._sn.Count - 1);
                this.template.Close();
            }
        }

        //public void PrintAction(List<string> sns,Guid productID)
        //{
        //    if (sns.Count < 1)
        //    {
        //        Action<string> errorCallback = this.errorCallback;
        //        if (errorCallback == null)
        //            return;
        //        errorCallback("请至少输入一个打印的SN号码");
        //    }
        //    else
        //    {
        //        if (string.IsNullOrEmpty(this.tempFile))
        //        {
        //            Action<string, int, string> printResultCallback1 = this.printResultCallback;
        //            if (printResultCallback1 != null)
        //                printResultCallback1("", 0, "获取模板信息");
        //            ActionResult<ProductInfo> data = new ModifyProductInfo().GetData(productID);
        //            if (!data.Status)
        //            {
        //                Action<string, int, string> printResultCallback2 = this.printResultCallback;
        //                if (printResultCallback2 != null)
        //                    printResultCallback2("", 0, "获取模板信息失败");
        //                Action<string> errorCallback = this.errorCallback;
        //                if (errorCallback == null)
        //                    return;
        //                errorCallback(data.Message);
        //                return;
        //            }
        //            if (data.Data == null)
        //            {
        //                Action<string, int, string> printResultCallback3 = this.printResultCallback;
        //                if (printResultCallback3 != null)
        //                    printResultCallback3("", 0, "获取模板信息失败");
        //                Action<string> errorCallback = this.errorCallback;
        //                if (errorCallback == null)
        //                    return;
        //                errorCallback("请选择一个正确的产品");
        //                return;
        //            }
        //            this.prodcutCode = data.Data.ProductCode;
        //            FileInfo fileInfo1 = new FileInfo("Template/" + this.prodcutCode + ".xls");
        //            if (!fileInfo1.Exists)
        //            {
        //                Action<string, int, string> printResultCallback4 = this.printResultCallback;
        //                if (printResultCallback4 != null)
        //                    printResultCallback4("", 0, "获取模板信息失败");
        //                Action<string> errorCallback = this.errorCallback;
        //                if (errorCallback == null)
        //                    return;
        //                errorCallback("当前产品打印模板不存在");
        //                return;
        //            }
        //            this.tempFile = fileInfo1.FullName;
        //            if (this._saveList)
        //            {
        //                Action<string, int, string> printResultCallback5 = this.printResultCallback;
        //                if (printResultCallback5 != null)
        //                    printResultCallback5("", 0, "正在打开Excel清单模板");
        //                FileInfo fileInfo2 = new FileInfo("Template/" + this.prodcutCode + "_ListTemp.xls");
        //                if (!fileInfo2.Exists)
        //                    fileInfo2 = new FileInfo("Template/_ListTemp.xls");
        //                if (fileInfo2.Exists)
        //                {
        //                    this.listTemp = (ITemplate)new SingletonExportExcelTempalate();
        //                    if (!this.listTemp.Open(fileInfo2.FullName))
        //                        this.listTemp = (ITemplate)null;
        //                }
        //            }
        //            else
        //                this.listTemp = (ITemplate)null;
        //        }
        //        Action<string, int, string> printResultCallback = this.printResultCallback;
        //        if (printResultCallback != null)
        //            printResultCallback("", 0, "正在打开Excel模板");
        //        for (int index = 0; index < sns.Count; ++index)
        //            this.Print(sns[index], index >= sns.Count - 1);
        //        this.template.Close();
        //    }
        //}

        public void Close()
        {
            this.tempFile = "";
            if (this.template != null)
                this.template.Close();
            if (this.listTemp == null)
                return;
            this.listTemp.Close();
            this.listTemp = (ITemplate)null;
        }

        public void Exit()
        {
            this.tempFile = "";
            if (this.template != null)
                this.template.Exit();
            if (this.listTemp == null)
                return;
            this.listTemp.Exit();
        }

        private void Print(string sn, bool mandatory)
        {
            if (!this.template.Open(this.tempFile))
            {
                Action<string, int, string> printResultCallback = this.printResultCallback;
                if (printResultCallback != null)
                    printResultCallback("", 0, "打开Excel模板失败");
                Action<string> errorCallback = this.errorCallback;
                if (errorCallback == null)
                    return;
                errorCallback(this.template.ErrorString);
            }
            else
            {
                ModifyTestInfo modifyTestInfo = new ModifyTestInfo();
                Action<string, int, string> printResultCallback1 = this.printResultCallback;
                if (printResultCallback1 != null)
                    printResultCallback1(sn, 0, "正在获取" + sn + "数据");
                ActionResult<Guid> lastTestInfo = modifyTestInfo.GetLastTestInfo(this._productID, this._stationID, sn, _printPass);
                if (!lastTestInfo.Status)
                {
                    Action<string, int, string> printResultCallback2 = this.printResultCallback;
                    if (printResultCallback2 == null)
                        return;
                    printResultCallback2(sn, 2, "获取" + sn + "数据失败:" + lastTestInfo.Message);
                }
                else
                {
                    ActionResult<TestInfoData> testInfo = modifyTestInfo.GetTestInfo(lastTestInfo.Data);
                    if (!testInfo.Status)
                    {
                        Action<string, int, string> printResultCallback3 = this.printResultCallback;
                        if (printResultCallback3 == null)
                            return;
                        printResultCallback3(sn, 2, "获取" + sn + "数据失败:" + testInfo.Message);
                    }
                    else if (!string.IsNullOrEmpty(this._workID) && !this._workID.Equals(testInfo.Data.WorkInfo.WorkOrderID, StringComparison.OrdinalIgnoreCase))
                    {
                        Action<string, int, string> printResultCallback4 = this.printResultCallback;
                        if (printResultCallback4 == null)
                            return;
                        printResultCallback4(sn, 2, "核对" + sn + "数据失败:当前工单为" + testInfo.Data.WorkInfo.WorkOrderID);
                    }
                    else
                    {
                        try
                        {
                            TemplateData testData = new TemplateData();
                            testData.SetData(testInfo.Data, this.exData);
                            Action<string, int, string> printResultCallback5 = this.printResultCallback;
                            if (printResultCallback5 != null)
                                printResultCallback5(sn, 0, "正在制作" + sn + "模板");
                            if (!this.template.Compile(testData))
                            {
                                Action<string, int, string> printResultCallback6 = this.printResultCallback;
                                if (printResultCallback6 == null)
                                    return;
                                printResultCallback6(sn, 2, sn + "模板制作失败:" + this.template.ErrorString);
                                return;
                            }
                            if (!OnlySave)
                            {
                                Action<string, int, string> printResultCallback7 = this.printResultCallback;
                                if (printResultCallback7 != null)
                                    printResultCallback7(sn, 0, "正在打印" + sn + "模板");
                                if (!this.template.Print(mandatory))
                                {
                                    Action<string, int, string> printResultCallback8 = this.printResultCallback;
                                    if (printResultCallback8 == null)
                                        return;
                                    printResultCallback8(sn, 2, sn + "打印失败:" + this.template.ErrorString);
                                    return;
                                }
                            }
                            if (File.Exists(this._savePath + "/" + sn + ".xls"))
                                AppFramework.Context.Execute((Action)(() => AppFramework.Context.ShowError(sn + "重复打印，将覆盖原来的模板。")));
                            if (!this.template.SaveAs(this._savePath + "/" + sn + ".xls"))
                            {
                                Action<string, int, string> printResultCallback9 = this.printResultCallback;
                                if (printResultCallback9 == null)
                                    return;
                                printResultCallback9(sn, 2, sn + "保存:" + this.template.ErrorString);
                                return;
                            }
                            if (this.listTemp != null)
                            {
                                this.listTemp.Compile(testData);
                                if (!OnlySave)
                                    this.listTemp.Print(mandatory);
                                this.listTemp.SaveAs(this._savePath + "/" + this.prodcutCode + ".xls");
                            }
                        }
                        catch (Exception ex)
                        {
                            Action<string, int, string> printResultCallback10 = this.printResultCallback;
                            if (printResultCallback10 == null)
                                return;
                            printResultCallback10(sn, 2, "打印" + sn + "失败:" + ex.Message);
                            return;
                        }
                        Action<string, int, string> printResultCallback11 = this.printResultCallback;
                        if (printResultCallback11 == null)
                            return;
                        printResultCallback11(sn, 1, "打印" + sn + "成功");
                    }
                }
            }
        }

        public void RegisterCallback(Action<string, int, string> callback1, Action<string> callback2)
        {
            this.printResultCallback = callback1;
            this.errorCallback = callback2;
        }

        public bool Setting(
          Guid productID,
          Guid stationID,
          string workID,
          string operatorID,
          string savePath)
        {
            if (string.IsNullOrEmpty(operatorID))
            {
                Action<string> errorCallback = this.errorCallback;
                if (errorCallback != null)
                    errorCallback("作业员工号不能为空");
                return false;
            }
            if (string.IsNullOrEmpty(savePath))
            {
                Action<string> errorCallback = this.errorCallback;
                if (errorCallback != null)
                    errorCallback("保存路径不能为空");
                return false;
            }
            if (!Directory.Exists(savePath))
                Directory.CreateDirectory(savePath);
            this._productID = productID;
            this._stationID = stationID;
            this._workID = workID;
            this._operatorID = operatorID;
            this._savePath = savePath;
            this.tempFile = "";
            this.prodcutCode = "";
            return true;
        }

        public void Print(
          IEnumerable<string> sns,
          bool onlySave,
          bool onlyPass,
          bool saveList,
          IDictionary<string, string> exdata)
        {
            if (this.IsRunning)
                return;
            this._sn.Clear();
            this._sn.AddRange(sns.Where<string>((Func<string, bool>)(q => !string.IsNullOrEmpty(q.Trim()))));
            OnlySave = onlySave;
            _onlySave = onlySave;
            onlyPass = onlyPass;
            this._saveList = saveList;
            this.exData.Clear();
            foreach (KeyValuePair<string, string> keyValuePair in (IEnumerable<KeyValuePair<string, string>>)exdata)
                this.exData[keyValuePair.Key] = keyValuePair.Value;
            this.exData["printer"] = this._operatorID;
            this.RunProcess();
        }
    }
}
