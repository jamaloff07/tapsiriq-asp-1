using Microsoft.AspNetCore.Mvc;

namespace tapsiriq_asp_1.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult GettAllProduct()
        {
            return View();
        }

        public IActionResult AddProduct()
        {
            return View();
        }
    }
}
