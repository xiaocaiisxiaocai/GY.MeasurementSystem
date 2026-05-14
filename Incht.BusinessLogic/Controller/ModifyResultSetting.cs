using Incht.BusinessLogic.DomainModel;
using Incht.BusinessLogic.Repository;
using Incht.BusinessLogic.ViewModel;
using Incht.Windows.Controller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.Controller
{
    [Controller("分级管理操作", LifetimeStyle.Scoped)]
    public class ModifyResultSetting : IController
    {
        public const string ItemName = "测试结果";
        private ResultSettingRepository repository;
        public ModifyResultSetting()
        {
            repository = DbFactory.Repository<ResultSettingRepository>(false);
        }

        [Action("获取数据", Message = "正在获取数据...")]
        public ActionResult<ResultSetting> GetData(int pResultID)
        {
            try
            {
                return ActionResult<ResultSetting>.SetSuccess("", repository.GetData(pResultID));
            }
            catch (Exception ex)
            {
                return ActionResult<ResultSetting>.SetError(ex.Message, null);
            }
        }

        [Action("保存数据", Message = "正在保存数据...")]
        public ActionResult<string> SetData(ResultSettingModifyModel data)
        {
            var newData = new ResultSetting() { 
                ResultID = data.ResultID, 
                ResultType = data.ResultType, 
                ResultName = data.ResultName, 
                ResultText = data.ResultText
            };
            try
            {
                if(repository.SaveData(newData))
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
        public ActionResult<string> DeleteData(List<int> pResultIDs)
        {
            try
            {
                if (repository.Delete(pResultIDs))
                    return ActionResult<string>.SetSuccess($"删除 {ItemName} 成功", "删除成功");
                else
                    return ActionResult<string>.SetError($"{ItemName} 已经被删除", "删除失败");
            }
            catch (Exception ex)
            {
                return ActionResult<string>.SetError(ex.Message, "删除失败");
            }
        }
    }
}
