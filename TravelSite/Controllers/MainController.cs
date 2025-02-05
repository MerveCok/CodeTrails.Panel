using Microsoft.AspNetCore.Mvc;

namespace TravelSite.Controllers
{
    public class MainController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
