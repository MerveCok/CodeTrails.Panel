using CodeTrails.Core.Languages;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeTrails.DataAccess.Concrete
{
    public class EfFaqDal: IFaqDal
    {
        private readonly MerAppDbContext _context;
        private readonly IActiveLanguageService _languageService;
        public EfFaqDal(MerAppDbContext context, IActiveLanguageService languageService)
        {
            _context = context;
            _languageService = languageService;
        }

        public void Add(FaqTranslation faqTranslation)
        {
            _context.Add(faqTranslation);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var faq = _context.Faqs
                  .Include(k => k.FaqTranslations)
                  .FirstOrDefault(k => k.FaqId == id);
            if (faq != null)
            {
                _context.RemoveRange(faq.FaqTranslations);
                _context.Remove(faq);
                _context.SaveChanges();
            }
        }

        public List<FaqModel> GetFaqs(List<Entities.Language> languages)
        {
            var faqs = _context.Faqs
               .Include(k => k.FaqTranslations)
               .Include(k => k.FaqCategory)
               .ThenInclude(k => k.FaqCategoryTranslations)
               .ToList();
            var faqModels = new List<FaqModel>();
            foreach (var faq in faqs)
            {
                var a = new Dictionary<int, bool>();
                foreach (var lang in languages)
                {
                    if ((faq.FaqTranslations.Count(p => p.LanguageId == lang.LanguageId)) > 0)
                    {
                        a.Add(lang.LanguageId, true);
                    }
                    else
                    {
                        a.Add(lang.LanguageId, false);
                    }
                }
                var faqName = faq.FaqTranslations
                    .Where(x => x.LanguageId == _languageService.LanguageId)
                    .Select(x => x.FaqQuestion)
                    .FirstOrDefault();
                var categoryName = faq.FaqCategory.FaqCategoryTranslations.Where(k => k.LanguageId == _languageService.LanguageId).Select(l => l.CategoryName).FirstOrDefault();

                faqModels.Add(new FaqModel()
                {
                    FaqId = faq.FaqId,
                    FaqCategoryName=categoryName,
                    FaqQuestion= string.IsNullOrEmpty(faqName) ? faq.FaqId.ToString() : faqName,
                    TranslationArr = a,
                });
            }
            return faqModels;
        }

        public FaqTranslation GetFaqTranslation(int langId, int id)
        {
            var faqTranslation = _context.FaqTranslations
                .Include(x => x.Faq)
                .Where(p => p.Faq.FaqId == id && p.LanguageId == langId)
                .FirstOrDefault();
            if (faqTranslation is null)
            {

                var faq = _context.Faqs.FirstOrDefault(x => x.FaqId == id);
                faqTranslation = new FaqTranslation()
                {
                    Faq = faq,
                    LanguageId = langId,
                    FaqId = id
                };

            }
            return faqTranslation;
        }

        public void Update(FaqTranslation faqTranslation)
        {
            _context.FaqTranslations.Update(faqTranslation);
            _context.SaveChanges();
        }
    }
}
