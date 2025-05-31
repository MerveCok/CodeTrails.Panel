using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities;
using CodeTrails.Entities.TransferEntities;
using CodeTrails.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using CodeTrails.Entities.Models;
using System.Web.Mvc;
using Core.DataAccess.EntityFramework;
using CodeTrails.DataAccess.Abstract.Transfer;
using Azure.Core;

namespace CodeTrails.DataAccess.Concrete;

public class EfTransferRoutesDal : EfEntityRepositoryBase<TransferRoute, MerAppDbContext>, ITransferRoutesDal
{
    private readonly MerAppDbContext _context;
    public EfTransferRoutesDal(MerAppDbContext context) : base(context)
    {
        _context = context;
    }
    private bool IsRouteExist(TransferRoute transferRoute)
    {
        return _context.TransferRoutes.Any(t => t.FromPlaceId == transferRoute.FromPlaceId && t.ToPlaceId == transferRoute.ToPlaceId);
    }
    public void AddRouteWithReturnRoute(TransferRoute transferRoute)
    {
        if (transferRoute.DurationDay.HasValue || transferRoute.DurationHour.HasValue || transferRoute.DurationMinute.HasValue)
        {
            transferRoute.DurationDay = transferRoute.DurationDay ?? 0;
            transferRoute.DurationHour = transferRoute.DurationHour ?? 0;
            transferRoute.DurationMinute = transferRoute.DurationMinute ?? 0;
        }
        if (IsRouteExist(transferRoute)) return;

        _context.TransferRoutes.Add(transferRoute);
        _context.SaveChanges();
        if (!transferRoute.IsSyncronizedWithReturnRoute) return;

        var returnTransfer = new TransferRoute()
        {
            FromPlaceId = transferRoute.ToPlaceId,
            ToPlaceId = transferRoute.FromPlaceId,
            DistanceInKm = transferRoute.DistanceInKm,
            DurationDay = transferRoute.DurationDay,
            DurationHour = transferRoute.DurationHour,
            DurationMinute = transferRoute.DurationMinute,
            IsSyncronizedWithReturnRoute = true,
            MainRouteId = transferRoute.TransferRouteId,
            IsPopular = transferRoute.IsPopular,
            OrderId = transferRoute.OrderId
        };
        if (IsRouteExist(returnTransfer)) return;

        _context.TransferRoutes.Add(returnTransfer);
        _context.SaveChanges();
        transferRoute.MainRouteId = returnTransfer.TransferRouteId;
        transferRoute.IsSyncronizedWithReturnRoute = true;
        _context.Entry(transferRoute).State = EntityState.Modified;
        _context.SaveChanges();



    }
    public void UpdateRouteWithReturnRoute(TransferRoute transferRoute)
    {
        if (transferRoute.DurationDay.HasValue || transferRoute.DurationHour.HasValue || transferRoute.DurationMinute.HasValue)
        {
            transferRoute.DurationDay = transferRoute.DurationDay ?? 0;
            transferRoute.DurationHour = transferRoute.DurationHour ?? 0;
            transferRoute.DurationMinute = transferRoute.DurationMinute ?? 0;
        }
        _context.Entry(transferRoute).State = EntityState.Modified;
        _context.SaveChanges();
        switch (transferRoute)
        {
            // Edit işleminde çift yönden tek yöne çekme
            case { IsSyncronizedWithReturnRoute: false, MainRouteId: not null }:
                {
                    var mainRoute = _context.TransferRoutes.Find(transferRoute.MainRouteId);
                    mainRoute.MainRouteId = null;
                    mainRoute.IsSyncronizedWithReturnRoute = transferRoute.IsSyncronizedWithReturnRoute;
                    _context.Entry(mainRoute).State = EntityState.Modified;
                    transferRoute.MainRouteId = null;
                    _context.Entry(transferRoute).State = EntityState.Modified;
                    _context.SaveChanges();
                    break;
                }
            // Edit işleminde tek yönden çift yöne çekme
            case { IsSyncronizedWithReturnRoute: true, MainRouteId: null }:
                {
                    var returnRoute = _context.TransferRoutes.FirstOrDefault(t => t.FromPlaceId == transferRoute.ToPlaceId && t.ToPlaceId == transferRoute.FromPlaceId);
                    if (returnRoute == null)
                    {
                        var result = new TransferRoute()
                        {
                            FromPlaceId = transferRoute.ToPlaceId,
                            ToPlaceId = transferRoute.FromPlaceId,
                            DistanceInKm = transferRoute.DistanceInKm,
                            DurationDay = transferRoute.DurationDay,
                            DurationHour = transferRoute.DurationHour,
                            DurationMinute = transferRoute.DurationMinute,
                            MainRouteId = transferRoute.TransferRouteId,
                            IsSyncronizedWithReturnRoute = transferRoute.IsSyncronizedWithReturnRoute,
                            ReturnRouteId = transferRoute.ReturnRouteId,
                            IsPopular = transferRoute.IsPopular,
                            OrderId = transferRoute.OrderId
                        };
                        _context.TransferRoutes.Add(result);
                        _context.SaveChanges();
                        transferRoute.MainRouteId = result.TransferRouteId;
                    }
                    else
                    {
                        returnRoute.DistanceInKm = transferRoute.DistanceInKm;
                        returnRoute.DurationDay = transferRoute.DurationDay;
                        returnRoute.DurationHour = transferRoute.DurationHour;
                        returnRoute.DurationMinute = transferRoute.DurationMinute;
                        returnRoute.FromPlaceId = transferRoute.ToPlaceId;
                        returnRoute.IsSyncronizedWithReturnRoute = transferRoute.IsSyncronizedWithReturnRoute;
                        returnRoute.MainRouteId = transferRoute.TransferRouteId;
                        returnRoute.ReturnRouteId = transferRoute.ReturnRouteId;
                        returnRoute.ToPlaceId = transferRoute.FromPlaceId;
                        transferRoute.MainRouteId = returnRoute.TransferRouteId;
                        transferRoute.IsPopular = returnRoute.IsPopular;
                        transferRoute.OrderId = returnRoute.OrderId;
                        _context.Entry(returnRoute).State = EntityState.Modified;
                    }
                    _context.Entry(transferRoute).State = EntityState.Modified;
                    _context.SaveChanges();
                    break;
                }
            default:
                {
                    if (transferRoute.MainRouteId.HasValue)
                    {
                        var mainRoute = _context.TransferRoutes.Find(transferRoute.MainRouteId);
                        mainRoute.DistanceInKm = transferRoute.DistanceInKm;
                        mainRoute.DurationDay = transferRoute.DurationDay;
                        mainRoute.DurationHour = transferRoute.DurationHour;
                        mainRoute.DurationMinute = transferRoute.DurationMinute;
                        mainRoute.FromPlaceId = transferRoute.ToPlaceId;
                        mainRoute.IsSyncronizedWithReturnRoute = transferRoute.IsSyncronizedWithReturnRoute;
                        mainRoute.MainRouteId = transferRoute.TransferRouteId;
                        mainRoute.ReturnRouteId = transferRoute.ReturnRouteId;
                        mainRoute.ToPlaceId = transferRoute.FromPlaceId;
                        _context.Entry(mainRoute).State = EntityState.Modified;
                        _context.SaveChanges();
                    }

                    break;
                }
        }
    }
    public void DeleteRoute(TransferRoute transferRoute)
    {
        var transferPrices = _context.TransferPrices.Where(x => x.TransferRouteId == transferRoute.TransferRouteId).ToList();
        _context.TransferRoutes.Remove(transferRoute);
        _context.TransferPrices.RemoveRange(transferPrices);
        if (transferRoute.MainRouteId.HasValue)
        {
            var returnTransfer = _context.TransferRoutes.Find(transferRoute.MainRouteId);
            returnTransfer.MainRouteId = null;
            returnTransfer.IsSyncronizedWithReturnRoute = false;
            _context.Entry(returnTransfer).State = EntityState.Modified;
        }
        _context.SaveChanges();
    }

    public List<SelectListItem> PlaceSelectListItems(int languageId) =>
        _context.Places
            .Where(k => k.IsActive && k.PlaceTranslations.Any(pt=> !string.IsNullOrEmpty(pt.Name)))
            .Select(x => new SelectListItem()
            {
                Text = x.PlaceTranslations
                    .Where(pt => !string.IsNullOrEmpty(pt.Name))
                    .Select(pt => pt.Name)
                    .FirstOrDefault(),
                Value = x.PlaceId.ToString()
            })
            .ToList();
}

