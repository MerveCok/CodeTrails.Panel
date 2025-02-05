using CodeTrails.Business.Abstract;
using CodeTrails.Core.Utilities.Results;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.DataAccess.Concrete;
using CodeTrails.Entities.Models;
using CodeTrails.Entities;
using System.Collections.Generic;


namespace CodeTrails.Business.Concrete
{
    public class FaqManager: IFaqService
    {
        IFaqDal _faqDal;
        public FaqManager(IFaqDal faqDal)
        {
            _faqDal = faqDal;
        }
        public IDataResult<List<FaqModel>> GetFaqs(List<Entities.Language> languages)
        {
            return new SuccessDataResult<List<FaqModel>>(_faqDal.GetFaqs(languages));
        }

        public IDataResult<FaqTranslation> GetFaqTranslation(int langId, int id)
        {

            return new SuccessDataResult<FaqTranslation>(_faqDal.GetFaqTranslation(langId, id));
        }
        public IResult Update(FaqTranslation faqTranslation)
        {
            _faqDal.Update(faqTranslation);
            return new SuccessResult();
        }
        public IResult Add(FaqTranslation faqTranslation)
        {
            _faqDal.Add(faqTranslation);
            return new SuccessResult();
        }

        public IResult Delete(int Id)
        {
            _faqDal.Delete(Id);
            return new SuccessResult();
        }
    }
}
