
using Microsoft.AspNetCore.Mvc;

namespace thuchanhweb1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
