using CodeTrails.Admin.Services.LanguageService;
using CodeTrails.Business.Abstract;
using CodeTrails.Controllers;
using CodeTrails.Core.Languages.Seo;
using CodeTrails.Entities;
using CodeTrails.Models.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CodeTrails.Areas.Cms.Controllers
{
    [Authorize(Roles = "Administrator")]
    [Area("Cms")]
    public class SeoController : AdminsController
    {
        private readonly ISeoService _seoService;
        private readonly ISeoManager _seoManager;

        public SeoController(UserManager<ApplicationUser> userManager, ILanguageService languageService, ISeoService seoService, ISeoManager seoManager) : base(userManager, languageService)
        {
            _seoService = seoService;
            _seoManager = seoManager;
        }

        public ActionResult Index()
        {
            var result=_seoManager.GetAll();
            if (result.Success)
            {
                return View(result.Data);
            }
            return BadRequest(result);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Seo seo)
        {

                seo.Path = _seoService.SeoPathCheckAmdFix(seo.Path, seo.SeoId);
                var result = _seoManager.Add(seo);
                if (result.Success)
                {
                    return RedirectToAction("Index");
                }
                return BadRequest(result);

        }
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }
            Seo seo = _seoManager.GetById((int)id).Data;
            if (seo == null)
            {
                return NotFound();
            }
            return View(seo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Seo seo)
        {
            try
            {
                seo.Path = _seoService.SeoPathCheckAmdFix(seo.Path, seo.SeoId);
                var result = _seoManager.Update(seo);
                if (result.Success)
                {
                    return RedirectToAction("Index");
                }
                return BadRequest(result);
            }
            catch (Exception)
            {
            }
            return BadRequest();
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            Seo seo = _seoManager.GetById(id).Data;
            if (seo == null)
            {
                return NotFound();
            }
            var result = _seoManager.Delete(seo);
            if (result.Success)
            {
                return RedirectToAction("Index");
            }
            return BadRequest(result);
        }
    }
}
