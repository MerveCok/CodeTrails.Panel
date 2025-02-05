using CodeTrails.Entities;
using CodeTrails.Models.Identity;
using CodeTrails.Services.LanguageService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace CodeTrails.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class aSettingsController : AdminsController
    {
        private readonly MerAppDbContext db;

        public aSettingsController(MerAppDbContext db, UserManager<ApplicationUser> userManager, ILanguageService languageService) : base(userManager, languageService)
        {
            this.db = db;
        }
        // GET: Admin/PageTranslations
        public ActionResult Index()
        {
            return View(db.Settings.ToList());
        }

        public ActionResult Translator(string section, string key)
        {
            if (string.IsNullOrEmpty(section) || string.IsNullOrEmpty(key))
            {
                return View();
            }
            var setting = db.Settings.FirstOrDefault(x => x.Section.Equals(section) && x.Key.Equals(key));
            return View(setting);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Translator(Settings model)
        {
            try
            {
 if (!db.Settings.Any(x => x.Section.Equals(model.Section) && x.Key.Equals(model.Key)))
                {
                    db.Settings.Add(model);
                }
                else
                {
                    db.Entry(model).State = EntityState.Modified;
                }
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
            }

            return View(model);
        }

        [HttpGet]
        public ActionResult Delete(string section, string key)
        {
            var setting = db.Settings.FirstOrDefault(x => x.Section.Equals(section) && x.Key.Equals(key));
            if (setting != null)
            {
                try
                {
                    db.Settings.Remove(setting);
                    db.SaveChanges();
                    return Json(true);
                }
                catch (System.Exception)
                {
                    return Json(false);
                }
            }
            return Json(false);
        }
    }
}
