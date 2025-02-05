using CodeTrails.Business.Abstract;
using CodeTrails.Core.Utilities.Results;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities;
using System.Collections.Generic;
namespace CodeTrails.Business.Concrete
{
    public class SeoManager : ISeoManager
    {
        ISeoDal _seoDal;
        public SeoManager(ISeoDal seoDal)
        {
            _seoDal = seoDal;
        }
        public IResult Add(Seo seo)
        {
            _seoDal.Add(seo);
            return new SuccessResult();
        }

        public IResult Delete(Seo seo)
        {
            _seoDal.Delete(seo);
            return new SuccessResult();
        }

        public IDataResult<List<Seo>> GetAll()
        {
            return new SuccessDataResult<List<Seo>>(_seoDal.GetAll());
        }

        public IDataResult<Seo> GetById(int id)
        {
           return  new SuccessDataResult<Seo>(_seoDal.Get(u => u.SeoId == id));
        }

        public IDataResult<Seo> GetSeo(int id, int langId)
        {
            return new SuccessDataResult<Seo>(_seoDal.Get(u => u.SeoId == id && u.LanguageId==langId));
        }

        public IResult Update(Seo seo)
        {
            _seoDal.Update(seo);
            return new SuccessResult();
        }
    }
}
