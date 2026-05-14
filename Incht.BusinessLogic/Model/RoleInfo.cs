using Incht.Windows.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.Model
{
    public class RoleInfo : IRole
    {
        private static readonly RoleInfo _loginedRole = new RoleInfo(Guid.NewGuid(), "user", "需要登陆");
        private static readonly RoleInfo _unloginRole = new RoleInfo(Guid.NewGuid(), "guest", "登录后失效");
        
        public Guid RoleID { private set; get; }

        public string RoleCode { private set; get; }
        public string RoleName { private set; get; }

        public RoleInfo(Guid id,string code, string name)
        {
            RoleID = id;
            RoleCode = code;
            RoleName = name;
        }
        
        public static RoleInfo LoginedRole => _loginedRole;
        public static RoleInfo UnLoginRole => _unloginRole;
    }
}
