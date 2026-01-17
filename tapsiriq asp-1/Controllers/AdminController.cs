using Microsoft.AspNetCore.Mvc;

namespace tapsiriq_asp_1.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult SingIn()
        {
            return View();
        }

        public IActionResult SingUp()
        {
            return View();
        }
    }
}