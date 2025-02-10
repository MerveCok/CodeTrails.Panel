using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities;
using CodeTrails.Entities.TransferEntities;
using CodeTrails.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using CodeTrails.Entities.Models;
using System.Web.Mvc;
using Core.DataAccess.EntityFramework;
using CodeTrails.DataAccess.Abstract.Transfer;
using CodeTrails.Entities.ReservationEntities;

namespace CodeTrails.DataAccess.Concrete;

public class EfTransferWorkTypesDal : EfEntityRepositoryBase<TransferWorkType, MerAppDbContext>, ITransferWorkTypesDal
{
    private readonly MerAppDbContext _context;
    public EfTransferWorkTypesDal(MerAppDbContext context) : base(context)
    {
        _context = context;
    }

}

