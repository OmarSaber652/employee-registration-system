using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class AccountController : Controller
    {
        //UserManager<ApplicationUser> userManager = new UserManager<ApplicationUser>();

        public IActionResult Index()
        {
            return View();
        }
    }
}
