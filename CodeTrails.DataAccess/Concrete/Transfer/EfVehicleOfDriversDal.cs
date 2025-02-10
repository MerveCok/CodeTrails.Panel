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

public class EfVehicleOfDriversDal : EfEntityRepositoryBase<VehicleOfDrivers, MerAppDbContext>, IVehicleOfDriversDal
{
    private readonly MerAppDbContext _context;
    public EfVehicleOfDriversDal(MerAppDbContext context) : base(context)
    {
        _context = context;
    }

    public List<SelectListItem> GetDriverTypes() =>
        _context.DriversType?.ToList().Select(x => new SelectListItem()
        {
            Text = x.TypeName,
            Value = x.TypeId.ToString()
        }).ToList();
}

