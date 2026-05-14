using System;

namespace Incht.BusinessLogic.DomainModel
{
    public class RoleInfo
    {
        public Guid RoleID { set; get; }
        public string RoleCode { set; get; }
        public string RoleName { set; get; }
        public int RoleOrder { set; get; }
    }
}
