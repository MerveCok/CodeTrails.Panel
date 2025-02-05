using CodeTrails.Core.Utilities.Results;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeTrails.Business.Abstract
{
    public interface IAgencyService
    {
        IDataResult<List<Agency>> GetAgencies(bool isSupplier);
        IDataResult<Agency> GetAgency(int id);
        IDataResult<AgencyViewModel> GetAgencyModel(int id);
        IResult Update(AgencyViewModel agency);
        IResult Add(Agency agency);
        IResult Delete(int Id);
        IResult SettingsAdd(Agency agency, string path);
    }
}
