using CodeTrails.Entities.Models;
using CodeTrails.Entities;
using System.Collections.Generic;
using CodeTrails.Core.Utilities.Results;
using System.Web.Mvc;
using CodeTrails.Entities.TransferEntities;

namespace CodeTrails.Business.Abstract.Transfer
{
    public interface ITransferPriceService
    {
        IDataResult<IQueryable<TransferPrice>> GetAll();
        IResult SavePrice(int transferPriceListId, int transferRouteId, int vehicleId, decimal price);
    }
}
