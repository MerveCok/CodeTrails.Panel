using CodeTrails.Core.Utilities.Results;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using CodeTrails.Entities.TransferEntities;
using System.Web.Mvc;

namespace CodeTrails.Business.Abstract
{
    public interface IVehiclesOfDriversService
    {
        IResult Add(VehicleOfDrivers vehicleOfDrivers);
        IResult Update(VehicleOfDrivers vehicleOfDrivers);
        IResult Delete(VehicleOfDrivers vehicleOfDrivers);
        IDataResult<List<VehicleOfDrivers>> GetAll();
        IDataResult<VehicleOfDrivers> GetById(int id);
        IDataResult<List<SelectListItem>> GetDriverTypes();
    }
}