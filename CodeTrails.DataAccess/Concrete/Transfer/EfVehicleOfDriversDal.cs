using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities;
using CodeTrails.Entities.TransferEntities;
using CodeTrails.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using CodeTrails.Entities.Models;
using System.Web.Mvc;
using Core.DataAccess.EntityFramework;
using CodeTrails.DataAccess.Abstract.Transfer;

namespace CodeTrails.DataAccess.Concrete
{
    public class EfVehicleOfDriversDal : EfEntityRepositoryBase<VehicleOfDrivers, MerAppDbContext>, IVehicleOfDriversDal
    {
        private readonly MerAppDbContext _context;
        public EfVehicleOfDriversDal(MerAppDbContext context) : base(context)
        {
            _context = context;
        }

        public IQueryable<DriversType> GetTypes(int languageId)
        {
            return _context.DriversType.Where(k=>k.LanguageId==languageId);
        }
    }
}

