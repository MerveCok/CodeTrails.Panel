using CodeTrails.Core.Languages.Seo;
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
    public class aSeoController : AdminsController
    {
        private MerAppDbContext db;
        private readonly ISeoService _seoService;

        public aSeoController(MerAppDbContext db, UserManager<ApplicationUser> userManager, ILanguageService languageService, ISeoService seoService) : base(userManager, languageService)
        {
            this.db = db;
            _seoService = seoService;
        }

        // GET: Admin/Seo
        public ActionResult Index()
        {
            return View(db.Seo.ToList());
        }

        // GET: Admin/Seo/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }
            Seo seo = db.Seo.Find(id);
            if (seo == null)
            {
                return NotFound();
            }
            return View(seo);
        }

        // GET: Admin/Seo/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Admin/Seo/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Seo seo)
        {
            try
            {
seo.Path = _seoService.SeoPathCheckAmdFix(seo.Path, seo.SeoId);
                db.Seo.Add(seo);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
            }

            return View(seo);
        }

        // GET: Admin/Seo/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }
            Seo seo = db.Seo.Find(id);
            if (seo == null)
            {
                return NotFound();
            }
            return View(seo);
        }

        // POST: Admin/Seo/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Seo seo)
        {
            try
            {
 seo.Path = _seoService.SeoPathCheckAmdFix(seo.Path, seo.SeoId);
                db.Entry(seo).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
            }

            return View(seo);
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            var seo = db.Seo.FirstOrDefault(x => x.SeoId == id);
            if (seo != null)
            {
                try
                {
                    db.Seo.Remove(seo);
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
