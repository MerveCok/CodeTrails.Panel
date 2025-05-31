using CodeTrails.Business.Abstract;
using CodeTrails.Core.Utilities.Results;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.DataAccess.Abstract.Transfer;
using CodeTrails.DataAccess.Concrete;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using CodeTrails.Entities.TransferEntities;
using System.Web.Mvc;
using CodeTrails.Entities.ReservationEntities;

namespace CodeTrails.Business.Concrete
{
    public class TransferWorkTypesManager : ITransferWorkTypesService
    {
        ITransferWorkTypesDal _transferWorkTypesDal;
        public TransferWorkTypesManager(ITransferWorkTypesDal transferWorkTypesDal)
        {
            _transferWorkTypesDal = transferWorkTypesDal;
        }

        public IResult Add(TransferWorkType transferWorkTypes)
        {
            _transferWorkTypesDal.Add(transferWorkTypes);
            return new SuccessResult();
        }

        public IResult Delete(TransferWorkType transferWorkTypes)
        {
            _transferWorkTypesDal.Delete(transferWorkTypes);
            return new SuccessResult();
        }

        public IDataResult<List<TransferWorkType>> GetAll()
        {
            return new SuccessDataResult<List<TransferWorkType>>(_transferWorkTypesDal.GetAll());
        }

        public IDataResult<TransferWorkType> GetById(int id)
        {
            var transferWorkTypes = _transferWorkTypesDal.Get(u => u.WorkTypeId == id);
            if (transferWorkTypes is null)
            {
                return new ErrorDataResult<TransferWorkType>();
            }
            return new SuccessDataResult<TransferWorkType>(_transferWorkTypesDal.Get(u => u.WorkTypeId == id));
        }

        public IResult Update(TransferWorkType transferWorkTypes)
        {
            _transferWorkTypesDal.Update(transferWorkTypes);
            return new SuccessResult();
        }
    }
}
