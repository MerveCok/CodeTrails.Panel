using Microsoft.AspNetCore.Mvc;

namespace TravelSite.Controllers
{
    public class ServicesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
