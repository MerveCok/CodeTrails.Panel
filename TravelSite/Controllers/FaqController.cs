using Microsoft.AspNetCore.Mvc;

namespace TravelSite.Controllers
{
    public class FaqController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
