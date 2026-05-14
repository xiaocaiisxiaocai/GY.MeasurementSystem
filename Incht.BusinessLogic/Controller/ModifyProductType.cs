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
    [Controller("产品类型操作", LifetimeStyle.Scoped)]
    public class ModifyProductType : IController
    {
        public const string ItemName = "产品分类";
        private ProductTypeRepository repository;
        public ModifyProductType()
        {
            repository = DbFactory.Repository<ProductTypeRepository>(false);
        }

        [Action("获取数据", Message = "正在获取数据...")]
        public ActionResult<ProductType> GetData(Guid pProductTypeID)
        {
            try
            {
                return ActionResult<ProductType>.SetSuccess("", repository.GetData(pProductTypeID));
            }
            catch (Exception ex)
            {
                return ActionResult<ProductType>.SetError(ex.Message, null);
            }
        }

        [Action("保存数据", Message = "正在保存数据...")]
        public ActionResult<string> SetData(ProductTypeModifyModel data)
        {
            var newData = new ProductType() { 
                ProductTypeID = data.ProductTypeID, 
                ProductTypeName = data.ProductTypeName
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
        public ActionResult<string> DeleteData(List<Guid> pProductTypeIDs)
        {
            try
            {
                if (repository.Delete(pProductTypeIDs))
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
