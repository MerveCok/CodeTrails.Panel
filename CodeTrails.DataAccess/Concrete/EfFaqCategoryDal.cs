using CodeTrails.Core.Languages;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeTrails.DataAccess.Concrete
{
    public class EfFaqCategoryDal : IFaqCategoryDal
    {
        private readonly MerAppDbContext _context;
        private readonly IActiveLanguageService _languageService;
        public EfFaqCategoryDal(MerAppDbContext context, IActiveLanguageService languageService)
        {
            _context = context;
            _languageService = languageService;
        }
        public void Add(FaqCategoryTranslation faqCategoryTranslation)
        {
            faqCategoryTranslation.FaqCategory = new FaqCategory { IsActive = true, OrderId = 0 };
            _context.Add(faqCategoryTranslation);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var faqCategory = _context.FaqCategories
                 .Include(k => k.FaqCategoryTranslations)
                 .FirstOrDefault(k => k.FaqCategoryId == id);
            if (faqCategory != null)
            {
                _context.RemoveRange(faqCategory.FaqCategoryTranslations);
                _context.Remove(faqCategory);
                _context.SaveChanges();
            }
        }

        public List<FaqCategoryModel> GetFaqCategories(List<Language> languages)
        {
            var faqCategories = _context.FaqCategories
              .Include(k => k.FaqCategoryTranslations)
              .ToList();
            var categoriesList = new List<FaqCategoryModel>();
            foreach (var faqCategory in faqCategories)
            {
                var a = new Dictionary<int, bool>();
                foreach (var lang in languages)
                {
                    if ((faqCategory.FaqCategoryTranslations.Count(p => p.LanguageId == lang.LanguageId)) > 0)
                    {
                        a.Add(lang.LanguageId, true);
                    }
                    else
                    {
                        a.Add(lang.LanguageId, false);
                    }
                }
                var categoryName = faqCategory.FaqCategoryTranslations.FirstOrDefault(p => p.LanguageId == _languageService.LanguageId);
                categoriesList.Add(new FaqCategoryModel()
                {
                    FaqCategoryId = faqCategory.FaqCategoryId,
                    FaqCategoryName = categoryName == null ? faqCategory.FaqCategoryId.ToString() : categoryName.CategoryName,
                    OrderId = faqCategory.OrderId,
                    TranslationArr = a
                });
            }
            return categoriesList;
        }

        public List<FaqCategorySelectListModel> GetFaqCategoryTranslationSelectList(int langId)
        {
            var result= _context.FaqCategoryTranslations
                .Where(f => f.LanguageId == _languageService.LanguageId)
                .Select(k=> new FaqCategorySelectListModel
                {
                    FaqCategoryId= k.FaqCategoryId,
                    FaqCategoryName=k.CategoryName
                }).ToList();
            return result;
        }

        public FaqCategoryTranslation GetFaqCategoryTranslation(int langId, int id)
        {
            var faqCategoryTranslation = _context.FaqCategoryTranslations
                .Include(x => x.FaqCategory)
                .Where(p => p.FaqCategoryId == id && p.LanguageId == langId)
                .FirstOrDefault();
            if (faqCategoryTranslation is null)
            {
                faqCategoryTranslation = new FaqCategoryTranslation()
                {
                    LanguageId = langId,
                    FaqCategoryId = id
                };

            }
            return faqCategoryTranslation;
        }

        public void Update(FaqCategoryTranslation faqCategoryTranslation)
        {
            _context.FaqCategoryTranslations.Update(faqCategoryTranslation);
            _context.SaveChanges();
        }
    }
}
