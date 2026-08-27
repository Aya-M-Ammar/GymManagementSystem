using GymSystemBLL.BusinessServices.Interfaces;
using GymSystemBLL.View_Models;
using GymSystemDAL.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymSystemPL.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService _accountservice;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(IAccountService accountservice, SignInManager<ApplicationUser> signInManager)
        {
            _accountservice = accountservice;
            _signInManager = signInManager;
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(LoginVewModel loginVewModel)
        {
            if (!ModelState.IsValid) return View(loginVewModel);

            var user = _accountservice.ValidateUser(loginVewModel);
            if (user is null)
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return View(loginVewModel);
            }
            var result = _signInManager.PasswordSignInAsync(user, loginVewModel.Password, loginVewModel.RememberMe, false).Result;
            if (result.IsNotAllowed)
                ModelState.AddModelError(string.Empty, "You are not allowed to login.");
            if (result.IsLockedOut)
                ModelState.AddModelError(string.Empty, "Your account is locked out.");
            if (result.Succeeded)
                return RedirectToAction("Index", "Home");
            return View(loginVewModel);




        }

        [HttpPost]
        public IActionResult Logout()
        {
            _signInManager.SignOutAsync().GetAwaiter().GetResult();
            return RedirectToAction(nameof(Login));

        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}