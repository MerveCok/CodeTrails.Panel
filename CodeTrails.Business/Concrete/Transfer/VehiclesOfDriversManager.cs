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
    public class VehicleOfDriversManager : IVehiclesOfDriversService
    {
        IVehicleOfDriversDal _vehiclesOfDriversDal;
        public VehicleOfDriversManager(IVehicleOfDriversDal vehiclesOfDriversDal)
        {
            _vehiclesOfDriversDal = vehiclesOfDriversDal;
        }

        public IResult Add(VehicleOfDrivers vehiclesOfDrivers)
        {
            _vehiclesOfDriversDal.Add(vehiclesOfDrivers);
            return new SuccessResult();
        }

        public IResult Delete(VehicleOfDrivers vehiclesOfDrivers)
        {
            _vehiclesOfDriversDal.Delete(vehiclesOfDrivers);
            return new SuccessResult();
        }

        public IDataResult<List<VehicleOfDrivers>> GetAll()
        {
            return new SuccessDataResult<List<VehicleOfDrivers>>(_vehiclesOfDriversDal.GetAll());
        }

        public IDataResult<VehicleOfDrivers> GetById(int id)
        {
            return new SuccessDataResult<VehicleOfDrivers>(_vehiclesOfDriversDal.Get(u => u.DriverId == id));
        }

        public IDataResult<IQueryable<DriversType>> GetTypes(int languageId)
        {
            return new SuccessDataResult<IQueryable<DriversType>>(_vehiclesOfDriversDal.GetTypes(languageId));
        }

        public IResult Update(VehicleOfDrivers vehiclesOfDrivers)
        {
            _vehiclesOfDriversDal.Update(vehiclesOfDrivers);
            return new SuccessResult();
        }
    }
}
