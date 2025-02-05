using Microsoft.AspNetCore.Mvc;

namespace TravelSite.Controllers
{
    public class TourReservationController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult TourReservationConfirm()
        {
            return View();
        }
    }
}
