using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using CodeTrails.Entities.TransferEntities;
using System.Web.Mvc;

namespace CodeTrails.DataAccess.Abstract
{
    public interface IPlaceDal
    {
        List<PlacesModel> GetAll(List<Language> languages);
        Place Find(int Id);
        PlaceTranslation GetTranslation(int Id, int LangId);
        void Update (PlaceTranslation PlaceTranslation);
        void Delete (int Id);
        List<SelectListItem> GetAll(int langId);
        List<PlaceTranslation> GetAllPlaceTranslation();
    }
}
