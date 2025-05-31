using CodeTrails.Core.Utilities.Results;
using CodeTrails.Entities;
using CodeTrails.Models;
using System.Collections.Generic;

namespace CodeTrails.Business.Abstract
{
    public interface IServicesService
    {
        IDataResult<List<ServicesModel>> GetAll(List<Entities.Language> languages);
        IDataResult<List<Service>> GetAll(int languageId);
        IDataResult<Service> Find(int Id);
        IDataResult<ServiceTranslation> GetTranslation(int Id, int LangId);
        IResult Add(ServiceTranslation ServiceTranslation, string Path);
        IResult Update(ServiceTranslation ServiceTranslation, string Path);
        IResult Delete(int Id);
    }
}
