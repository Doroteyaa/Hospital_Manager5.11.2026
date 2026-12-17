using Data_Hospital_Manager.Entities;
using Hospital_Manager.ViewModels.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Authorization;
using Hospital_Manager.Core.Interfaces;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace Hospital_Manager.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<User> signIn;
        private readonly UserManager<User> userManager;
        private readonly IHospitalService hosp;
        public AccountController(SignInManager<User> signIn, UserManager<User> userManager,IHospitalService hosp)
        {
            this.signIn = signIn;
            this.userManager = userManager;
            this.hosp = hosp;
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var res = await signIn.PasswordSignInAsync(
                model.UserName,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false
                );

            if (res.Succeeded)
            {
                return RedirectToAction("Index", "Hospital");
            }
            ModelState.AddModelError("", "Invalid name or password");
            return View(model);
        }
        private async Task PopulateRegisterHospitals()
        {
            ViewBag.Hospitals = new SelectList(await hosp.GetAllHospitalsAsync(),
                "Id",
                "Name");
        }

        [HttpGet]
        public async Task<IActionResult> Register()
        {
            await PopulateRegisterHospitals();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user = new User
            { 
                Id= Guid.NewGuid(),
                FirstName = model.FirstName,
                LastName = model.LastName,
                UserName = model.UserName,
                Email = model.Email
            };
            var res=await userManager.CreateAsync(user,model.Password);
            if (res.Succeeded)
            {
                return RedirectToAction("Login");
            }
            foreach (var error in res.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View(model);
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> LogOut()
        {
            await signIn.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }

}
