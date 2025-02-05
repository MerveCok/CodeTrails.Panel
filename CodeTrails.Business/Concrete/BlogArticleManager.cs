using CodeTrails.Business.Abstract;
using CodeTrails.Core.Utilities.Results;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities.Models;

namespace CodeTrails.Business.Concrete
{
    public class BlogArticleManager :IBlogArticleService
    {
        IBlogArticleDal _blogArticleDal;
        public BlogArticleManager(IBlogArticleDal blogArticleDal)
        {
            _blogArticleDal = blogArticleDal;
        }

        public IResult Delete(int id)
        {
            _blogArticleDal.Delete(id);
            return new SuccessResult();
        }

        public IDataResult<BlogArticleResource> GetForTranslator(int id, int languageId)
        {
            return new SuccessDataResult<BlogArticleResource>(_blogArticleDal.GetForTranslator(id, languageId));
        }

        public IDataResult<IEnumerable<BlogArticleTranslationMatrix>> GetTranslationArray(int selectedLanguageId)
        {
            return new SuccessDataResult<IEnumerable<BlogArticleTranslationMatrix>>(_blogArticleDal.GetTranslationArray(selectedLanguageId));
        }

        public IResult InsertOrUpdate(BlogArticleResource blogArticleResource)
        {
            _blogArticleDal.InsertOrUpdate(blogArticleResource);
            return new SuccessResult();
        }
    }
}
