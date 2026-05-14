using Incht.BusinessLogic.DomainModel;
using Incht.BusinessLogic.Repository;
using Incht.BusinessLogic.ViewModel;
using Incht.Common.Extensions;
using Incht.Data.Sql;
using Incht.Windows.Controller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.Controller
{
    [Controller("TestSystemGroup操作", LifetimeStyle.Scoped)]
    public class ModifyTestSystemGroup : IController
    {
        public const string ItemName = "测试组";
        private TestSystemGroupRepository repository;
        public ModifyTestSystemGroup()
        {
            repository = DbFactory.Repository<TestSystemGroupRepository>(false);
        }

        public ActionResult<TestSystemGroup> GetData(Guid pTestGroupD)
        {
            try
            {
                return ActionResult<TestSystemGroup>.SetSuccess("", repository.GetData(pTestGroupD));
            }
            catch (Exception ex)
            {
                return ActionResult<TestSystemGroup>.SetError(ex.Message, null);
            }
        }

        public ActionResult<string> SetData(TestSystemGroupModifyModel data)
        {
            var newData = new TestSystemGroup() { 
                TestGroupID = data.TestGroupID, 
                TestGroupName = data.TestGroupName, 
                TestGroupText = data.TestGroupText, 
                TestGroupSetting = data.TestGroupSetting, 
                TestGroupTestType = data.TestGroupTestType, 
                ProductClassID = data.ProductClassID, 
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

        public ActionResult<string> DeleteData(List<Guid> pTestGroupIDs)
        {
            try
            {
                if (repository.Delete(pTestGroupIDs))
                    return ActionResult<string>.SetSuccess($"删除 {ItemName} 成功", "删除成功");
                else
                    return ActionResult<string>.SetError($"{ItemName} 已经被删除", "删除失败");
            }
            catch (Exception ex)
            {
                return ActionResult<string>.SetError(ex.Message, "删除失败");
            }
        }

        public ActionResult<List<KeyValuePair<Guid, string>>> GetProductClassDataSource(Guid typeID, Guid productClassID)
        {
            try
            {
                return ActionResult<List<KeyValuePair<Guid, string>>>.SetSuccess("", DbFactory.Repository<ProductClassRepository>().GetDataSource(typeID, productClassID));
            }
            catch (Exception ex)
            {
                return ActionResult<List<KeyValuePair<Guid, string>>>.SetError(ex.Message);
            }
        }
    }
}
