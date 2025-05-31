using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using CodeTrails.Entities.TransferEntities;
using Core.DataAccess;
using System.Collections.Generic;
using System.Web.Mvc;

namespace CodeTrails.DataAccess.Abstract.Transfer
{
    public interface ITransferPriceDal 
    {
        IQueryable<TransferPrice> GetAll();
        void SavePrice(int transferPriceListId, int transferRouteId, int vehicleId, decimal price);
    }
}
