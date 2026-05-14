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
    [Controller("TestSystem操作", LifetimeStyle.Scoped)]
    public class ModifyTestSystem : IController
    {
        public const string ItemName = "测试项";
        private TestSystemRepository repository;
        public ModifyTestSystem()
        {
            repository = DbFactory.Repository<TestSystemRepository>(false);
        }

        public ActionResult<TestSystem> GetData(Guid pSystemID)
        {
            try
            {
                return ActionResult<TestSystem>.SetSuccess("", repository.GetData(pSystemID));
            }
            catch (Exception ex)
            {
                return ActionResult<TestSystem>.SetError(ex.Message, null);
            }
        }

        public ActionResult<string> SetData(TestSystemModifyModel data)
        {
            var newData = new TestSystem() { 
                SystemID = data.SystemID, 
                TestGroupID = data.TestGroupID, 
                SystemName = data.SystemName, 
                DisplayName = data.DisplayName, 
                SystemTypeID = data.SystemTypeID, 
                DefaultSetting = data.DefaultSetting, 
                DefaultComputeSign = data.DefaultComputeSign, 
                TemperatureSetting = data.TemperatureSetting, 
                PortSetting = data.PortSetting, 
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

        public ActionResult<string> DeleteData(List<Guid> pSystemIDs)
        {
            try
            {
                if (repository.Delete(pSystemIDs))
                    return ActionResult<string>.SetSuccess($"删除 {ItemName} 成功", "删除成功");
                else
                    return ActionResult<string>.SetError($"{ItemName} 已经被删除", "删除失败");
            }
            catch (Exception ex)
            {
                return ActionResult<string>.SetError(ex.Message, "删除失败");
            }
        }
        
        public ActionResult<List<KeyValuePair<Guid, string>>> GetTestGroupDataSource(Guid testGroupID)
        {
            try
            {
                return ActionResult<List<KeyValuePair<Guid, string>>>.SetSuccess("", DbFactory.Repository<TestSystemGroupRepository>().GetrDataSource(testGroupID));
            }
            catch (Exception ex)
            {
                return ActionResult<List<KeyValuePair<Guid, string>>>.SetError(ex.Message);
            }
        }
    }
}
