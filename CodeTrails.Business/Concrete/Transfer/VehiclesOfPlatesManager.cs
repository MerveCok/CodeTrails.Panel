using CodeTrails.Business.Abstract;
using CodeTrails.Core.Utilities.Results;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.DataAccess.Abstract.Transfer;
using CodeTrails.DataAccess.Concrete;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using CodeTrails.Entities.TransferEntities;
using System.Web.Mvc;

namespace CodeTrails.Business.Concrete
{
    public class VehiclesOfPlatesManager : IVehiclesOfPlatesService
    {
        IVehicleOfPlatesDal _vehiclesOfPlatesDal;
        public VehiclesOfPlatesManager(IVehicleOfPlatesDal vehiclesOfPlatesDal)
        {
            _vehiclesOfPlatesDal = vehiclesOfPlatesDal;
        }

        public IResult Add(VehiclesOfPlates vehiclesOfPlates)
        {
            _vehiclesOfPlatesDal.Add(vehiclesOfPlates);
            return new SuccessResult();
        }

        public IResult Delete(VehiclesOfPlates vehiclesOfPlates)
        {
            _vehiclesOfPlatesDal.Delete(vehiclesOfPlates);
            return new SuccessResult();
        }

        public IDataResult<List<VehiclesOfPlates>> GetAll()
        {
            return new SuccessDataResult<List<VehiclesOfPlates>>(_vehiclesOfPlatesDal.GetAll());
        }

        public IDataResult<VehiclesOfPlates> GetById(int id)
        {
            var vehiclesOfPlates = _vehiclesOfPlatesDal.Get(u => u.LisancePlateId == id);
            if (vehiclesOfPlates is null)
            {
                return new ErrorDataResult<VehiclesOfPlates>();
            }
            return new SuccessDataResult<VehiclesOfPlates>(_vehiclesOfPlatesDal.Get(u => u.LisancePlateId == id));
        }

        public IDataResult<List<SelectListItem>> GetVehicles() =>
            new SuccessDataResult<List<SelectListItem>>(
                _vehiclesOfPlatesDal.GetDriverTypes());

        public IResult Update(VehiclesOfPlates vehiclesOfPlates)
        {
            _vehiclesOfPlatesDal.Update(vehiclesOfPlates);
            return new SuccessResult();
        }
    }
}
