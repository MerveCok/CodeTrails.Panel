using CodeTrails.Business.Abstract.Transfer;
using CodeTrails.Core.Utilities.Results;
using CodeTrails.DataAccess.Abstract.Transfer;
using CodeTrails.DataAccess.Concrete;
using CodeTrails.DataAccess.Concrete.Transfer;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using CodeTrails.Entities.TransferEntities;
using System.Collections.Generic;
using System.Web.Mvc;

namespace CodeTrails.Business.Concrete.Transfer
{
    public class TransferRouteManager : ITransferRouteService
    {
        ITransferRouteDal _transferRouteDal;
        public TransferRouteManager(ITransferRouteDal transferRouteDal)
        {
            _transferRouteDal = transferRouteDal;
        }

        public IDataResult<List<TransferRouteDto>> GetAll(int languageId)
        {
            return new SuccessDataResult<List<TransferRouteDto>>(_transferRouteDal.GetAll(languageId));
        }
        public IDataResult<List<TransferRoute>> GetAllRoute()
        {
            return new SuccessDataResult<List<TransferRoute>>(_transferRouteDal.GetAllRoute());
        }
        public IDataResult<TransferRoute> Find(int Id)
        {
            return new SuccessDataResult<TransferRoute>(_transferRouteDal.Find(Id));
        }
        public IDataResult<bool> Delete(int id)
        {
            return new SuccessDataResult<bool>(_transferRouteDal.Delete(id));
        }
        public IResult Create(TransferRoute transfer, bool createReturnRoute = false)
        {
            _transferRouteDal.Create(transfer, createReturnRoute);
            return new SuccessResult();
        }
        public IResult Update(TransferRoute transfer)
        {
            _transferRouteDal.Update(transfer);
            return new SuccessResult();
        }
    }
}
