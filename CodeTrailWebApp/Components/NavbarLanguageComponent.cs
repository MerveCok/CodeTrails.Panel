using CodeTrails.Core.Entities.Enums;
using CodeTrails.Core.Languages;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using Microsoft.AspNetCore.Mvc;

namespace TravelAsst.Components
{
    public class NavbarLanguageComponent : ViewComponent
    {
        private readonly MerAppDbContext _context;
        private readonly IActiveLanguageService _activeLanguageService;
        private readonly IHttpContextAccessor _contextAccessor;
        public NavbarLanguageComponent(MerAppDbContext context, IActiveLanguageService activeLanguageService, IHttpContextAccessor contextAccessor)
        {
            _context = context;
            _activeLanguageService = activeLanguageService;
            _contextAccessor = contextAccessor;
        }

        public IViewComponentResult Invoke()
        {
            var query=_contextAccessor.HttpContext.Request.QueryString.ToString();
          
            HttpContext.Items.TryGetValue("SeoRecord", out var seoObject);
            var outSeo = (Seo)seoObject;
            var languageId = _activeLanguageService.LanguageId;
             ViewBag.ActiveLanguage = _context.Languages
                .Where(x => x.LanguageId == languageId)
                .Select(x => new LanguageModel()
                {
                    ImagePath = "https://travelassttestadmin.bidy.com.tr/Uploads/Flags/" + x.FlagPath,
                    LanguageTitle = x.LangName,
                    Path = x.HomePath,
                })
                .FirstOrDefault();
            List<Seo> seo = new List<Seo>();
            if (outSeo != null)
            {
                seo = _context.Seo
              .Where(x => x.SeoTypeId == outSeo.SeoTypeId && x.TableMainId == outSeo.TableMainId)
              .ToList();
            }


            var language = _context.Languages
                .Where(x => x.IsActive&&x.LanguageId!=_activeLanguageService.LanguageId)
                 .Select(x => x.LanguageId)
                .ToList();
            var result = new List<LanguageModel>();
            foreach (var lang in language)
            {
                if (seo.Any(x => x.LanguageId == lang))
                {
                    result.Add(new LanguageModel()
                    {
                        Path = string.IsNullOrEmpty(query)? seo.Where(x => x.LanguageId == lang).FirstOrDefault().Path: seo.Where(x => x.LanguageId == lang).FirstOrDefault().Path+query,
                        ImagePath = "https://travelassttestadmin.bidy.com.tr/Uploads/Flags/" + _context.Languages.Where(x => x.LanguageId == lang).FirstOrDefault().FlagPath,
                        LanguageTitle = _context.Languages.Where(x => x.LanguageId == lang).FirstOrDefault().LangName
                    });
                }
                else
                {
                    result.Add(new LanguageModel()
                    {
                        Path = _context.Seo.Where(x => x.LanguageId == lang && x.SeoTypeId == SeoType.HomeIndex.GetHashCode()).FirstOrDefault().Path,
                        ImagePath = "https://travelassttestadmin.bidy.com.tr/Uploads/Flags/" + _context.Languages.Where(x => x.LanguageId == lang).FirstOrDefault().FlagPath,
                        LanguageTitle = _context.Languages.Where(x => x.LanguageId == lang).FirstOrDefault().LangName
                    });
                }

            }
                 
            return View(result);
        }
    }
}
