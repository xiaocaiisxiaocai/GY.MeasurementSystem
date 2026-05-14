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
    [Controller("产品小类操作", LifetimeStyle.Scoped)]
    public class ModifyProductClass : IController
    {
        public const string ItemName = "产品规格";
        private ProductClassRepository repository;
        public ModifyProductClass()
        {
            repository = DbFactory.Repository<ProductClassRepository>(false);
        }

        [Action("获取数据", Message = "正在获取数据...")]
        public ActionResult<ProductClass> GetData(Guid pProductClassID)
        {
            try
            {
                return ActionResult<ProductClass>.SetSuccess("", repository.GetData(pProductClassID));
            }
            catch (Exception ex)
            {
                return ActionResult<ProductClass>.SetError(ex.Message, null);
            }
        }

        [Action("保存数据", Message = "正在保存数据...")]
        public ActionResult<string> SetData(ProductClassModifyModel data)
        {
            var newData = new ProductClass()
            {
                ProductClassID = data.ProductClassID,
                ProductTypeID = data.ProductTypeID,
                ProductClassName = data.ProductClassName,
                OrderID = data.OrderID
            };
            try
            {
                if (repository.SaveData(newData))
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
        public ActionResult<string> DeleteData(List<Guid> pProductClassIDs)
        {
            try
            {
                if (repository.Delete(pProductClassIDs))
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
