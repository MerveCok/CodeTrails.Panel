using CodeTrails.Business.Abstract;
using CodeTrails.Business.Concrete;
using CodeTrails.Core.Utilities.Results;
using CodeTrails.Entities;
using CodeTrails.Controllers;
using CodeTrails.Models.Identity;
using CodeTrails.Services.LanguageService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using IResult = CodeTrails.Core.Utilities.Results.IResult;

namespace CodeTrails.Areas.Cms.Controllers
{
    [Authorize(Roles = "Administrator")]
    [Area("Cms")]
    public class SettingController : AdminsController
    {
        private readonly ISettingService _settingService;

        public SettingController(ISettingService settingService, UserManager<ApplicationUser> userManager, ILanguageService languageService) : base(userManager, languageService)
        {
            _settingService = settingService;
        }
        // GET: Admin/PageTranslations
        public ActionResult Index()
        {
            var result = _settingService.GetAll();
            if (result.Success)
            {
                return View(result.Data);
            }
            return BadRequest(result);
        }

        public ActionResult Translator(string section, string key)
        {
            if (string.IsNullOrEmpty(section) || string.IsNullOrEmpty(key))
            {
                return View();
            }
            var result = _settingService.GetById(section, key);
            if (result.Success)
            {
                return View(result.Data);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Translator(Settings model)
        {
            try
            {
                var setting = _settingService.GetById(model.Section, model.Key);
                IResult result = null;
                if (setting.Data is null)
                {
                    result = _settingService.Add(model);
                }
                else
                {
                    result = _settingService.Update(model);
                }
                if (result.Success)
                {
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
            }
            return View(model);
        }

        [HttpGet]
        public ActionResult Delete(string section, string key)
        {
            if (string.IsNullOrEmpty(section) || string.IsNullOrEmpty(key))
            {
                return BadRequest();
            }
            var setting = _settingService.GetById(section,key);
            if (setting.Success)
            {
                var result = _settingService.Delete(setting.Data);
                if (result.Success)
                {
                    return RedirectToAction("Index");
                }
            }
            return BadRequest(setting);
        }
    }
}
