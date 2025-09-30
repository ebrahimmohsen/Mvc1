using Microsoft.AspNetCore.Mvc;

namespace Mvc_2.Controllers
{
    public class AccountController1 : Controller
    {
        public IActionResult SignIn()
        {
            return View();
        }
        public IActionResult Register()
        {
                       return View();
        }
    }
}
