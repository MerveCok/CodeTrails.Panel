using AutoMapper;
using CodeTrails.Core.Languages;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities;
using CodeTrails.Entities.Enums;
using CodeTrails.Entities.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeTrails.DataAccess.Concrete
{
    public class EfBlogArticleDal : IBlogArticleDal
    {
        private readonly MerAppDbContext _context;
        private readonly IMapper _mapper;
        public EfBlogArticleDal(MerAppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public void Delete(int id)
        {
            var articles = _context.BlogArticle
                .Where(x => x.BlogArticleId == id)
                .Include(x => x.BlogArticleTranslations)
                .FirstOrDefault();
            if (articles != null)
            {

                var seos = _context.BlogArticleTranslation
                    .Where(x => x.BlogArticleId == articles.BlogArticleId)
                    .Include(x => x.Seo)
                    .Select(x => x.Seo);
                _context.Seo.RemoveRange(seos);
                _context.BlogArticleTranslation.RemoveRange(articles.BlogArticleTranslations);
                _context.BlogArticle.Remove(articles);


                var images = _context.ImageTranslations
                    .Include(x => x.Image)
                    .Where(x => x.Image.ModuleContentId == articles.BlogArticleId
                    && x.Image.ImageKindId == ImageKindType.BlogArticle.GetHashCode())
                    .ToList();
                foreach (var item in images)
                {
                    _context.ImageTranslations.Remove(item);
                    _context.Images.Remove(item.Image);
                }
                _context.SaveChanges();

            }
        }

        public BlogArticleResource GetForTranslator(int id, int languageId)
        {
            var blogArticleTranslation = _context.BlogArticleTranslation
                 .Include(x => x.BlogArticle)
                 .ThenInclude(x => x.ArticlesToCategories)
                 .Include(x => x.Seo)
                 .FirstOrDefault(x => x.BlogArticleId == id && x.LanguageId == languageId);

            if (blogArticleTranslation != null)
            {
                var result = _mapper.Map<BlogArticleResource>(blogArticleTranslation);
                return result;
            }

            var blogArticle = _context.BlogArticle
                .Include(x => x.ArticlesToCategories)
                .FirstOrDefault(x => x.BlogArticleId == id);
            return _mapper.Map<BlogArticleResource>(blogArticle);
        }

        public IEnumerable<BlogArticleTranslationMatrix> GetTranslationArray(int selectedLanguageId)
        {
            var result = _context.BlogArticleTranslation
               .Where(x => x.LanguageId == selectedLanguageId)
               .Include(x => x.BlogArticle).ThenInclude(x => x.BlogCategory)
               .Select(x => new BlogArticleTranslationMatrix
               {
                   IsActive = x.BlogArticle.IsActive,
                   ArticleTitle = x.ArticleTitle,
                   BlogArticleId = x.BlogArticleId,
                   LanguageIds = x.BlogArticle.BlogArticleTranslations.Select(y => y.LanguageId).ToList(),
                   BlogCategoryName = x.BlogArticle.BlogCategory.BlogCategoryTranslations.Select(m => m.CategoryName).FirstOrDefault()
               });
            return result;
        }

        public void InsertOrUpdate(BlogArticleResource blogArticleResource)
        {
            blogArticleResource.Seo.TableMainId = blogArticleResource.BlogArticleId;
            blogArticleResource.Seo.TableTranslationId = blogArticleResource.BlogArticleTranslationId;
            blogArticleResource.Seo.SeoTypeId = SeoType.BlogArticleTranslation.GetHashCode();
            blogArticleResource.Seo.LanguageId = blogArticleResource.LanguageId;
            if (blogArticleResource.BlogArticleId > 0 && blogArticleResource.BlogArticleTranslationId > 0 && blogArticleResource.LanguageId > 0)
            {
                Update(blogArticleResource);
            }
            else
            {
                Add(blogArticleResource);
            }
        }

        private void Add(BlogArticleResource blogArticleResource)
        {
            var item = _mapper.Map<BlogArticleTranslation>(blogArticleResource);
            item.DateCreated = DateTime.Now;
            _context.BlogArticleTranslation.Add(item);
            if (item.BlogArticle.BlogArticleId > 0)
            {
                _context.Entry(item.BlogArticle).State = EntityState.Modified;
            }
            else
            {
                _context.Entry(item.BlogArticle).State = EntityState.Added;
            }
            _context.SaveChanges();
            item.Seo.TableMainId = item.BlogArticleId;
            item.Seo.TableTranslationId = item.BlogArticleTranslationId;
            _context.SaveChanges();
        }

        private void Update(BlogArticleResource blogArticleResource)
        {
            var blogArticle = _context
               .BlogArticleTranslation
               .Include(x => x.Seo)
               .Include(x => x.BlogArticle)
               .ThenInclude(x => x.ArticlesToCategories)
               .FirstOrDefault(x => x.LanguageId == blogArticleResource.LanguageId && x.BlogArticleId == blogArticleResource.BlogArticleId);
            _mapper.Map(blogArticleResource, blogArticle);
            _context.SaveChanges();
        }
    }
}
