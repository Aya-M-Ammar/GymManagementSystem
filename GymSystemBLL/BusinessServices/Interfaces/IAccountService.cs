using GymSystemBLL.View_Models;
using GymSystemDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemBLL.BusinessServices.Interfaces
{
    public interface IAccountService
    {
        ApplicationUser? ValidateUser(LoginVewModel loginVewModel);
    }
}
