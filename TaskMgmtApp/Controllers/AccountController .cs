using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TaskMgmtApp.Models;
using TaskMgmtApp.ViewModels;

namespace TaskMgmtApp.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signIn;
        private readonly UserManager<ApplicationUser> _userMgr;
        public AccountController(SignInManager<ApplicationUser> signIn, UserManager<ApplicationUser> userMgr)
        { _signIn = signIn; _userMgr = userMgr; }

        public IActionResult Login(string returnUrl = null) => View(new LoginVm { ReturnUrl = returnUrl });

        [HttpPost]
        public async Task<IActionResult> Login(LoginVm model)
        {
            if (!ModelState.IsValid) return View(model);
            var res = await _signIn.PasswordSignInAsync(model.Username, model.Password, model.RememberMe, lockoutOnFailure: false);
            if (res.Succeeded) return Redirect(model.ReturnUrl ?? "/");
            ModelState.AddModelError("", "Invalid login");
            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await _signIn.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }

}
