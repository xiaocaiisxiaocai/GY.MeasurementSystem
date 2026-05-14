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
    [Controller("数据库版本操作", LifetimeStyle.Scoped)]
    public class ModifyDatabaseVersion : IController
    {
        public const string ItemName = "DatabaseVersion";
        private DatabaseVersionRepository repository;
        public ModifyDatabaseVersion()
        {
            repository = DbFactory.Repository<DatabaseVersionRepository>(false);
        }

        [Action("获取数据", Message = "正在获取数据...")]
        public ActionResult<DatabaseVersion> GetData(string pVersion)
        {
            try
            {
                return ActionResult<DatabaseVersion>.SetSuccess("", repository.GetData(pVersion));
            }
            catch (Exception ex)
            {
                return ActionResult<DatabaseVersion>.SetError(ex.Message, null);
            }
        }

        [Action("保存数据", Message = "正在保存数据...")]
        public ActionResult<string> SetData(DatabaseVersionModifyModel data)
        {
            var newData = new DatabaseVersion() { 
                Version = data.Version, 
                VersionDate = data.VersionDate, 
                ModifyDate = data.ModifyDate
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
        public ActionResult<string> DeleteData(List<string> pVersions)
        {
            try
            {
                if (repository.Delete(pVersions))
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
