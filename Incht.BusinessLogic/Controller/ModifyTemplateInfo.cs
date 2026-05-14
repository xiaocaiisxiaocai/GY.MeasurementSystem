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
    [Controller("TemplateInfo操作", LifetimeStyle.Scoped)]
    public class ModifyTemplateInfo : IController
    {
        public const string ItemName = "TemplateInfo";
        private TemplateInfoRepository repository;
        public ModifyTemplateInfo()
        {
            repository = DbFactory.Repository<TemplateInfoRepository>(false);
        }

        [Action("获取数据", Message = "正在获取数据...")]
        public ActionResult<TemplateInfo> GetData(Guid pTemplateID)
        {
            try
            {
                return ActionResult<TemplateInfo>.SetSuccess("", repository.GetData(pTemplateID));
            }
            catch (Exception ex)
            {
                return ActionResult<TemplateInfo>.SetError(ex.Message, null);
            }
        }

        [Action("保存数据", Message = "正在保存数据...")]
        public ActionResult<string> SetData(TemplateInfoModifyModel data)
        {
            var newData = new TemplateInfo() { 
                TemplateID = data.TemplateID, 
                TemplateName = data.TemplateName, 
                TemplateType = data.TemplateType, 
                StationID = data.StationID, 
                ProductID = data.ProductID, 
                TemplateFile = data.TemplateFile, 
                ExportName = data.ExportName, 
                CreateTime = data.CreateTime, 
                UpdateTime = data.UpdateTime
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
        public ActionResult<string> DeleteData(List<Guid> pTemplateIDs)
        {
            try
            {
                if (repository.Delete(pTemplateIDs))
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
