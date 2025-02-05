using CodeTrails.Entities;
using CodeTrails.Entities.Models;

namespace CodeTrails.DataAccess.Abstract
{
    public interface IBlogCategoryDal 
    {
        IEnumerable<BlogCategorySelectDto> GetCategories(int selectedLanguageId);
        BlogCategoryTranslation GetBlogCategoryTranslation(int langId, int id);
        void Add(BlogCategoryResource blogCategory);
        void Delete(int Id);
        void Update(BlogCategoryResource blogCategory);
        BlogCategory Find(int Id);
        IEnumerable<BlogCategoryTranslationMatrix> GetCategoryTranslationsMatrix(int langId, int? mainId);
        BlogCategoryResource GetForTranslator(int id, int languageId);
        IEnumerable<SimpleBlogCategoryModel> GetSimpleList(int selectedLanguageId);
    }
}
