using CodeTrails.Core.Utilities.Results;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using CodeTrails.Entities.TransferEntities;
using System.Web.Mvc;
using CodeTrails.Entities.ReservationEntities;

namespace CodeTrails.Business.Abstract
{
    public interface ITransferWorkTypesService
    {
        IResult Add(TransferWorkType transferWorkType);
        IResult Update(TransferWorkType transferWorkType);
        IResult Delete(TransferWorkType transferWorkType);
        IDataResult<List<TransferWorkType>> GetAll();
        IDataResult<TransferWorkType> GetById(int id);
    }
}