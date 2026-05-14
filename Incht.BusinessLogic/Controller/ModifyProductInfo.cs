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
    [Controller("产品信息操作", LifetimeStyle.Scoped)]
    public class ModifyProductInfo : IController
    {
        public const string ItemName = "产品信息";
        private ProductInfoRepository repository;
        public ModifyProductInfo()
        {
            repository = DbFactory.Repository<ProductInfoRepository>(false);
        }

        [Action("获取数据", Message = "正在获取数据...")]
        public ActionResult<ProductInfo> GetData(Guid pProductID)
        {
            try
            {
                return ActionResult<ProductInfo>.SetSuccess("", repository.GetData(pProductID));
            }
            catch (Exception ex)
            {
                return ActionResult<ProductInfo>.SetError(ex.Message, null);
            }
        }

        [Action("保存数据", Message = "正在保存数据...")]
        public ActionResult<string> SetData(ProductInfoModifyModel data)
        {
            var newData = new ProductInfo() { 
                ProductID = data.ProductID, 
                ProductTypeID = data.ProductTypeID, 
                ProductClassID = data.ProductClassID, 
                ProductCode = data.ProductCode, 
                ProductName = data.ProductName, 
                ProductRemark = data.ProductRemark, 
                ProductTagCurve = data.ProductTagCurve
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
        public ActionResult<string> DeleteData(List<Guid> pProductIDs)
        {
            try
            {
                if (repository.Delete(pProductIDs))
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
