using Azure.Core;
using CodeTrails.Core.Languages;
using CodeTrails.DataAccess.Abstract.Transfer;
using CodeTrails.Entities;
using CodeTrails.Entities.Enums;
using CodeTrails.Entities.Models;
using CodeTrails.Entities.TransferEntities;
using Core.DataAccess.EntityFramework;
using Microsoft.EntityFrameworkCore;
using System.Web.Mvc;

namespace CodeTrails.DataAccess.Concrete.Transfer
{
    public class EfTransferRouteDal : ITransferRouteDal
    {
        private readonly MerAppDbContext _context;

        public EfTransferRouteDal(MerAppDbContext context)
        {
            _context = context;
        }

        public List<TransferRouteDto> GetAll(int languageId)
        {
            return (from x in _context.TransferRoutes
                    join y in _context.PlaceTranslations.Where(x => x.LanguageId == languageId) on x.FromPlaceId equals y
                        .PlaceId
                    join z in _context.PlaceTranslations.Where(x => x.LanguageId == languageId) on x.ToPlaceId equals z
                        .PlaceId
                    select new TransferRouteDto
                    {
                        TransferRouteId = x.TransferRouteId,
                        FromPlaceName = y.Name,
                        ToPlaceName = z.Name
                    }).ToList();
        }
        public List<TransferRoute> GetAllRoute()
        {
            return _context.TransferRoutes
                .Include(x => x.FromPlace.PlaceTranslations)
                .Include(x => x.ToPlace.PlaceTranslations)
                   .ToList();
        }
        public void Create(TransferRoute transfer, bool createReturnRoute = false)
        {
            transfer.DurationDay ??= 0;
            transfer.DurationHour ??= 0;
            transfer.DurationMinute ??= 0;

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                if (!IsRouteExist(transfer))
                {
                    _context.TransferRoutes.Add(transfer);
                    _context.SaveChanges();

                    if (createReturnRoute)
                    {
                        var returnTransfer = CreateReturnRouteFrom(transfer);

                        if (!IsRouteExist(returnTransfer))
                        {
                            _context.TransferRoutes.Add(returnTransfer);
                            _context.SaveChanges();

                            // Karşılıklı referansları güncelle
                            transfer.MainRouteId = returnTransfer.TransferRouteId;
                            transfer.IsSyncronizedWithReturnRoute = true;
                            _context.Entry(transfer).State = EntityState.Modified;
                            _context.SaveChanges();
                        }
                    }
                }
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        private TransferRoute CreateReturnRouteFrom(TransferRoute original)
        {
            return new TransferRoute
            {
                FromPlaceId = original.ToPlaceId,
                ToPlaceId = original.FromPlaceId,
                DistanceInKm = original.DistanceInKm,
                DurationDay = original.DurationDay,
                DurationHour = original.DurationHour,
                DurationMinute = original.DurationMinute,
                IsSyncronizedWithReturnRoute = true,
                MainRouteId = original.TransferRouteId,
                IsPopular = original.IsPopular,
                OrderId = original.OrderId
            };
        }

        private bool IsRouteExist(TransferRoute transferRoute)
        {
            return _context.TransferRoutes.Any(t =>
                t.FromPlaceId == transferRoute.FromPlaceId &&
                t.ToPlaceId == transferRoute.ToPlaceId);
        }

        public TransferRoute Find(int Id)
        {
            return _context.TransferRoutes.Find(Id);
        }

        public void Update(TransferRoute transfer)
        {
            // Ensure duration fields are not null
            transfer.DurationDay = transfer.DurationDay ?? 0;
            transfer.DurationHour = transfer.DurationHour ?? 0;
            transfer.DurationMinute = transfer.DurationMinute ?? 0;

            // Update the current transfer route
            _context.Entry(transfer).State = EntityState.Modified;
            _context.SaveChanges();

            // If route is no longer synchronized but has a main route, break the link (convert double to single direction)
            if (!transfer.IsSyncronizedWithReturnRoute && transfer.MainRouteId.HasValue)
            {
                var mainRoute = _context.TransferRoutes.Find(transfer.MainRouteId);
                if (mainRoute != null)
                {
                    mainRoute.MainRouteId = null;
                    mainRoute.IsSyncronizedWithReturnRoute = false;
                    _context.Entry(mainRoute).State = EntityState.Modified;
                }
                transfer.MainRouteId = null;
                _context.Entry(transfer).State = EntityState.Modified;
                _context.SaveChanges();
            }
            // If route is now synchronized but has no main route, create or update the return route (convert single to double direction)
            else if (transfer.IsSyncronizedWithReturnRoute && !transfer.MainRouteId.HasValue)
            {
                var returnRoute = _context.TransferRoutes
                    .FirstOrDefault(t => t.FromPlaceId == transfer.ToPlaceId && t.ToPlaceId == transfer.FromPlaceId);

                if (returnRoute == null)
                {
                    // Create new return route
                    var newReturnRoute = new TransferRoute
                    {
                        FromPlaceId = transfer.ToPlaceId,
                        ToPlaceId = transfer.FromPlaceId,
                        DistanceInKm = transfer.DistanceInKm,
                        DurationDay = transfer.DurationDay,
                        DurationHour = transfer.DurationHour,
                        DurationMinute = transfer.DurationMinute,
                        MainRouteId = transfer.TransferRouteId,
                        IsSyncronizedWithReturnRoute = true,
                        ReturnRouteId = transfer.ReturnRouteId,
                        IsPopular = transfer.IsPopular,
                        OrderId = transfer.OrderId
                    };
                    _context.TransferRoutes.Add(newReturnRoute);
                    _context.SaveChanges();

                    transfer.MainRouteId = newReturnRoute.TransferRouteId;
                    _context.Entry(transfer).State = EntityState.Modified;
                }
                else
                {
                    // Update existing return route
                    returnRoute.DistanceInKm = transfer.DistanceInKm;
                    returnRoute.DurationDay = transfer.DurationDay;
                    returnRoute.DurationHour = transfer.DurationHour;
                    returnRoute.DurationMinute = transfer.DurationMinute;
                    returnRoute.FromPlaceId = transfer.ToPlaceId;
                    returnRoute.ToPlaceId = transfer.FromPlaceId;
                    returnRoute.IsSyncronizedWithReturnRoute = true;
                    returnRoute.MainRouteId = transfer.TransferRouteId;
                    returnRoute.ReturnRouteId = transfer.ReturnRouteId;
                    returnRoute.IsPopular = transfer.IsPopular;
                    returnRoute.OrderId = transfer.OrderId;

                    transfer.MainRouteId = returnRoute.TransferRouteId;

                    _context.Entry(returnRoute).State = EntityState.Modified;
                    _context.Entry(transfer).State = EntityState.Modified;
                }
                _context.SaveChanges();
            }
            // If still synchronized and has a main route, update the return route as well
            else if (transfer.IsSyncronizedWithReturnRoute && transfer.MainRouteId.HasValue)
            {
                var mainRoute = _context.TransferRoutes.Find(transfer.MainRouteId);
                if (mainRoute != null)
                {
                    mainRoute.DistanceInKm = transfer.DistanceInKm;
                    mainRoute.DurationDay = transfer.DurationDay;
                    mainRoute.DurationHour = transfer.DurationHour;
                    mainRoute.DurationMinute = transfer.DurationMinute;
                    mainRoute.FromPlaceId = transfer.ToPlaceId;
                    mainRoute.ToPlaceId = transfer.FromPlaceId;
                    mainRoute.IsSyncronizedWithReturnRoute = true;
                    mainRoute.MainRouteId = transfer.TransferRouteId;
                    mainRoute.ReturnRouteId = transfer.ReturnRouteId;
                    mainRoute.IsPopular = transfer.IsPopular;
                    mainRoute.OrderId = transfer.OrderId;

                    _context.Entry(mainRoute).State = EntityState.Modified;
                    _context.SaveChanges();
                }
            }
        }

        public bool Delete(int id)
        {
            try
            {
                var transfer = _context.TransferRoutes.Find(id);
                if (transfer == null)
                    return false;

                // Remove related transfer prices
                var transferPrices = _context.TransferPrices.Where(x => x.TransferRouteId == id).ToList();
                if (transferPrices.Any())
                    _context.TransferPrices.RemoveRange(transferPrices);

                // If this route has a synchronized return route, break the link
                if (transfer.MainRouteId.HasValue)
                {
                    var returnTransfer = _context.TransferRoutes.Find(transfer.MainRouteId.Value);
                    if (returnTransfer != null)
                    {
                        returnTransfer.MainRouteId = null;
                        returnTransfer.IsSyncronizedWithReturnRoute = false;
                        _context.Entry(returnTransfer).State = EntityState.Modified;
                    }
                }

                _context.TransferRoutes.Remove(transfer);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
