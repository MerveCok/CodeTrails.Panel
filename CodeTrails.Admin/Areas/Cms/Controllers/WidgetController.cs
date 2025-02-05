using CodeTrails.Business.Abstract;
using CodeTrails.Core.Utilities.Results;
using CodeTrails.Entities;
using CodeTrails.Controllers;
using CodeTrails.Models.Identity;
using CodeTrails.Services.LanguageService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using IResult = CodeTrails.Core.Utilities.Results.IResult;

namespace Bidy.Admin.Areas.Cms.Controllers
{
    [Authorize(Roles = "Administrator")]
    [Area("Cms")]
    public class WidgetController : AdminsController
    {
        IWidgetService _widgetService;
        private readonly ILanguageService _languageService;

        public WidgetController(IWidgetService widgetService, UserManager<ApplicationUser> userManager, ILanguageService languageService) : base(userManager, languageService)
        {
            _languageService = languageService;
            _widgetService = widgetService;
        }

        public ActionResult Index()
        {
            var result = _widgetService.GetWidgets(_languageService.GetLanguagesForAdministrators());
            if (result.Success)
            {
                FillLanguageCodesViewBag();
                return View(result.Data);
            }
            return BadRequest();
        }


        public ActionResult Translator(int languageId, int id)
        {
            if (id == 0 && languageId == 0)
            {
                return BadRequest();
            }
            var result = _widgetService.GetWidgetTranslation(languageId, id);
            ViewBag.LanguageId = new SelectList(_languageService.GetLanguagesForAdministrators(), "LanguageId", "LangName", result.Data.LanguageId);
            if (result.Success)
            {
                return View(result.Data);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Translator(WidgetTranslation widgetTranslation)
        {
            try
            {
                IResult result = null;
                if (widgetTranslation.WidgetId <= 0)
                {
                    result = _widgetService.Add(widgetTranslation);
                }
                else
                    result = _widgetService.Update(widgetTranslation);
                if (result.Success)
                    return RedirectToAction("Index");
            }
            catch (Exception)
            {
            }
            return View(widgetTranslation);
        }

        // GET: Admin/WidgetTranslations/Create
        public ActionResult Create()
        {
            ViewBag.LanguageId = new SelectList(_languageService.GetLanguagesForAdministrators(), "LanguageId", "LangName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(WidgetTranslation widgetTranslation)
        {

            var result = _widgetService.Add(widgetTranslation);
            if (result.Success)
                return RedirectToAction("Index");

            ViewBag.LanguageId = new SelectList(_languageService.GetLanguagesForAdministrators(), "LanguageId", "LangName", widgetTranslation.LanguageId);
            // ViewBag.WidgetId = new SelectList(db.Widgets, "WidgetId", "WidgetId", widgetTranslation.WidgetId);
            return View(widgetTranslation);
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            var result = _widgetService.Delete(id);
            if (result.Success)
            {
                return RedirectToAction("Index");
            }
            return BadRequest();
        }

        [AllowAnonymous]
        //[ChildActionOnly]
        public ActionResult GetContent(string widgetKey)
        {
            var result = _widgetService.GetContent(widgetKey);
            if (result.Data is null)
            {
                return BadRequest();
            }
            return PartialView("GetContent", result.Data);
        }
    }
}
