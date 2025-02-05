using CodeTrails.Business.Abstract;
using CodeTrails.Core.Languages.Seo;
using CodeTrails.Core.Utilities.Results;
using CodeTrails.Entities;
using CodeTrails.Models;
using CodeTrails.Controllers;
using CodeTrails.Models.Identity;
using CodeTrails.Services.LanguageService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace CodeTrails.Areas.Cms.Controllers
{
    [Authorize(Roles = "Administrator")]
    [Area("Cms")]
    public class AllServicesController : AdminsController
    {
        private readonly ILanguageService _languageService;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly ISeoService _seoService;
        private readonly IServicesService _serviceService;
        public AllServicesController(IServicesService servicesService, UserManager<ApplicationUser> userManager, ILanguageService languageService, IHostingEnvironment hostingEnvironment, ISeoService seoService) : base(userManager, languageService)
        {
            _languageService = languageService;
            _hostingEnvironment = hostingEnvironment;
            _seoService = seoService;
            _serviceService = servicesService;
        }

        public IActionResult Index()
        {
            var languages = _languageService.GetLanguagesForAdministrators();

            List<ServicesModel> ServicesModels = _serviceService.GetAll(languages).Data;
            FillLanguageCodesViewBag();
            return View(ServicesModels);
        }

        public ActionResult Translator(int LanguageId, int id)
        {
            if (id == 0 && LanguageId == 0)
            {
                return BadRequest();
            }

            if (_languageService.Find(LanguageId) == null && _serviceService.Find(id) == null)
            {
                return NotFound();
            }

            var ServiceTranslations = _serviceService.GetTranslation(id, LanguageId).Data;

            return View(ServiceTranslations);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Translator(ServiceTranslation ServiceTranslation)
        {
            var path = _seoService.SeoPathCheckAmdFix(ServiceTranslation.Seo.Path, ServiceTranslation.Seo.SeoId);
            var result = _serviceService.Add(ServiceTranslation, path);
            if (result.Success)
                return RedirectToAction("Index");

            return View(ServiceTranslation);
        }

        // GET: Admin/PageTranslations/Create
        public ActionResult Create()
        {
            var model = new ServiceTranslation()
            {
                Seo = new Seo(),
                Service = new Service()
            };
            ViewBag.LanguageId = new SelectList(_languageService.GetLanguagesForAdministrators(), "LanguageId", "LangName");
            return View();
        }

        // POST: Admin/PageTranslations/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ServiceTranslation ServiceTranslation)
        {
            var Path = _seoService.SeoPathCheckAmdFix(ServiceTranslation.Seo.Path, ServiceTranslation.Seo.SeoId);
            var result = _serviceService.Update(ServiceTranslation, Path);
            if (result.Success)
                return RedirectToAction("Index");

            ViewBag.LanguageId = new SelectList(_languageService.GetLanguagesForAdministrators(), "LanguageId", "LangName");
            return View(ServiceTranslation);
        }
        [HttpGet]
        public ActionResult Delete(int id)
        {
            var result=_serviceService.Delete(id);
            if (result.Success)
            {
                return RedirectToAction("Index");
            }
            return BadRequest();
        }

        //public void DeleteFile(List<string> imagePath, int imageKindId)
        //{
        //    var imageKindFolderPath = db.ImageKinds.Find(imageKindId).PathFolder;
        //    foreach (var item in imagePath)
        //    {
        //        var url = $"/Uploads/{imageKindFolderPath}/{item}";
        //        url = _hostingEnvironment.WebRootPath + url.Replace("/", "\\");
        //        if (System.IO.File.Exists(url))
        //        {
        //            System.IO.File.Delete(url);
        //        }
        //    }
        //}
    }
}
