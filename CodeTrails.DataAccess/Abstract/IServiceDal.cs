using CodeTrails.Entities;
using CodeTrails.Models;
using Core.DataAccess;
using System.Collections.Generic;

namespace CodeTrails.DataAccess.Abstract
{
    public interface IServiceDal
    {
        List<ServicesModel> GetAll(List<Language> languages);
        List<Service> GetAll(int languageId);
        Service Find(int Id);
        ServiceTranslation GetTranslation(int Id, int LangId);
        void Add(ServiceTranslation ServiceTranslation, string Path);
        void Update (ServiceTranslation ServiceTranslation, string Path);
        void Delete (int Id);
    }
}
