using CodeTrails.Business.Abstract;
using CodeTrails.Core.Utilities.Results;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.DataAccess.Concrete;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace CodeTrails.Business.Concrete
{
    public class FaqCategoryManager : IFaqCategoryService
    {
        IFaqCategoryDal _faqCategoryDal;
        public FaqCategoryManager(IFaqCategoryDal faqCategoryDal)
        {
            _faqCategoryDal = faqCategoryDal;
        }
        public IResult Add(FaqCategoryTranslation faqCategoryTranslation)
        {
            _faqCategoryDal.Add(faqCategoryTranslation);
            return new SuccessResult();
        }

        public IResult Delete(int id)
        {
            _faqCategoryDal.Delete(id);
            return new SuccessResult();
        }

        public IDataResult<List<FaqCategoryModel>> GetFaqCategories(List<Entities.Language> languages)
        {
            return new SuccessDataResult<List<FaqCategoryModel>>(_faqCategoryDal.GetFaqCategories(languages));
        }

        public IDataResult<FaqCategoryTranslation> GetFaqCategoryTranslation(int langId, int id)
        {
            return new SuccessDataResult<FaqCategoryTranslation>(_faqCategoryDal.GetFaqCategoryTranslation(langId, id));
        }

        public IDataResult<List<FaqCategorySelectListModel>> GetFaqCategoryTranslationSelectList(int langId)
        {
            return new SuccessDataResult<List<FaqCategorySelectListModel>>(_faqCategoryDal.GetFaqCategoryTranslationSelectList(langId));
        }

        public IResult Update(FaqCategoryTranslation faqCategoryTranslation)
        {
            _faqCategoryDal.Update(faqCategoryTranslation);
            return new SuccessResult();
        }
    }
}
