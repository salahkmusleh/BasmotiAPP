using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using Restaurant.Areas.Admin.ViewModels;
using Login = Restaurant.Areas.Admin.ViewModels.Login;

namespace Restaurant.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AccountController : Controller
    {

        public UserManager<IdentityUser> UserManager { get; }
        public SignInManager<IdentityUser> SignInManager { get; }

        public AccountController(UserManager<IdentityUser> UserManager, SignInManager<IdentityUser> signInManager)
        {
            this.UserManager = UserManager;
            SignInManager = signInManager;
        }
        [HttpGet]
        [AllowAnonymous]
        public ActionResult Login()
        {
            return View();
        }
        [HttpGet]
        [AllowAnonymous]

        public ActionResult SignUp(int id)
        {
            return View();
        }


        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(Login collection)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("", "All fields are required.");
                return View(collection);
            }

            var result = await SignInManager.PasswordSignInAsync(
                collection.Email,
                collection.Password,
                collection.RemeberMe,
                lockoutOnFailure: false);

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Home", new { area = "Admin" });
            }


            ModelState.AddModelError("", "Invalid login attempt.");
            return View(collection);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AllowAnonymous]
        public async Task<IActionResult> SignUp(SignUp model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new IdentityUser
            {
                UserName = model.Email,
                Email = model.Email
            };

            var result = await UserManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {

                await SignInManager.SignInAsync(user, isPersistent: false);


                return RedirectToAction("Index", "Home", new { area = "Admin" });
            }


            foreach (var error in result.Errors)
            {

                ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }

        public async Task<ActionResult> Logout()
        {
            await SignInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }
    }
}
