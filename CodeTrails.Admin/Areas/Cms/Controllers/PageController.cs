using CodeTrails.Admin.Services.LanguageService;
using CodeTrails.Business.Abstract;
using CodeTrails.Controllers;
using CodeTrails.Core.Languages.Seo;
using CodeTrails.Entities;
using CodeTrails.Models.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Bidy.Admin.Areas.Cms.Controllers
{
    [Authorize(Roles = "Administrator")]
    [Area("Cms")]
    public class PageController : AdminsController
    {
        private readonly ILanguageService _languageService;
        private readonly ISeoService _seoService;
        private readonly ISeoManager _seoManager;
        private readonly IPageService _pageService;

        public PageController(IPageService pageService, ISeoManager seoManager, UserManager<ApplicationUser> userManager, ILanguageService languageService, ISeoService seoService) : base(userManager, languageService)
        {
            _languageService = languageService;
            _seoService = seoService;
            _seoManager = seoManager;
            _pageService = pageService;
        }

        // GET: Admin/PageTranslations
        public ActionResult Index()
        {
            var languages = _languageService.GetLanguagesForAdministrators();
            FillLanguageCodesViewBag();
            return View(_pageService.GetAll(languages).Data);
        }
        public ActionResult Translator(int languageId, int id)
        {
            if (id == 0 && languageId == 0)
            {
                return BadRequest();
            }

            if (_languageService.Find(languageId) == null && _pageService.Find(id).Data == null)
            {
                return NotFound();
            }

            var pageTranslation = _pageService.GetTranslation(id, languageId).Data;
            if (pageTranslation.PageId==0 ||pageTranslation.PageTranslationId == 0)
            {
                var seoTypeId = _pageService.GetSeoTypeId(id).Data.SeoTypeId;
                pageTranslation = new PageTranslation()
                {
                    LanguageId = languageId,
                    PageId = id,
                    Seo = new Seo()
                    {
                        SeoTypeId = seoTypeId
                    }
                };
            }
            FillLanguageIdViewBag();
            ViewBag.SeoTypeSelectList = new SelectList(_pageService.SeoTypeList().Data, "Value", "Text");
            return View(pageTranslation);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Translator(PageTranslation pageTranslation)
        {
            try
            {
                Seo seo = new Seo();
                if (pageTranslation.Seo.SeoId != 0)
                {
                    seo = _seoManager.GetSeo(pageTranslation.Seo.SeoId, pageTranslation.LanguageId).Data;
                }
                else
                {
                    seo = pageTranslation.Seo;
                }
                pageTranslation.Seo.Path = _seoService.SeoPathCheckAmdFix(pageTranslation.Seo.Path, pageTranslation.Seo.SeoId);
                _pageService.Update(pageTranslation, seo);

                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                ViewBag.SeoTypeSelectList = new SelectList(_pageService.SeoTypeList().Data, "Value", "Text");
                return View(pageTranslation);
            }

        }

        public ActionResult Create()
        {
            var model = new PageTranslation()
            {
                Seo = new Seo(),
                Page = new Page()
            };
            FillLanguageIdViewBag();
            ViewBag.SeoTypeSelectList = new SelectList(_pageService.SeoTypeList().Data, "Value", "Text");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PageTranslation pageTranslation)
        {
            pageTranslation.Seo.Path = _seoService.SeoPathCheckAmdFix(pageTranslation.Seo.Path, pageTranslation.Seo.SeoId);
            var result = _pageService.Add(pageTranslation);
            if (result.Success)
                return RedirectToAction("Index");
            FillLanguageIdViewBag();
            ViewBag.PageId = new SelectList(_pageService.AllPage().Data, "PageId", "PageId", pageTranslation.PageId);
            ViewBag.SeoTypeSelectList = new SelectList(_pageService.SeoTypeList().Data, "Value", "Text");
            return View(pageTranslation);
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            _pageService.Delete(id);
           return View("Index");
        }

        public ActionResult View(int id)
        {
            var pageTranslation = _pageService.GetTranslation(id, SelectedLanguageId);
            if (pageTranslation == null)
            {
                return NotFound();
            }
            return View(pageTranslation);
        }
    }
}
