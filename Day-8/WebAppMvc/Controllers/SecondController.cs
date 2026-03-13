using Microsoft.AspNetCore.Mvc;

namespace WebAppMvc.Controllers
{
    public class SecondController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult About()
        {
            return View();
        }
    }
}
