using CodeTrails.Core.Utilities.Results;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using CodeTrails.Entities.TransferEntities;
using System.Web.Mvc;

namespace CodeTrails.Business.Abstract
{
    public interface IPlacesService
    {
        IDataResult<List<PlacesModel>> GetAll(List<Language> languages);
        IDataResult<List<PlaceTranslation>> GetAllPlaceTranslation();
        IDataResult<List<SelectListItem>> GetPlaceSelectList(int langId);
        IDataResult<Place> Find(int Id);
        IDataResult<PlaceTranslation> GetTranslation(int Id, int LangId);
        IResult Update(PlaceTranslation PlaceTranslation);
        IResult Delete(int Id);
    }
}
