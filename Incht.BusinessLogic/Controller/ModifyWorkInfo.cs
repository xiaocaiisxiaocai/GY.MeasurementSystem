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
    [Controller("WorkInfo操作", LifetimeStyle.Scoped)]
    public class ModifyWorkInfo : IController
    {
        public const string ItemName = "WorkInfo";
        private WorkInfoRepository repository;
        public ModifyWorkInfo()
        {
            repository = DbFactory.Repository<WorkInfoRepository>(false);
        }

        [Action("获取数据", Message = "正在获取数据...")]
        public ActionResult<WorkInfo> GetData(Guid pWorkInfoID)
        {
            try
            {
                return ActionResult<WorkInfo>.SetSuccess("", repository.GetData(pWorkInfoID));
            }
            catch (Exception ex)
            {
                return ActionResult<WorkInfo>.SetError(ex.Message, null);
            }
        }

        [Action("保存数据", Message = "正在保存数据...")]
        public ActionResult<string> SetData(WorkInfoModifyModel data)
        {
            var newData = new WorkInfo() { 
                WorkInfoID = data.WorkInfoID, 
                WorkInfoOperator = data.WorkInfoOperator, 
                WorkOrderID = data.WorkOrderID, 
                ProductID = data.ProductID, 
                StationID = data.StationID, 
                SpecID = data.SpecID, 
                ClientName = data.ClientName, 
                WorkInfoData = data.WorkInfoData, 
                LoginDateTime = data.LoginDateTime, 
                LogoutDateTime = data.LogoutDateTime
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
        public ActionResult<string> DeleteData(List<Guid> pWorkInfoIDs)
        {
            try
            {
                if (repository.Delete(pWorkInfoIDs))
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
