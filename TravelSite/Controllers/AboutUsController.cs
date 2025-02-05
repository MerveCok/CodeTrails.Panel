using Merapp.Entities.Models;
using MerApp.Business.Abstract;
using MerApp.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace TravelSite.Controllers
{
    public class AboutUsController : Controller
    {
        private readonly MerAppDbContext _context;
        private readonly IConfigurationSettingsService _merappConfig;

        public AboutUsController(MerAppDbContext context, IConfigurationSettingsService merappConfig)
        {
            _context = context;
            _merappConfig = merappConfig;
        }

        public IActionResult Index(int pageTranslationId)
        {
            var page = _context.PageTranslations
                .Include(x => x.Page)
                .Include(x => x.Seo)
                .FirstOrDefault(x => x.PageTranslationId == pageTranslationId);
            ViewData["BreadCrumbs"] = GetBreadCrumbs(page.Seo.Path, page.Seo.Title);
            return View(page);
        }
        private static List<BreadCrumbItem> GetBreadCrumbs(string path, string name)
        {
            var breadCrumb = new List<BreadCrumbItem>();
            breadCrumb.Add(new BreadCrumbItem()
            {
                Slug = path,
                Name = name
            });
            return breadCrumb;
        }
    }
}
