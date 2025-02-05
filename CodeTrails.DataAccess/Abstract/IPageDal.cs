using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using Core.DataAccess;
using System.Collections.Generic;
using System.Web.Mvc;

namespace CodeTrails.DataAccess.Abstract
{
    public interface IPageDal : IEntityRepository<Page>
    {
        List<PageModel> GetAll(List<Language> languages);
        List<SelectListItem> SeoTypeList();
        PageTranslation GetTranslation(int id,int languageId);
        void Add(PageTranslation pageTranslation);
        void Update(PageTranslation pageTranslation, Seo seo);
        Seo GetSeoTypeId(int id);
    }
}
