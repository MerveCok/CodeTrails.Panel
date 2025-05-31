using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities;
using CodeTrails.Entities.TransferEntities;
using CodeTrails.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using CodeTrails.Entities.Models;
using System.Web.Mvc;

namespace CodeTrails.DataAccess.Concrete
{
    public class EfVehicleDal : IVehicleDal
    {
        private readonly MerAppDbContext _context;
        public EfVehicleDal(MerAppDbContext context)
        {
            _context = context;
        }

        public void Delete(int Id)
        {
            var vehicle = _context.Vehicles.FirstOrDefault(x => x.VehicleId == Id);
            if (vehicle != null /*&& !db.TransferRoutes.Any(x => x.ToVehicleId == id) && !db.vehicleTranslations.Any(x => x.ToVehicleId == id || x.FromVehicleId == id)*/)
			{
                var vehicleTranslations = _context.VehicleTranslations.Where(x => x.VehicleId == vehicle.VehicleId).ToList();
                _context.VehicleTranslations.RemoveRange(vehicleTranslations);
                _context.Vehicles.Remove(vehicle);

                var images = _context.ImageTranslations.Include(x => x.Image)
                    .Where(x => x.Image.ModuleContentId == vehicle.VehicleId && x.Image.ImageKindId == ImageKindType.Vehicle.GetHashCode()).ToList();
                if (images.Count() > 0)
                {
                    foreach (var item in images)
                    {
                        _context.ImageTranslations.Remove(item);
                        _context.Images.Remove(item.Image);
                    }
                    //DeleteFile(imagePaths, ImageKindType.vehicle.GetHashCode());
                }
                _context.SaveChanges();
            }
        }

        public Vehicle Find(int Id)
        {
            return _context.Vehicles.Find(Id);
        }

        public List<VehicleModel> GetAll(List<Language> languages)
        {
            var vehiclesModels = new List<VehicleModel>();
            foreach (var vehicle in _context.Vehicles.OrderBy(x => x.MaxPerson).Include(x => x.VehicleTranslations))
            {
                var a = new Dictionary<int, bool>();
                foreach (var lang in languages)
                {
                    if ((vehicle.VehicleTranslations.Count(p => p.LanguageId == lang.LanguageId)) > 0)
                    {
                        a.Add(lang.LanguageId, true);
                    }
                    else
                    {
                        a.Add(lang.LanguageId, false);
                    }
                }
                var vehicleTranslations = vehicle.VehicleTranslations
                    .Where(f => f.VehicleId == vehicle.VehicleId).FirstOrDefault();
                if (vehicleTranslations != null)
                {
                    vehiclesModels.Add(new VehicleModel()
                    {
                        VehicleId = vehicle.VehicleId,
                        MinPerson = vehicle.MinPerson,
                        MaxPerson = vehicle.MaxPerson,
                        SuitcaseCapacity = vehicle.SuitcaseCapacity,
                        Name = vehicleTranslations.Name,
                        TranslationArr = a,
                    });
                }
            }
            return vehiclesModels;
        }

        public List<SelectListItem> GetAll(int langId)
        {
            var model= _context.VehicleTranslations
                 .Where(x => x.LanguageId == langId)
                 .Select(x => new SelectListItem() { Text = x.Name, Value = x.VehicleId.ToString() })
                 .ToList();
            return model;
        }
        public List<Vehicle> GetVehicle(int langId)
        {
            var model = _context.Vehicles
                 .Include(x => x.VehicleTranslations)
                 .ToList();
            return model;
        }
        public VehicleTranslation GetTranslation(int Id, int LangId)
        {
            var vehicleTranslations = _context.VehicleTranslations
                .Where(p => p.LanguageId == LangId && p.VehicleId == Id)
                .Include(x => x.Vehicle)
                .FirstOrDefault();
            if (vehicleTranslations == null)
            {
                var vehicle = _context.Vehicles.FirstOrDefault(x => x.VehicleId == Id);
                vehicleTranslations = new VehicleTranslation()
                {
                    LanguageId = LangId,
                    VehicleId = Id,
                    Vehicle = vehicle == null ? new Vehicle() : vehicle
                };
            }
            return vehicleTranslations;
        }

        public void Update(VehicleTranslation vehicleTranslation)
        {
            if (vehicleTranslation.VehicleId == 0)
            {
                var newVehicle = new Vehicle();
                _context.Vehicles.Add(newVehicle);
                _context.SaveChanges();

                vehicleTranslation.VehicleId = newVehicle.VehicleId;
            }
            var vehicle= _context.Vehicles
                .Where(p => p.VehicleId == vehicleTranslation.VehicleId)
                .Include(p=>p.VehicleTranslations)
                .FirstOrDefault();
            vehicle.MinPerson= vehicleTranslation.Vehicle.MinPerson;
            vehicle.MaxPerson= vehicleTranslation.Vehicle.MaxPerson;
            vehicle.SuitcaseCapacity= vehicleTranslation.Vehicle.SuitcaseCapacity;
            vehicle.IsActive= vehicleTranslation.Vehicle.IsActive;
            if(vehicle is null)
            {
                return;
            }
            var existingTranslation = vehicle.VehicleTranslations
                .FirstOrDefault(p => p.LanguageId == vehicleTranslation.LanguageId && p.VehicleId == vehicleTranslation.VehicleId);

            if (existingTranslation == null)
            {
                vehicle.VehicleTranslations.Add(vehicleTranslation);
                _context.Entry(vehicle).State = EntityState.Modified;
            }
            else
            {
                _context.Entry(existingTranslation).CurrentValues.SetValues(vehicleTranslation);
               
                _context.Entry(existingTranslation).State = EntityState.Modified;
            }

            _context.SaveChanges();

        }

        public List<Vehicle> GetAllVehicle()
        {
            return _context.Vehicles
                .Include(x => x.VehicleTranslations)
                .ToList();
        }
    }
}

