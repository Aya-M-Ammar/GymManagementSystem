using GymSystemBLL.BusinessServices.Interfaces;
using GymSystemBLL.View_Models;
using GymSystemDAL.Entity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemBLL.BusinessServices.Implementation
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        public ApplicationUser? ValidateUser(LoginVewModel loginVewModel)
        {
           var user = _userManager.FindByEmailAsync(loginVewModel.Email).Result;
            if (user == null) return null;
            bool isPassword = _userManager.CheckPasswordAsync(user, loginVewModel.Password).Result;
           return isPassword ? user : null; 

        }
    }
}
