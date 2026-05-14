using System;

namespace Incht.BusinessLogic.DomainModel
{
    public class UserPurview
    {
        public Guid PurviewID { set; get; }
        public Guid UserID { set; get; }
        public Guid RoleID { set; get; }
    }
}
