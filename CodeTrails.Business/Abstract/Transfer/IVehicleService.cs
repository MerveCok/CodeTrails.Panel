using CodeTrails.Core.Utilities.Results;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using CodeTrails.Entities.TransferEntities;
using System.Web.Mvc;

namespace CodeTrails.Business.Abstract
{
    public interface IVehicleService
    {
        IDataResult<List<VehicleModel>> GetAll(List<Language> languages);
        IDataResult<List<Vehicle>> GetAllVehicle();
        IDataResult<List<SelectListItem>> GetVehicleSelectList(int langId);
        IDataResult<Vehicle> Find(int Id);
        IDataResult<VehicleTranslation> GetTranslation(int Id, int LangId);
        IResult Update(VehicleTranslation VehicleTranslation);
        IResult Delete(int Id);
    }
}
