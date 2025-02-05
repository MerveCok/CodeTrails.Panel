using CodeTrails.Core.Utilities.Results;
using CodeTrails.Entities;
using System.Collections.Generic;

namespace CodeTrails.Business.Abstract
{
    public interface ISeoManager
    {
        IResult Add(Seo seo);
        IResult Update(Seo seo);
        IResult Delete(Seo seo);
        IDataResult<List<Seo>> GetAll();
        IDataResult<Seo> GetById(int id);
        IDataResult<Seo> GetSeo(int id, int langId);
    }
}
