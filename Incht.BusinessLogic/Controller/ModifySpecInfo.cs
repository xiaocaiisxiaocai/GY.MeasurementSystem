using Incht.BusinessLogic.DomainModel;
using Incht.BusinessLogic.Repository;
using Incht.BusinessLogic.ViewModel;
using Incht.Common.Extensions;
using Incht.Data.Sql;
using Incht.Data.Sql.Expressions;
using Incht.Windows.Controller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.Controller
{
    [Controller("测试规格操作", LifetimeStyle.Scoped)]
    public class ModifySpecInfo : IController
    {
        public const string ItemName = "测试规格";
        private SpecInfoRepository repository;
        public ModifySpecInfo()
        {
            repository = DbFactory.Repository<SpecInfoRepository>(false);
        }

        [Action("获取数据", Message = "正在获取数据...")]
        public ActionResult<SpecInfo> GetData(Guid pSeqID, bool copy)
        {
            try
            {
                var data = repository.GetData(pSeqID, copy);
                if (copy)
                {
                    data.SeqID = Guid.NewGuid();
                    data.SeqVersion = 0;
                    foreach (var item in data.SpecItems)
                    {
                        item.SpecItemID = Guid.NewGuid();
                        item.SeqID = data.SeqID;
                    }
                }
                return ActionResult<SpecInfo>.SetSuccess("", data);
            }
            catch (Exception ex)
            {
                return ActionResult<SpecInfo>.SetError(ex.Message, null);
            }
        }

        [Action("保存数据", Message = "正在保存数据...")]
        public ActionResult<string> SetData(SpecInfoModifyModel data, List<SpecItem> specItems)
        {
            var newData = new SpecInfo() { 
                SeqID = data.SeqID, 
                SeqName = data.SeqName, 
                StationID = data.StationID, 
                ProductID = data.ProductID, 
                CenterWavelenghs = data.CenterWavelenghs, 
                WavelenghStart = data.WavelenghStart, 
                WavelenghEnd = data.WavelenghEnd, 
                WavelenghStep = data.WavelenghStep, 
                TempSetting = data.TempSetting, 
                SeqData = data.SeqData, 
                CreateTime = data.CreateTime, 
                UpdateTime = data.UpdateTime, 
                SeqVersion = data.SeqVersion, 
                SeqStatus = data.SeqStatus,
                SpecItems = specItems
            };
            if (newData.SeqVersion < 1 || newData.SeqStatus == 1) //稽核通过才有版本更新
            {
                if (newData.SeqVersion < 1)
                    newData.CreateTime = DateTime.Now;

                newData.SeqVersion += 1;
                //newData.SeqStatus = 0;
            }
            newData.UpdateTime = DateTime.Now;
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
        public ActionResult<string> DeleteData(List<Guid> pSeqIDs)
        {
            try
            {
                if (repository.Delete(pSeqIDs))
                    return ActionResult<string>.SetSuccess($"删除 {ItemName} 成功", "删除成功");
                else
                    return ActionResult<string>.SetError($"{ItemName} 已经被删除", "删除失败");
            }
            catch (Exception ex)
            {
                return ActionResult<string>.SetError(ex.Message, "删除失败");
            }
        }

        [Action("审核规格", Message = "正在审核规格...")]
        public ActionResult<string> AuditData(Guid pSeqID, bool status)
        {
            try
            {
                var action = status ? "审核" : "取消审核";
                if (repository.SetStatus(pSeqID, status ? 1 : 0))
                    return ActionResult<string>.SetSuccess($"{action} {ItemName} 成功", "审核成功");
                else
                    return ActionResult<string>.SetError($"{ItemName} 已经被删除", "审核失败");
            }
            catch (Exception ex)
            {
                return ActionResult<string>.SetError(ex.Message, "审核失败");
            }
        }
    }
}