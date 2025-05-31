using CodeTrails.Core.Languages;
using CodeTrails.DataAccess.Abstract.Transfer;
using CodeTrails.Entities;
using CodeTrails.Entities.Enums;
using CodeTrails.Entities.TransferEntities;
using Core.DataAccess.EntityFramework;
using Microsoft.EntityFrameworkCore;
using System.Web.Mvc;

namespace CodeTrails.DataAccess.Concrete.Transfer
{
    public class EfTransferPriceDal :  ITransferPriceDal
    {
        private readonly MerAppDbContext _context;

        public EfTransferPriceDal(MerAppDbContext context)
        {
            _context = context;
        }

        public IQueryable<TransferPrice> GetAll()
        {
            return _context.TransferPrices.AsQueryable();
        }
        public void SavePrice(int transferPriceListId, int transferRouteId, int vehicleId, decimal price)
        {
            var item = _context.TransferPrices.FirstOrDefault(x => x.TransferPriceListId == transferPriceListId && x.TransferRouteId == transferRouteId && x.VehicleId == vehicleId);
            if (item != null)
            {
                if (price > 0)
                {
                    UpdatePrice(price, item);
                }
                else
                {
                    DeletePrice(item);
                }
            }
            else
            {
                if (price > 0)
                {
                    InsertPrice(transferPriceListId, transferRouteId, vehicleId, price);
                }
            }
        }
        private void InsertPrice(int transferPriceListId, int transferRouteId, int vehicleId, decimal price)
        {
            var item = new TransferPrice()
            {
                TransferPriceListId = transferPriceListId,
                TransferRouteId = transferRouteId,
                VehicleId = vehicleId,
                Price = price
            };
            _context.Entry(item).State = EntityState.Added;
            _context.SaveChanges();
        }

        private void UpdatePrice(decimal price, TransferPrice item)
        {
            item.Price = price;
            _context.TransferPrices.Attach(item);
            _context.Entry(item).State = EntityState.Modified;
            _context.SaveChanges();
        }

        private void DeletePrice(TransferPrice item)
        {
            _context.Entry(item).State = EntityState.Deleted;
            _context.SaveChanges();
        }
    }
}
