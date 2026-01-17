using Microsoft.AspNetCore.Mvc;

namespace tapsiriq_asp_1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Home()
        {
            return View();
        }
    }
}
