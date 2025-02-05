using System.Collections.Generic;
using System.Linq;
using CodeTrails.Business.Abstract;
using CodeTrails.Core.Utilities.Results;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using CodeTrails.Controllers;
using CodeTrails.Models.Identity;
using CodeTrails.Services.LanguageService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Bidy.Admin.Areas.Cms.Controllers
{
    [Authorize(Roles = "Administrator")]
    [Area("Cms")]
    public class FaqCategoryController : AdminsController
    {
        private readonly ILanguageService _languageService;
        private readonly IFaqCategoryService _faqCategoryService;

        public FaqCategoryController(IFaqCategoryService faqCategoryService, UserManager<ApplicationUser> userManager, ILanguageService languageService) : base(userManager, languageService)
        {
            _languageService = languageService;
            _faqCategoryService = faqCategoryService;
        }

        public ActionResult Index()
        {

            var languages = _languageService.GetLanguagesForAdministrators();
            var categoriesList = _faqCategoryService.GetFaqCategories(languages);
            if (categoriesList.Success)
            {
                FillLanguageCodesViewBag();
                return View(categoriesList.Data);
            }
            return BadRequest();
        }

        public ActionResult Translator(int languageId, int faqCategoryId)
        {
            if (faqCategoryId == 0 && languageId == 0)
            {
                return BadRequest();
            }
            var result = _faqCategoryService.GetFaqCategoryTranslation(languageId, faqCategoryId);
            ViewBag.LanguageId = new SelectList(_languageService.GetLanguagesForAdministrators(), "LanguageId", "LangName", result.Data.LanguageId);
            ViewBag.FaqCategoryId = _faqCategoryService.GetFaqCategoryTranslationSelectList(SelectedLanguageId).Data;
            if (result.Success)
            {
                return View(result.Data);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Translator(FaqCategoryTranslation catTranslation)
        {
            try
            {

                CodeTrails.Core.Utilities.Results.IResult result = null;
                if (catTranslation.FaqCategoryId <= 0)
                {
                    result = _faqCategoryService.Add(catTranslation);
                }
                else
                    result = _faqCategoryService.Update(catTranslation);
                if (result.Success)
                    return RedirectToAction("Index");
            }
            catch (Exception)
            {
            }

            var categories = _faqCategoryService.GetFaqCategoryTranslationSelectList(SelectedLanguageId).Data;
            ViewBag.FaqCategoryId = categories.Select(k => new SelectListItem
            {
                Value = k.FaqCategoryId.ToString(),
                Text = k.FaqCategoryName
            }).ToList();
            return View(catTranslation);
        }

        public ActionResult Create()
        {
            ViewBag.LanguageId = new SelectList(_languageService.GetLanguagesForAdministrators(), "LanguageId", "LangName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Create(FaqCategoryTranslation catTranslation)
        {

            var result = _faqCategoryService.Add(catTranslation);
            if (result.Success)
                return RedirectToAction("Index");

            ViewBag.LanguageId = new SelectList(_languageService.GetLanguagesForAdministrators(), "LanguageId", "LangName");
            var categories = _faqCategoryService.GetFaqCategoryTranslationSelectList(SelectedLanguageId).Data;
            ViewBag.FaqCategoryId = categories.Select(k => new SelectListItem
            {
                Value = k.FaqCategoryId.ToString(),
                Text = k.FaqCategoryName
            }).ToList();

            return View(catTranslation);
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            var result = _faqCategoryService.Delete(id);
            if (result.Success)
            {
                return RedirectToAction("Index");
            }
            return BadRequest();
        }
    }
}
