using CodeTrails.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeTrails.DataAccess.Abstract
{
    public interface IBlogArticleDal
    {
        void Delete(int id);
        BlogArticleResource GetForTranslator(int id, int languageId);
        IEnumerable<BlogArticleTranslationMatrix> GetTranslationArray(int selectedLanguageId);
        void InsertOrUpdate(BlogArticleResource blogArticleResource);
    }
}
