using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Mpa201.Models;
using Mpa201.ViewModels.UserViewModels;
using System.Threading.Tasks;

namespace Mpa201.Controllers
{
    public class AccountController(UserManager<AppUser> _userManager,SignInManager<AppUser>_signInManager,RoleManager<IdentityRole>_roleManager) : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginVM vm)
        {
            if(!ModelState.IsValid)
            return View(vm);
            var user = await _userManager.FindByEmailAsync(vm.Email);
            if(user is null)
            {
                ModelState.AddModelError("", "error");
                return View(vm);
            }
            var SignInResult = await _signInManager.PasswordSignInAsync(user,vm.Password,false,true);
            if (SignInResult.Succeeded)
            {
                ModelState.AddModelError("", "error");
            }

            return RedirectToAction("Index", "Home");
        }
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        
        public async Task<IActionResult> Register(RegisterVM vm)
        {
            if(!ModelState.IsValid)
            return View(vm);

            AppUser user = new()
            {
                Fullname = vm.Fullname,
                UserName = vm.Username,
                Email = vm.Email

            };

            var result = await _userManager.CreateAsync(user,vm.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }

            await _userManager.AddToRoleAsync(user, "member");
            await _signInManager.SignInAsync(user, false);
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> createRoles()
        {

            await _roleManager.CreateAsync(new() { Name = "Admin" });
            await _roleManager.CreateAsync(new() { Name = "member" });
            return Ok("Roles was created");
        }
    }
}
