using CodeTrails.Core.Utilities.Results;
using CodeTrails.Entities.Models;
using CodeTrails.Entities;

namespace CodeTrails.Business.Abstract
{
    public interface IBlogCategoryService
    {
        IResult Add(BlogCategoryResource blogCategoryn);
        IResult Update(BlogCategoryResource blogCategory);
        IResult Delete(int Id);
        IDataResult<IEnumerable<BlogCategorySelectDto>> GetCategories(int selectedLanguageId);
        IDataResult<IEnumerable<BlogCategoryTranslationMatrix>> GetCategoryTranslationsMatrix(int langId, int mainId);
        IDataResult<BlogCategory> Find(int Id);
        IDataResult<BlogCategoryTranslation> GetBlogCategoryTranslation(int langId, int id);
        IDataResult<IEnumerable<SimpleBlogCategoryModel>> GetSimpleList(int selectedLanguageId);
        IResult InsertOrUpdate(BlogCategoryResource blogCategory);
        IDataResult<BlogCategoryResource> GetForTranslator(int id, int languageId);
    }
}
