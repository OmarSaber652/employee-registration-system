using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebApplication1.Models;
using WebApplication1.ViewModel;

namespace WebApplication1.Controllers
{
    public class AccountController : Controller
    {
        //UserManager<ApplicationUser> userManager = new UserManager<ApplicationUser>();
        UserManager<ApplicationUser> _userManager;
        SignInManager<ApplicationUser> _signInManager;
        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterUserViewModel userData)
        {
            if (ModelState.IsValid==true)
            {
                //mapping 
                ApplicationUser applicationUser = new ApplicationUser();
                applicationUser.UserAddress = userData.Address;
                applicationUser.PasswordHash = userData.Password;
                applicationUser.UserName = userData.UserName;
                //save in database
                IdentityResult result = await _userManager.CreateAsync(applicationUser, userData.Password);
                if (result.Succeeded)
                {
                    //save cookies
                    await _signInManager.SignInAsync(applicationUser, true);
                    return RedirectToAction("Login");
                }
                else
                {
                    foreach (var item in result.Errors)
                    {
                        ModelState.AddModelError("", item.Description);
                    }
                }
            }
            return View("Register", userData);
        }

        public IActionResult Succeeded()
        {
            return Content("Sign up Succeeded");
        }

        public async Task<IActionResult> SignOut()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Succeeded");
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View("Login");
        }
        [HttpPost]
        public async Task<IActionResult> Login(UserLoginViewModel userLogin)
        {
            if (ModelState.IsValid==true)
            {
                //check found
                ApplicationUser user = await _userManager.FindByNameAsync(userLogin.UserName);
                if (user!=null)
                {
                    bool IsFound = await _userManager.CheckPasswordAsync(user, userLogin.Password);
                    if (IsFound==true)
                    {
                        await _signInManager.SignInAsync(user, userLogin.IsRemmberMe);
                        return RedirectToAction("GetView", "Employees");
                    }
                    else
                    {
                        ModelState.AddModelError("", "User Name or Password Wrong!");
                    }
                }
                return RedirectToAction("Login", "Account");
            }
            else
            {
                return RedirectToAction("Login");
            }
        }
    }
}
