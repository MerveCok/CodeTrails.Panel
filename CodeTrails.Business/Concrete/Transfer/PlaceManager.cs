using CodeTrails.Business.Abstract;
using CodeTrails.Core.Utilities.Results;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using CodeTrails.Entities.TransferEntities;
using System.Web.Mvc;

namespace CodeTrails.Business.Concrete
{
    public class PlaceManager : IPlacesService
    {
        IPlaceDal _placeDal;
        public PlaceManager(IPlaceDal placeDal)
        {
            _placeDal = placeDal;
        }

        public IResult Delete(int Id)
        {
            try
            {
                var place = _placeDal.Find(Id);
                if (place == null)
                    return new ErrorResult("Silinecek kayıt bulunamadı!");

                _placeDal.Delete(Id);
                return new SuccessResult("Silme işlemi başarılı.");
            }
            catch (Exception ex)
            {
                return new ErrorResult($"Hata oluştu: {ex.Message}");
            }
        }

        public IDataResult<Place> Find(int Id)
        {
            var place = _placeDal.Find(Id);
            if (place == null)
                return new ErrorDataResult<Place>("Kayıt bulunamadı!");

            return new SuccessDataResult<Place>(place);
        }

        public IDataResult<List<PlacesModel>> GetAll(List<Language> languages)
        {
            var places = _placeDal.GetAll(languages);
            if (places == null || !places.Any())
                return new ErrorDataResult<List<PlacesModel>>("Kayıt bulunamadı!");

            return new SuccessDataResult<List<PlacesModel>>(places);
        }
        public IDataResult<List<PlaceTranslation>> GetAllPlaceTranslation()
        {
            var places = _placeDal.GetAllPlaceTranslation();
            if (places == null || !places.Any())
                return new ErrorDataResult<List<PlaceTranslation>>("Kayıt bulunamadı!");

            return new SuccessDataResult<List<PlaceTranslation>>(places);
        }

        public IDataResult<List<SelectListItem>> GetPlaceSelectList(int langId)
        {
            var places = _placeDal.GetAll(langId);
            if (places == null || !places.Any())
                return new ErrorDataResult<List<SelectListItem>>("Seçenekler bulunamadı!");

            return new SuccessDataResult<List<SelectListItem>>(places);
        }

        public IDataResult<PlaceTranslation> GetTranslation(int Id, int LangId)
        {
            var translation = _placeDal.GetTranslation(Id, LangId);
            if (translation == null)
                return new ErrorDataResult<PlaceTranslation>("Çeviri bulunamadı!");

            return new SuccessDataResult<PlaceTranslation>(translation);
        }

        public IResult Update(PlaceTranslation placeTranslation)
        {
            try
            {
                if (placeTranslation == null)
                    return new ErrorResult("Güncellenecek veri boş!");

                _placeDal.Update(placeTranslation);
                return new SuccessResult("Güncelleme başarılı.");
            }
            catch (Exception ex)
            {
                return new ErrorResult($"Güncelleme hatası: {ex.Message}");
            }
        }

    }
}
