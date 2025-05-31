using CodeTrails.Business.Abstract;
using CodeTrails.Core.Utilities.Results;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities;
using CodeTrails.Models;
using System.Collections.Generic;

namespace CodeTrails.Business.Concrete
{
    public class ServiceManager : IServicesService
    {
        IServiceDal _serviceDal;
        public ServiceManager(IServiceDal serviceDal)
        {
            _serviceDal  = serviceDal;
        }

        public IResult Add(ServiceTranslation ServiceTranslation, string Path)
        {
           _serviceDal.Add(ServiceTranslation, Path);
            return new SuccessResult();
        }

        public IResult Delete(int Id)
        {
            _serviceDal.Delete(Id);
            return new SuccessResult();
        }

        public IDataResult<Service> Find(int Id)
        {
            return new SuccessDataResult<Service>(_serviceDal.Find(Id));
        }

        public IDataResult<List<ServicesModel>> GetAll(List<Language> languages)
        {
            return new SuccessDataResult<List<ServicesModel>>(_serviceDal.GetAll(languages));
        }

		public IDataResult<List<Service>> GetAll(int languageId)
		{
			return new SuccessDataResult<List<Service>>(_serviceDal.GetAll(languageId));
		}

		public IDataResult<ServiceTranslation> GetTranslation(int Id, int LangId)
        {
            return new SuccessDataResult<ServiceTranslation>(_serviceDal.GetTranslation(Id,LangId));
        }

        public IResult Update(ServiceTranslation ServiceTranslation, string Path)
        {
            _serviceDal.Update(ServiceTranslation, Path);
            return new SuccessResult();
        }
    }
}
