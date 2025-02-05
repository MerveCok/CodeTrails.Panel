using CodeTrails.Core.Utilities.Results;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using System.Collections.Generic;

namespace CodeTrails.Business.Abstract
{
    public interface IBlogArticleService
    {
        IResult Delete(int id);
        IDataResult<BlogArticleResource> GetForTranslator(int v, int languageId);
        IDataResult<IEnumerable<BlogArticleTranslationMatrix>> GetTranslationArray(int selectedLanguageId);
        IResult InsertOrUpdate(BlogArticleResource blogArticle);
    }
}
