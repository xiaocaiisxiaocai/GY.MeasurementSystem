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
    [Controller("WorkOrderDetail操作", LifetimeStyle.Scoped)]
    public class ModifyWorkOrderDetail : IController
    {
        public const string ItemName = "WorkOrderDetail";
        private WorkOrderDetailRepository repository;
        public ModifyWorkOrderDetail()
        {
            repository = DbFactory.Repository<WorkOrderDetailRepository>(false);
        }

        [Action("获取数据", Message = "正在获取数据...")]
        public ActionResult<WorkOrderDetail> GetData(Guid pDetailID)
        {
            try
            {
                return ActionResult<WorkOrderDetail>.SetSuccess("", repository.GetData(pDetailID));
            }
            catch (Exception ex)
            {
                return ActionResult<WorkOrderDetail>.SetError(ex.Message, null);
            }
        }

        [Action("保存数据", Message = "正在保存数据...")]
        public ActionResult<string> SetData(WorkOrderDetailModifyModel data)
        {
            var newData = new WorkOrderDetail() { 
                DetailID = data.DetailID, 
                WorkOrderID = data.WorkOrderID, 
                SN = data.SN, 
                CreateTime = data.CreateTime, 
                TestCount = data.TestCount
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
        public ActionResult<string> DeleteData(List<Guid> pDetailIDs)
        {
            try
            {
                if (repository.Delete(pDetailIDs))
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
