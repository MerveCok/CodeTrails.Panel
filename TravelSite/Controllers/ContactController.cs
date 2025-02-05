using Microsoft.AspNetCore.Mvc;

namespace TravelSite.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
