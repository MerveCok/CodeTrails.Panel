using Microsoft.AspNetCore.Mvc;

namespace TravelSite.Controllers
{
    public class BlogController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
