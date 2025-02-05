using CodeTrails.Business.Abstract;
using CodeTrails.Core.Languages.Seo;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using CodeTrails.Models.Identity;
using CodeTrails.Services.LanguageService;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace CodeTrails.Controllers
{
    public class BlogArticleController : AdminsController
    {

        private readonly IBlogArticleService _blogArticleService;
        private readonly IBlogCategoryService _categoryService;
        private readonly ISeoService _seoService;

        public BlogArticleController(UserManager<ApplicationUser> userManager, IBlogArticleService blogArticleService, ILanguageService languageService, IBlogCategoryService categoryService, ISeoService seoService) : base(userManager, languageService)
        {
            _blogArticleService = blogArticleService;
            _categoryService = categoryService;
            _seoService = seoService;
        }
        public IActionResult Index()
        {
            var result = _blogArticleService.GetTranslationArray(SelectedLanguageId).Data;
            FillLanguageCodesViewBag();
            return View(result);
        }

        public ActionResult Translator(int? id, int languageId)
        {
            var model = new BlogArticleResource { Seo = new SeoResource() };
            if (id.HasValue)
            {
                model = _blogArticleService.GetForTranslator(id.GetValueOrDefault(0), languageId).Data;
            }
            FillCategoryListViewBag();
            if (model.Seo == null)
            {
                model.Seo = new SeoResource();
            }
            return View(model);
        }

        [HttpPost]
        public ActionResult Translator(int? id, int languageId, BlogArticleResource blogArticle)
        {
            if (blogArticle.BlogCategoryId <= 0)
            {
                ModelState.AddModelError("BlogCategoryId", "Blog Category Id is required.");
            }
            try
            {
                blogArticle.Seo.Path = _seoService.SeoPathCheckAmdFix(blogArticle.Seo.Path, blogArticle.Seo.SeoId);
                _blogArticleService.InsertOrUpdate(blogArticle);
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
            }

            FillCategoryListViewBag();
            return View(blogArticle);
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            _blogArticleService.Delete(id);
            return View("Index");
        }

        private void FillCategoryListViewBag()
        {
            var result = _categoryService.GetSimpleList(SelectedLanguageId).Data
     .Select(x => new
     {
         id = x.BlogCategoryId.ToString(),
         parent = x.MainCategoryId.HasValue ? x.MainCategoryId.Value.ToString() : "#",
         text = x.BlogCategoryName
     });
            ViewBag.MainBlogCategoryId = JsonConvert.SerializeObject(result, new JsonSerializerSettings() { });
            var liste = new List<SelectListItem>();
            liste.Add(new SelectListItem
            {
                Value = "0",
                Text = "SelectPlease"
            });
            liste.AddRange(_categoryService.GetCategories(SelectedLanguageId).Data.Select(x => new SelectListItem
            {
                Text = x.CategoryName,
                Value = x.BlogCategoryId.ToString()
            }).ToList());
            ViewBag.Categories = liste;
        }
    }
}
