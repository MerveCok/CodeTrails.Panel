using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities;
using CodeTrails.Entities.TransferEntities;
using CodeTrails.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using CodeTrails.Entities.Models;
using System.Web.Mvc;
using Core.DataAccess.EntityFramework;
using CodeTrails.DataAccess.Abstract.Transfer;

namespace CodeTrails.DataAccess.Concrete;

public class EfVehicleOfPlatesDal : EfEntityRepositoryBase<VehiclesOfPlates, MerAppDbContext>, IVehicleOfPlatesDal
{
    private readonly MerAppDbContext _context;
    public EfVehicleOfPlatesDal(MerAppDbContext context) : base(context)
    {
        _context = context;
    }

    public List<SelectListItem> GetDriverTypes() =>
        _context.Vehicles.Include(v => v.VehicleTranslations)?.ToList().Select(x => new SelectListItem()
        {
            Text = x.VehicleTranslations.Select(n => n.Name).FirstOrDefault(),
            Value = x.VehicleId.ToString()
        }).ToList();
}

