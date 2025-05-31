using CodeTrails.Core.Utilities.Results;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using CodeTrails.Entities.TransferEntities;
using System.Web.Mvc;

namespace CodeTrails.Business.Abstract
{
    public interface IVehiclesOfPlatesService
    {
        IResult Add(VehiclesOfPlates vehiclesOfPlates);
        IResult Update(VehiclesOfPlates vehiclesOfPlates);
        IResult Delete(VehiclesOfPlates vehiclesOfPlates);
        IDataResult<List<VehiclesOfPlates>> GetAll();
        IDataResult<VehiclesOfPlates> GetById(int id);
        IDataResult<List<SelectListItem>> GetVehicles();
    }
}