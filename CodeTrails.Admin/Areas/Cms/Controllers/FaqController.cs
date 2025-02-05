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
using IResult = CodeTrails.Core.Utilities.Results.IResult;

namespace Bidy.Admin.Areas.Cms.Controllers
{
    [Authorize(Roles = "Administrator")]
    [Area("Cms")]
    public class FaqController : AdminsController
    {
        private readonly MerAppDbContext db;
        private readonly ILanguageService _languageService;
        private readonly IFaqService _faqService;
        private readonly IFaqCategoryService _faqCategoryService;

        public FaqController(MerAppDbContext db, IFaqService faqService,  UserManager<ApplicationUser> userManager, ILanguageService languageService, IFaqCategoryService faqCategoryService) : base(userManager, languageService)
        {
            this.db = db;
            _languageService = languageService;
            _faqService = faqService;
            _faqCategoryService = faqCategoryService;
        }
        // GET: Admin/PageTranslations
        public ActionResult Index()
        {
             
            var languages = _languageService.GetLanguagesForAdministrators();
            var faqModels = _faqService.GetFaqs(languages);
            if (faqModels.Success)
            {
                FillLanguageCodesViewBag();
                return View(faqModels.Data);
            }
            return BadRequest();
        }

        public ActionResult Translator(int LanguageId, int id)
        {
            if (id == 0 && LanguageId == 0)
            {
                return BadRequest();
            }
            var result = _faqService.GetFaqTranslation(LanguageId, id);
            ViewBag.LanguageId = new SelectList(_languageService.GetLanguagesForAdministrators(), "LanguageId", "LangName", result.Data.LanguageId);
            var categories = _faqCategoryService.GetFaqCategoryTranslationSelectList(SelectedLanguageId).Data;
            ViewBag.FaqCategoryId = categories.Select(k => new SelectListItem
            {
                Value = k.FaqCategoryId.ToString(),
                Text = k.FaqCategoryName
            }).ToList();
            if (result.Success)
            {
                return View(result.Data);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Translator(FaqTranslation faqTranslation)
        {
            try
            {

                IResult result = null;
                if (faqTranslation.FaqId <= 0)
                {
                    result = _faqService.Add(faqTranslation);
                }
                else
                    result = _faqService.Update(faqTranslation);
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
            return View(faqTranslation);
        }
            

        // GET: Admin/PageTranslations/Create
        public ActionResult Create()
        {
            ViewBag.LanguageId = new SelectList(_languageService.GetLanguagesForAdministrators(), "LanguageId", "LangName");
            var categories = _faqCategoryService.GetFaqCategoryTranslationSelectList(SelectedLanguageId).Data;
            ViewBag.FaqCategoryId = categories.Select(k => new SelectListItem
            {
                Value = k.FaqCategoryId.ToString(),
                Text = k.FaqCategoryName
            }).ToList();
            return View();
        }

        // POST: Admin/PageTranslations/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Create(FaqTranslation faqTranslation)
        {
                var result = _faqService.Add(faqTranslation);
                if (result.Success)
                    return RedirectToAction("Index");
            ViewBag.LanguageId = new SelectList(_languageService.GetLanguagesForAdministrators(), "LanguageId", "LangName");
            var categories = _faqCategoryService.GetFaqCategoryTranslationSelectList(SelectedLanguageId).Data;
            ViewBag.FaqCategoryId = categories.Select(k => new SelectListItem
            {
                Value = k.FaqCategoryId.ToString(),
                Text = k.FaqCategoryName
            }).ToList();

            return View(faqTranslation);
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            var result = _faqService.Delete(id);
            if (result.Success)
            {
                return RedirectToAction("Index");
            }
            return BadRequest();
        }
    }
}
