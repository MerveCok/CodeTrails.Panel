using CodeTrails.Business.Abstract.Transfer;
using CodeTrails.Core.Utilities.Results;
using CodeTrails.DataAccess.Abstract.Transfer;
using CodeTrails.DataAccess.Concrete;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using CodeTrails.Entities.TransferEntities;
using System.Collections.Generic;
using System.Web.Mvc;

namespace CodeTrails.Business.Concrete.Transfer
{
    public class TransferPriceManager : ITransferPriceService
    {
        ITransferPriceDal _transferPriceDal;
        public TransferPriceManager(ITransferPriceDal transferPriceDal)
        {
            _transferPriceDal = transferPriceDal;
        }


        public IDataResult<IQueryable<TransferPrice>> GetAll()
        {
            return new SuccessDataResult<IQueryable<TransferPrice>>(_transferPriceDal.GetAll());
        }

        public IResult SavePrice(int transferPriceListId, int transferRouteId, int vehicleId, decimal price)
        {
          
            _transferPriceDal.SavePrice(transferPriceListId, transferRouteId,vehicleId,price);
            return new SuccessResult();
        }

    }
}
