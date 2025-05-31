using CodeTrails.Admin.Services.LanguageService;
using CodeTrails.Business.Abstract;
using CodeTrails.Controllers;
using CodeTrails.Core.Languages.Seo;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using CodeTrails.Models.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;

namespace MerappAdmin.Controllers
{
    [Area("Cms")]
    public class BlogCategoryController : AdminsController
    {
        private readonly ILanguageService _languageService;
        private readonly IBlogCategoryService _blogCategoryService;
        private readonly ISeoService _seoService;

        public BlogCategoryController(UserManager<ApplicationUser> userManager, IBlogCategoryService blogCategoryService, ISeoService seoService, ILanguageService languageService) : base(userManager, languageService)
        {
            _languageService = languageService;
            _blogCategoryService = blogCategoryService;
            _seoService = seoService;
        }

        public IActionResult Index(int id = 0)
        {
            ViewBag.MainBlogCategoryId = id;
            var result = _blogCategoryService.GetCategoryTranslationsMatrix(SelectedLanguageId, id);
            if (result.Success)
            {
                FillLanguageCodesViewBag();
                return View(result.Data);
            }
            return BadRequest();
        }

        public IActionResult Translator(int? mainBlogCategoryId, int languageId = 0, int id = 0)
        {
            if (id > 0 && mainBlogCategoryId.HasValue)
            {
                throw new ArgumentException("BlogCategoryId and MainBlogCategoryId can not using together.");
            }

            var model = new BlogCategoryResource();
            model.Seo = new Seo();
            if (id > 0)
            {
                model = _blogCategoryService.GetForTranslator(id, languageId).Data;
            }

            if (mainBlogCategoryId.HasValue)
            {
                model.MainBlogCategoryId = mainBlogCategoryId;
            }
            FillMainBlogCategoryIdViewBag();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Translator(BlogCategoryResource blogCategory)
        {
            blogCategory.Seo.Path = _seoService.SeoPathCheckAmdFix(blogCategory.Seo.Path, blogCategory.Seo.SeoId);
            var result = _blogCategoryService.InsertOrUpdate(blogCategory);
            if (result.Success)
                return RedirectToAction("Index", new { id = blogCategory.MainBlogCategoryId });

            return View(blogCategory);
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            _blogCategoryService.Delete(id);
            return View("Index");
        }

        private void FillMainBlogCategoryIdViewBag()
        {
            var result = _blogCategoryService.GetSimpleList(SelectedLanguageId).Data
                .Select(x => new
                {
                    id = x.BlogCategoryId.ToString(),
                    parent = x.MainCategoryId.HasValue ? x.MainCategoryId.Value.ToString() : "#",
                    text = x.BlogCategoryName
                });
            ViewBag.MainBlogCategoryId = JsonConvert.SerializeObject(result, new JsonSerializerSettings() { });
            var liste= new List<SelectListItem>();
            liste.Add(new SelectListItem
            {
                Value= "0",
                Text= "SelectPlease"
            });
            liste.AddRange(_blogCategoryService.GetCategories(SelectedLanguageId).Data.Select(x => new SelectListItem
            {
                Text = x.CategoryName,
                Value = x.BlogCategoryId.ToString()
            }).ToList());
            ViewBag.Categories = liste;
        }

    }
}
