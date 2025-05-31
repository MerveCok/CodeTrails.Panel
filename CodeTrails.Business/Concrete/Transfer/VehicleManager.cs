using CodeTrails.Business.Abstract;
using CodeTrails.Core.Utilities.Results;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using CodeTrails.Entities.TransferEntities;
using System.Web.Mvc;

namespace CodeTrails.Business.Concrete
{
    public class VehicleManager : IVehicleService
    {
        IVehicleDal _vehicleDal;
        public VehicleManager(IVehicleDal vehicleDal)
        {
            _vehicleDal = vehicleDal;
        }

        public IResult Delete(int Id)
        {
            try
            {
                var vehicle = _vehicleDal.Find(Id);
                if (vehicle == null)
                    return new ErrorResult("Silinecek kayıt bulunamadı!");

                _vehicleDal.Delete(Id);
                return new SuccessResult("Silme işlemi başarılı.");
            }
            catch (Exception ex)
            {
                return new ErrorResult($"Hata oluştu: {ex.Message}");
            }
        }

        public IDataResult<Vehicle> Find(int Id)
        {
            var vehicle = _vehicleDal.Find(Id);
            if (vehicle == null)
                return new ErrorDataResult<Vehicle>("Kayıt bulunamadı!");

            return new SuccessDataResult<Vehicle>(vehicle);
        }

        public IDataResult<List<VehicleModel>> GetAll(List<Language> languages)
        {
            var vehicles = _vehicleDal.GetAll(languages);
            if (vehicles == null || !vehicles.Any())
                return new ErrorDataResult<List<VehicleModel>>("Kayıt bulunamadı!");

            return new SuccessDataResult<List<VehicleModel>>(vehicles);
        }
        public IDataResult<List<Vehicle>> GetAllVehicle()
        {
            var vehicles = _vehicleDal.GetAllVehicle();
            if (vehicles == null || !vehicles.Any())
                return new ErrorDataResult<List<Vehicle>>("Kayıt bulunamadı!");

            return new SuccessDataResult<List<Vehicle>>(vehicles);
        }

        public IDataResult<List<SelectListItem>> GetVehicleSelectList(int langId)
        {
            var vehicles = _vehicleDal.GetAll(langId);
            if (vehicles == null || !vehicles.Any())
                return new ErrorDataResult<List<SelectListItem>>("Seçenekler bulunamadı!");

            return new SuccessDataResult<List<SelectListItem>>(vehicles);
        }

        public IDataResult<VehicleTranslation> GetTranslation(int Id, int LangId)
        {
            var translation = _vehicleDal.GetTranslation(Id, LangId);
            if (translation == null)
                return new ErrorDataResult<VehicleTranslation>("Çeviri bulunamadı!");

            return new SuccessDataResult<VehicleTranslation>(translation);
        }

        public IResult Update(VehicleTranslation vehicleTranslation)
        {
            try
            {
                if (vehicleTranslation == null)
                    return new ErrorResult("Güncellenecek veri boş!");

                _vehicleDal.Update(vehicleTranslation);
                return new SuccessResult("Güncelleme başarılı.");
            }
            catch (Exception ex)
            {
                return new ErrorResult($"Güncelleme hatası: {ex.Message}");
            }
        }

    }
}
