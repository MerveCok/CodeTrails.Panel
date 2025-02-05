using AutoMapper;
using CodeTrails.Core.Languages;
using CodeTrails.Core.Languages.Seo;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeTrails.DataAccess.Concrete
{
    public class EfBlogCategoryDal : IBlogCategoryDal
    {

        private readonly MerAppDbContext _context;
        private readonly IActiveLanguageService _languageService;
        private readonly ISeoService _seoService;
        private readonly IMapper _mapper;
        public EfBlogCategoryDal(MerAppDbContext context, IActiveLanguageService languageService, IMapper mapper, ISeoService seoService)
        {
            _context = context;
            _languageService = languageService;
            _seoService = seoService;
            _mapper = mapper;
        }

        public void Add(BlogCategoryResource blogCategory)
        {
            var item = _mapper.Map<BlogCategoryTranslation>(blogCategory);
            _context.BlogCategoryTranslation.Add(item);
            _context.Entry(item).State = EntityState.Added;
            if (item.BlogCategory.BlogCategoryId > 0)
            {
                _context.Entry(item.BlogCategory).State = EntityState.Modified;
            }
            else
            {
                _context.Entry(item.BlogCategory).State = EntityState.Added;
            }
            _context.SaveChanges();
            blogCategory.Seo.TableMainId = item.BlogCategoryId;
            blogCategory.Seo.TableTranslationId = item.BlogCategoryTranslationId;
            //_context.Entry(item.Seo).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void Delete(int Id)
        {
            var BlogCategory = _context.BlogCategory
                .Include(k=>k.BlogCategoryTranslations)
                .ThenInclude(k=>k.Seo)
                .FirstOrDefault(k => k.BlogCategoryId == Id);
            if (BlogCategory != null)
            {
                _context.Seo.RemoveRange(BlogCategory.BlogCategoryTranslations.Select(k=>k.Seo).ToList());
                _context.BlogCategoryTranslation.RemoveRange(BlogCategory.BlogCategoryTranslations);
                _context.BlogCategory.Remove(BlogCategory);
                _context.SaveChanges();
            }
        }

        public BlogCategory Find(int Id)
        {
            var BlogCategory = _context.BlogCategory.FirstOrDefault(k => k.BlogCategoryId == Id);
            return BlogCategory;
        }

        public BlogCategoryTranslation GetBlogCategoryTranslation(int langId, int id)
        {
            var BlogCategoryTranslations = _context.BlogCategoryTranslation
                 .Include(x => x.BlogCategory)
                 .Include(x => x.Seo)
                 .Where(p => p.LanguageId == langId && p.BlogCategoryId == id)
                 .FirstOrDefault();
            if (BlogCategoryTranslations is null)
            {
                BlogCategoryTranslations = new BlogCategoryTranslation()
                {
                    LanguageId = langId,
                    BlogCategoryId = id,
                    BlogCategory = BlogCategoryTranslations is null ? new BlogCategory() : BlogCategoryTranslations.BlogCategory
                };
                BlogCategoryTranslations.Seo = new Seo();
            }
            return BlogCategoryTranslations;
        }

        public IEnumerable<BlogCategorySelectDto> GetCategories(int selectedLanguageId)
        {
            var blogCategories = _context.BlogCategory
              .Include(k => k.BlogCategoryTranslations)
              .ToList();
           var categories = blogCategories
                .Where(x=>x.BlogCategoryTranslations
                .Any(l=>l.LanguageId==selectedLanguageId))
                .Select(k=>new BlogCategorySelectDto
           {
               BlogCategoryId=k.BlogCategoryId,
               CategoryName=k.BlogCategoryTranslations.Where(x=>x.LanguageId==selectedLanguageId).FirstOrDefault().CategoryName
           });
            return categories;
        }

        public IEnumerable<BlogCategoryTranslationMatrix> GetCategoryTranslationsMatrix(int languageId, int? mainBlogCategoryId)
        {
              var a = _context.BlogCategoryTranslation
                .Include(x => x.BlogCategory)
                .Where(x => x.LanguageId == languageId && x.BlogCategory.MainBlogCategoryId == mainBlogCategoryId)

                .ToList();
            var result = _context.BlogCategoryTranslation
                .Include(x => x.BlogCategory)
                .Where(x => x.LanguageId == languageId);
                
            if(mainBlogCategoryId>0)
            {
                result = result.Where(l => l.BlogCategory.MainBlogCategoryId == mainBlogCategoryId);
            }
            var mainResult= result.Select(x => new BlogCategoryTranslationMatrix
            {
                IsActive = x.BlogCategory.IsActive,
                CategoryName = x.CategoryName,
                BlogCategoryId = x.BlogCategoryId,
                LanguageIds = x.BlogCategory.BlogCategoryTranslations.Select(y => y.LanguageId).ToList()
            });
            return mainResult;
           
        }

        public BlogCategoryResource GetForTranslator(int id, int languageId)
        {
            var blogCategoryTranslation = _context.BlogCategoryTranslation
               .Include(x => x.BlogCategory)
               .Include(x => x.Seo)
               .FirstOrDefault(x => x.BlogCategoryId == id && x.LanguageId == languageId);

            if (blogCategoryTranslation != null)
                return _mapper.Map<BlogCategoryResource>(blogCategoryTranslation);

            var blogCategory = _context.BlogCategory.FirstOrDefault(x => x.BlogCategoryId == id);
            return _mapper.Map<BlogCategoryResource>(blogCategory);
        }

        public IEnumerable<SimpleBlogCategoryModel> GetSimpleList(int selectedLanguageId)
        {
            return _context.BlogCategoryTranslation
                .Where(x => x.LanguageId == selectedLanguageId)
                .Select(x => new SimpleBlogCategoryModel
                {
                    BlogCategoryId = x.BlogCategoryId,
                    BlogCategoryName = x.CategoryName,
                    MainCategoryId = x.BlogCategory.MainBlogCategoryId
                });
        }

        public void Update(BlogCategoryResource blogCategory)
        {
            var dbItem = _context.BlogCategoryTranslation
                 .AsNoTracking()
                 .Include(x => x.BlogCategory)
                 .Include(x => x.Seo)
                 .FirstOrDefault(x => x.BlogCategoryId == blogCategory.BlogCategoryId && x.LanguageId == blogCategory.LanguageId);
            _mapper.Map(blogCategory, dbItem);
            _context.Attach(dbItem ?? throw new ArgumentNullException());
            _context.Entry(dbItem).State = EntityState.Modified;
            _context.Attach(dbItem.BlogCategory);
            _context.Entry(dbItem.BlogCategory).State = EntityState.Modified;
            _context.Attach(dbItem.Seo);
            _context.Entry(dbItem.Seo).State = EntityState.Modified;
            _context.SaveChanges();
            blogCategory.Seo.TableMainId = blogCategory.BlogCategoryId;
            blogCategory.Seo.TableTranslationId = blogCategory.BlogCategoryTranslationId;
            _context.SaveChanges();
        }
    }
}
