using CodeTrails.Business.Abstract;
using CodeTrails.Core.Utilities.Results;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities;
using CodeTrails.Entities.Enums;
using CodeTrails.Entities.Models;

namespace CodeTrails.Business.Concrete
{
    public class BlogCategoryManager:IBlogCategoryService
    {
        IBlogCategoryDal _blogCategoryDal;
        public BlogCategoryManager(IBlogCategoryDal blogCategoryDal)
        {
            _blogCategoryDal = blogCategoryDal;
        }

        public IResult Add(BlogCategoryResource blogCategory)
        {
           _blogCategoryDal.Add(blogCategory);
            return new SuccessResult();
        }

        public IResult Delete(int Id)
        {
            _blogCategoryDal.Delete(Id);
            return new SuccessResult();
        }

        public IDataResult<BlogCategory> Find(int Id)
        {
            return new SuccessDataResult<BlogCategory>(_blogCategoryDal.Find(Id));
        }

        public IDataResult<BlogCategoryTranslation> GetBlogCategoryTranslation(int langId, int id)
        {
            return new SuccessDataResult<BlogCategoryTranslation>(_blogCategoryDal.GetBlogCategoryTranslation(langId, id));
        }

        public IDataResult<IEnumerable<BlogCategorySelectDto>> GetCategories(int selectListItem)
        {
            return new SuccessDataResult<IEnumerable<BlogCategorySelectDto>>(_blogCategoryDal.GetCategories(selectListItem));
        }
        public IDataResult<IEnumerable<BlogCategoryTranslationMatrix>> GetCategoryTranslationsMatrix(int langId, int mainId=0)
        {
            return new SuccessDataResult<IEnumerable<BlogCategoryTranslationMatrix>>(_blogCategoryDal.GetCategoryTranslationsMatrix(langId,mainId));
        }

        public IDataResult<BlogCategoryResource> GetForTranslator(int id, int languageId)
        {
            return new SuccessDataResult<BlogCategoryResource>(_blogCategoryDal.GetForTranslator(id, languageId));
        }

        public IDataResult<IEnumerable<SimpleBlogCategoryModel>> GetSimpleList(int selectedLanguageId)
        {
            return new SuccessDataResult<IEnumerable<SimpleBlogCategoryModel>>(_blogCategoryDal.GetSimpleList(selectedLanguageId));
        }

        public IResult InsertOrUpdate(BlogCategoryResource blogCategory)
        {
            blogCategory.Seo.SeoTypeId = SeoType.BlogCategoryTranslation.GetHashCode();
            blogCategory.Seo.LanguageId = blogCategory.LanguageId;
            if (blogCategory.BlogCategoryId > 0 && blogCategory.BlogCategoryTranslationId > 0 && blogCategory.LanguageId > 0)
            {
                Update(blogCategory);
            }
            else
            {
                Add(blogCategory);
            }
            return new SuccessResult();
        }

        public IResult Update(BlogCategoryResource blogCategory)
        {
            _blogCategoryDal.Update(blogCategory);
            return new SuccessResult();
        }
    }
}
