using Microsoft.AspNetCore.Mvc;

namespace TravelSite.Controllers
{
    public class TourController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult TourDetail()
        {
            return View();
        }
    }
}
