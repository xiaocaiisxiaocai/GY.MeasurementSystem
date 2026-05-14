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
    [Controller("SpecInfoLog操作", LifetimeStyle.Scoped)]
    public class ModifySpecInfoLog : IController
    {
        public const string ItemName = "SpecInfoLog";
        private SpecInfoLogRepository repository;
        public ModifySpecInfoLog()
        {
            repository = DbFactory.Repository<SpecInfoLogRepository>(false);
        }

        [Action("获取数据", Message = "正在获取数据...")]
        public ActionResult<SpecInfoLog> GetData(Guid pLogID)
        {
            try
            {
                return ActionResult<SpecInfoLog>.SetSuccess("", repository.GetData(pLogID));
            }
            catch (Exception ex)
            {
                return ActionResult<SpecInfoLog>.SetError(ex.Message, null);
            }
        }

        [Action("保存数据", Message = "正在保存数据...")]
        public ActionResult<string> SetData(SpecInfoLogModifyModel data)
        {
            var newData = new SpecInfoLog() { 
                LogID = data.LogID, 
                SeqID = data.SeqID, 
                SeqVersion = data.SeqVersion, 
                UserID = data.UserID, 
                ApprovalUserID = data.ApprovalUserID, 
                SeqInfo = data.SeqInfo, 
                CreateTime = data.CreateTime, 
                ApprovalTime = data.ApprovalTime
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
        public ActionResult<string> DeleteData(List<Guid> pLogIDs)
        {
            try
            {
                if (repository.Delete(pLogIDs))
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
