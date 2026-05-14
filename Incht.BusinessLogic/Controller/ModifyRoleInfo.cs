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
    [Controller("RoleInfo操作", LifetimeStyle.Scoped)]
    public class ModifyRoleInfo : IController
    {
        public const string ItemName = "RoleInfo";
        private RoleInfoRepository repository;
        public ModifyRoleInfo()
        {
            repository = DbFactory.Repository<RoleInfoRepository>(false);
        }

        [Action("获取数据", Message = "正在获取数据...")]
        public ActionResult<RoleInfo> GetData(Guid pRoleID)
        {
            try
            {
                return ActionResult<RoleInfo>.SetSuccess("", repository.GetData(pRoleID));
            }
            catch (Exception ex)
            {
                return ActionResult<RoleInfo>.SetError(ex.Message, null);
            }
        }

        [Action("保存数据", Message = "正在保存数据...")]
        public ActionResult<string> SetData(RoleInfoModifyModel data)
        {
            var newData = new RoleInfo() { 
                RoleID = data.RoleID, 
                RoleName = data.RoleName, 
                RoleOrder = data.RoleOrder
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
        public ActionResult<string> DeleteData(List<Guid> pRoleIDs)
        {
            try
            {
                if (repository.Delete(pRoleIDs))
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
