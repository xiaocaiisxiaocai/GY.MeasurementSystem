using Incht.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.Repository
{
    public interface IRepository
    {
        void SetManager(IDbManager dbManage);
    }
}
