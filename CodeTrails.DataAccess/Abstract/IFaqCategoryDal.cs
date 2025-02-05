using CodeTrails.Entities;
using CodeTrails.Entities.Models;

namespace CodeTrails.DataAccess.Abstract
{
    public interface IFaqCategoryDal
    {
        void Add(FaqCategoryTranslation faqCategoryTranslation);
        void Delete(int id);
        List<FaqCategoryModel> GetFaqCategories(List<Language> languages);
        List<FaqCategorySelectListModel> GetFaqCategoryTranslationSelectList(int langId);
        FaqCategoryTranslation GetFaqCategoryTranslation(int langId, int id);
        void Update(FaqCategoryTranslation faqCategoryTranslation);
    }
}
