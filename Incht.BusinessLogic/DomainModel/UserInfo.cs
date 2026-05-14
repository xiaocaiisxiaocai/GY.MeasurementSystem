using System;
using System.Collections.Generic;

namespace Incht.BusinessLogic.DomainModel
{
    public class UserInfo
    {
        public Guid UserID { set; get; }
        public string UserName { set; get; }
        public string Password { set; get; }
        public string TrueName { set; get; }
        public string Remark { set; get; }
        public DateTime LastLogin { set; get; }
        public DateTime CreateTime { set; get; }
        public List<UserPurview> Purview { set; get; }
    }
}
