using CodeTrails.Core.Utilities.Results;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using CodeTrails.Entities.TransferEntities;
using System.Web.Mvc;

namespace CodeTrails.Business.Abstract
{
    public interface IVehiclesOfDriversService
    {
        IResult Add(VehicleOfDrivers seo);
        IResult Update(VehicleOfDrivers seo);
        IResult Delete(VehicleOfDrivers seo);
        IDataResult<List<VehicleOfDrivers>> GetAll();
        IDataResult<VehicleOfDrivers> GetById(int id);
        IDataResult<IQueryable<DriversType>> GetTypes(int languageId);
    }
}
