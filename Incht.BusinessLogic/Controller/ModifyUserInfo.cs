using Incht.BusinessLogic.DomainModel;
using Incht.BusinessLogic.Repository;
using Incht.BusinessLogic.ViewModel;
using Incht.Common.Extensions;
using Incht.Windows.Controller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.Controller
{
    [Controller("用户信息操作", LifetimeStyle.Scoped)]
    public class ModifyUserInfo : IController
    {
        public const string ItemName = "用户";
        private UserInfoRepository repository;
        public ModifyUserInfo()
        {
            repository = DbFactory.Repository<UserInfoRepository>(false);
        }

        [Action("获取数据", Message = "正在获取数据...")]
        public ActionResult<UserInfo> GetData(Guid pUserID)
        {
            try
            {
                return ActionResult<UserInfo>.SetSuccess("", repository.GetData(pUserID));
            }
            catch (Exception ex)
            {
                return ActionResult<UserInfo>.SetError(ex.Message, null);
            }
        }

        [Action("保存数据", Message = "正在保存数据...")]
        public ActionResult<string> SetData(UserInfoModifyModel data, List<Guid> purviews)
        {
            var newData = repository.GetData(data.UserID)
                .ToJsonString().FromJsonString<UserInfo>();
            newData.UserID = data.UserID;
            newData.UserName = data.UserName;
            newData.Password = data.Password;
            newData.TrueName = data.TrueName;
            newData.Remark = data.Remark;

            var tempPurviews = new List<UserPurview>();
            foreach (var purview in purviews)
            {
                var userPurview = newData.Purview.FirstOrDefault(q => q.RoleID == purview);
               
                if (userPurview == null)
                    userPurview = new UserPurview() { PurviewID = Guid.NewGuid(), RoleID = purview, UserID = newData.UserID };
                else
                    userPurview.UserID = newData.UserID;

                tempPurviews.Add(userPurview);
            }
            newData.Purview.Clear();
            newData.Purview.AddRange(tempPurviews);
            if (newData.Password == newData.UserID.ToString())
                newData.Password = "";

            if (!string.IsNullOrEmpty(newData.Password))
            {
                newData.Password = Model.UserInfo.GetSaltPassword(newData.UserName, newData.Password);
            }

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
        public ActionResult<string> DeleteData(List<Guid> pUserIDs)
        {
            try
            {
                if (repository.Delete(pUserIDs))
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
