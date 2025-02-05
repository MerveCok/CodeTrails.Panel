using CodeTrails.Entities.Models;
using CodeTrails.Entities;
using System.Collections.Generic;
using CodeTrails.Core.Utilities.Results;
using System.Web.Mvc;

namespace CodeTrails.Business.Abstract
{
    public interface IPageService
    {
        IDataResult<List<PageModel>> GetAll(List<Entities.Language> languages);
        IDataResult<List<SelectListItem>> SeoTypeList();
        IDataResult<PageTranslation> GetTranslation( int id, int languageId);
        IResult Add(PageTranslation pageTranslation);
        IResult Update(PageTranslation pageTranslation, Seo seo);
        IResult Delete(int Id);
        IDataResult<Seo> GetSeoTypeId(int id);
        IDataResult<Page> Find(int id);
        IDataResult<List<Page>> AllPage();
    }
}
