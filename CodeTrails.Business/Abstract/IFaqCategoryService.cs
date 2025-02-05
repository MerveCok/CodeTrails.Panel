using CodeTrails.Core.Utilities.Results;
using CodeTrails.Entities.Models;
using CodeTrails.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace CodeTrails.Business.Abstract
{
    public interface IFaqCategoryService
    {
        IDataResult<List<FaqCategoryModel>> GetFaqCategories(List<Entities.Language> languages);
        IDataResult<FaqCategoryTranslation> GetFaqCategoryTranslation(int langId, int id);
        IDataResult<List<FaqCategorySelectListModel>> GetFaqCategoryTranslationSelectList(int langId);
        IResult Update(FaqCategoryTranslation faqCategoryTranslation);
        IResult Delete(int id);
        IResult Add(FaqCategoryTranslation faqCategoryTranslation);
    }
}
