using CodeTrails.Core.Utilities.Results;
using CodeTrails.Entities;
using System.Collections.Generic;

namespace CodeTrails.Business.Abstract
{
    public interface ISettingService
    {
        IResult Add(Settings seo);
        IResult Update(Settings seo);
        IResult Delete(Settings seo);
        IDataResult<List<Settings>> GetAll();
        IDataResult<Settings> GetById(string section, string key);
    }
}
