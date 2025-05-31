using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using CodeTrails.Entities.TransferEntities;
using System.Web.Mvc;

namespace CodeTrails.DataAccess.Abstract
{
    public interface IVehicleDal
    {
        List<VehicleModel> GetAll(List<Language> languages);
        Vehicle Find(int Id);
        VehicleTranslation GetTranslation(int Id, int LangId);
        void Update (VehicleTranslation VehicleTranslation);
        void Delete (int Id);
        List<SelectListItem> GetAll(int langId);
        List<Vehicle> GetAllVehicle();
    }
}
