using Incht.BusinessLogic.Repository;
using Incht.Common.Secutiry;
using Incht.Windows.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.Model
{
    public class UserInfo : IUser
    {
        public UserInfo(string userName, string passWord)
        {
            userID = Guid.Empty;
            IsAuthenticated = false;
            UserName = userName;
            Password = GetSaltPassword(userName, passWord);
            Roles = new List<IRole>();
        }
        
        public string AuthenticationType
        {
            get
            {
                return "Windows Form";
            }
        }


        private Guid userID = Guid.Empty;
        public bool IsAuthenticated { private set; get; }
        public string Name { get { return userID.ToString(); } }

        public string Password { private set; get; }
        public string UserName { private set; get; }

        public List<IRole> Roles { private set; get; }

        public bool CanSignIn()
        {
            return !IsAuthenticated;
        }

        public SignInResult SignIn(bool isPersistent)
        {
            if (IsAuthenticated)
                return SignInResult.Success;

            var repository = DbFactory.Repository<UserInfoRepository>(false);
            var user = repository.GetUser(UserName);
            if (user == null)
                return SignInResult.Failed;

            if (user.Password != Password)
                return SignInResult.Failed;

            userID = user.UserID;
            UserName = user.UserName;
            Password = user.Password;
            var roles = new List<IRole>(RoleManager.GetRoles());
            foreach (var item in user.Purview)
            {
                var role = roles.FirstOrDefault(q => q.RoleID == item.RoleID);
                if (role == null)
                    continue;

                Roles.Add(role);
            }
            user.LastLogin = DateTime.Now;
            IsAuthenticated = true;
            repository.Login(user.UserID);
            return SignInResult.Success;
        }

        public bool ModifyPassord(string newPassword)
        {
            if (!IsAuthenticated)
                return false;
            var pw = GetSaltPassword(UserName, newPassword);
            var repository = DbFactory.Repository<UserInfoRepository>(false);
            if (!repository.UpdatePassword(userID, pw))
            {
                return false;
            }
            Password = pw;
            return true;
        }

        public bool SignOut()
        {
            Roles.Clear();
            IsAuthenticated = false;
            return true;
        }

        internal static string GetSaltPassword(string userName, string password)
        {
            if (string.IsNullOrEmpty(password))
                return "";

            return HashHelper.GetMd5($"Winform2018.{userName}.{password}");
        }
    }
}
