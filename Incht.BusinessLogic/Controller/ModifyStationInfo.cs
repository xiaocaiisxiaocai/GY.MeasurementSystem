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
    [Controller("测试工站操作", LifetimeStyle.Scoped)]
    public class ModifyStationInfo : IController
    {
        public const string ItemName = "测试工站";
        private StationInfoRepository repository;
        public ModifyStationInfo()
        {
            repository = DbFactory.Repository<StationInfoRepository>(false);
        }

        [Action("获取数据", Message = "正在获取数据...")]
        public ActionResult<StationInfo> GetData(Guid pStationID)
        {
            try
            {
                return ActionResult<StationInfo>.SetSuccess("", repository.GetData(pStationID));
            }
            catch (Exception ex)
            {
                return ActionResult<StationInfo>.SetError(ex.Message, null);
            }
        }

        [Action("保存数据", Message = "正在保存数据...")]
        public ActionResult<string> SetData(StationInfoModifyModel data)
        {
            var newData = new StationInfo()
            {
                StationID = data.StationID,
                ProductTypeID = data.ProductTypeID,
                StationCode = data.StationCode,
                StationName = data.StationName,
                OrderID = data.OrderID,
                EnableStation = data.EnableStation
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
        public ActionResult<string> DeleteData(List<Guid> pStationIDs)
        {
            try
            {
                if (repository.Delete(pStationIDs))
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
