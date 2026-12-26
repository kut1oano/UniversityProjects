using Microsoft.AspNetCore.Mvc;

namespace JavaScriptRWDDemo.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Practical()
        {
            return View();
        }
    }
}