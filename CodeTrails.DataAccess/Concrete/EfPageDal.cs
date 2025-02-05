using CodeTrails.Core.Languages;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities;
using CodeTrails.Entities.Enums;
using CodeTrails.Entities.Models;
using Core.DataAccess.EntityFramework;
using Microsoft.EntityFrameworkCore;
using System.Web.Mvc;

namespace CodeTrails.DataAccess.Concrete
{
    public class EfPageDal : EfEntityRepositoryBase<Page, MerAppDbContext>, IPageDal
    {
        private readonly MerAppDbContext _context;
        public EfPageDal(MerAppDbContext context) : base(context)
        {
            _context = context;
        }
        public void Add(PageTranslation pageTranslation)
        {
            var page = new Page()
            {
                DateCreated = DateTime.Now,
                DateUpdated = DateTime.Now,
                IsActive = true,
                IsDeleteAble = true,
            };
            pageTranslation.Page = page;
            pageTranslation.Seo.LanguageId = pageTranslation.LanguageId;

            _context.PageTranslations.Add(pageTranslation);
            _context.SaveChanges();
            pageTranslation.Seo.TableMainId = page.PageId;
            pageTranslation.Seo.TableTranslationId = pageTranslation.PageTranslationId;
            _context.SaveChanges();

        }

        public List<PageModel> GetAll(List<Language> languages)
        {
            var pageModels = new List<PageModel>();
            foreach (var page in _context.Pages.Include(x => x.PageTranslations).ThenInclude(x => x.Seo))
            {
                var a = new Dictionary<int, bool>();
                foreach (var lang in languages)
                {
                    if ((page.PageTranslations.Count(p => p.LanguageId == lang.LanguageId)) > 0)
                    {
                        a.Add(lang.LanguageId, true);
                    }
                    else
                    {
                        a.Add(lang.LanguageId, false);
                    }
                }
                string pageName = page.PageTranslations.Select(x => x.PageName).FirstOrDefault();
                var seo = page.PageTranslations.Where(x => x.Seo != null).FirstOrDefault();
                var seoTypeId = seo == null ? SeoType.PageTranslation.GetHashCode() : seo.Seo.SeoTypeId;
                var seoTypeList = SeoTypeList();
                seoTypeList.Add(new SelectListItem { Text = "Recent Work", Value = SeoType.RecentWorkTranslation.GetHashCode().ToString() });
                var seoType = seoTypeList.Where(x => x.Value == seoTypeId.ToString()).FirstOrDefault();
                pageModels.Add(new PageModel()
                {
                    PageId = page.PageId,
                    PageName = string.IsNullOrEmpty(pageName) ? page.PageId.ToString() : pageName,
                    SeoTypeName = seoType == null ? "Other Page" : seoType.Text,
                    IsDeleteAble = page.IsDeleteAble,
                    TranslationArr = a,
                });
            }
            return pageModels;
        }

        public Seo GetSeoTypeId(int id)
        {
            return _context.PageTranslations.Include(x => x.Seo).Where(p => p.PageId == id).FirstOrDefault().Seo;
        }

        public PageTranslation GetTranslation(int id,int languageId)
        {
            var pageTranslation = _context.PageTranslations
                .Include(x => x.Seo)
                .Where(p => p.LanguageId == languageId && p.PageId == id)
                .FirstOrDefault();
            if(pageTranslation is null)
            {
                pageTranslation = new PageTranslation();
            }
            if (pageTranslation.Seo == null)
            {
                pageTranslation.Seo = new Seo();
            }
            return pageTranslation;
        }

        public List<SelectListItem> SeoTypeList()
        {
            var result = new List<SelectListItem>();
            result.Add(new SelectListItem { Text = "Page", Value = SeoType.PageTranslation.GetHashCode().ToString() });
            result.Add(new SelectListItem { Text = "Home Page", Value = SeoType.HomeIndex.GetHashCode().ToString() });
            result.Add(new SelectListItem { Text = "About Page", Value = SeoType.HomeAbout.GetHashCode().ToString() });
            result.Add(new SelectListItem { Text = "Contact Page", Value = SeoType.HomeContact.GetHashCode().ToString() });
            result.Add(new SelectListItem { Text = "GetQuote Page", Value = SeoType.GetQuote.GetHashCode().ToString() });
            return result;
        }

        public void Update(PageTranslation pageTranslation, Seo seo)
        {
            seo.Path = pageTranslation.Seo.Path;
            seo.Title = pageTranslation.Seo.Title;
            seo.Description = pageTranslation.Seo.Description;
            seo.LanguageId = pageTranslation.LanguageId;
            pageTranslation.Seo = seo;
            pageTranslation.SeoId = seo.SeoId;
            if (!_context.PageTranslations.Any(p => p.LanguageId == pageTranslation.LanguageId && p.PageId == pageTranslation.PageId))
            {
                _context.PageTranslations.Add(pageTranslation);
                _context.SaveChanges();
                pageTranslation.Seo.TableTranslationId = pageTranslation.PageTranslationId;
                pageTranslation.Seo.TableMainId = pageTranslation.PageId;
                _context.Entry(pageTranslation.Seo).State = EntityState.Modified;
            }
            else
            {
                _context.Attach(pageTranslation);
                _context.Entry(pageTranslation).State = EntityState.Modified;
                _context.Entry(pageTranslation.Seo).State = EntityState.Modified;
            }
            _context.SaveChanges();
        }
    }
}
