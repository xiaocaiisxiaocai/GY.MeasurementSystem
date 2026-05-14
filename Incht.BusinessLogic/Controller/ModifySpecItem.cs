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
    [Controller("SpecItem操作", LifetimeStyle.Scoped)]
    public class ModifySpecItem : IController
    {
        public const string ItemName = "测试规格项目";
        private SpecItemRepository repository;
        public ModifySpecItem()
        {
            repository = DbFactory.Repository<SpecItemRepository>(false);
        }

        [Action("获取数据", Message = "正在获取数据...")]
        public ActionResult<SpecItem> GetData(Guid pSpecItemID)
        {
            try
            {
                return ActionResult<SpecItem>.SetSuccess("", repository.GetData(pSpecItemID));
            }
            catch (Exception ex)
            {
                return ActionResult<SpecItem>.SetError(ex.Message, null);
            }
        }

        [Action("保存数据", Message = "正在保存数据...")]
        public ActionResult<string> SetData(SpecItemModifyModel data)
        {
            var newData = new SpecItem() { 
                SpecItemID = data.SpecItemID, 
                SeqID = data.SeqID, 
                SystemID = data.SystemID, 
                ItemName = data.ItemName, 
                TestTemp = data.TestTemp, 
                TestInfo = data.TestInfo, 
                ComputeSetting = data.ComputeSetting, 
                OrderID = data.OrderID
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
        public ActionResult<string> DeleteData(List<Guid> pSpecItemIDs)
        {
            try
            {
                if (repository.Delete(pSpecItemIDs))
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
