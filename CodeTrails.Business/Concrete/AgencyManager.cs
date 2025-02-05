using CodeTrails.Business.Abstract;
using CodeTrails.Core.Utilities.Results;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.DataAccess.Concrete;
using CodeTrails.Entities.Models;
using CodeTrails.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeTrails.Business.Concrete
{
    public class AgencyManager : IAgencyService
    {
        IAgencyDal _agencyDal;
        public AgencyManager(IAgencyDal agencyDal)
        {
            _agencyDal = agencyDal;
        }
        public IDataResult<List<Agency>> GetAgencies(bool isSupplier)
        {
            return new SuccessDataResult<List<Agency>>(_agencyDal.GetAgencies(isSupplier));
        }

        public IDataResult<Agency> GetAgency(int id)
        {
            return new SuccessDataResult<Agency>(_agencyDal.GetAgency(id));
        }
        public IDataResult<AgencyViewModel> GetAgencyModel(int id)
        {
            return new SuccessDataResult<AgencyViewModel>(_agencyDal.GetAgencyModel(id));
        }
        public IResult Update(AgencyViewModel agency)
        {
            _agencyDal.Update(agency);
            return new SuccessResult();
        }
        public IResult SettingsAdd(Agency agency, string path)
        {
            _agencyDal.SettingsAdd(agency, path);
            return new SuccessResult();
        }
        public IResult Add(Agency agency)
        {
            _agencyDal.Add(agency);
            return new SuccessResult();
        }

        public IResult Delete(int Id)
        {
            _agencyDal.Delete(Id);
            return new SuccessResult();
        }
    }
}
