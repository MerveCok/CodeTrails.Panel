using CodeTrails.Entities.Models;
using CodeTrails.Entities;
using System.Collections.Generic;
using CodeTrails.Core.Utilities.Results;
using System.Web.Mvc;
using CodeTrails.Entities.TransferEntities;

namespace CodeTrails.Business.Abstract.Transfer
{
    public interface ITransferRouteService
    {
        IDataResult<List<TransferRouteDto>> GetAll(int languageId);
        IDataResult<List<TransferRoute>> GetAllRoute();
        IDataResult<TransferRoute> Find(int Id);
        IDataResult<bool> Delete(int id);
        IResult Create(TransferRoute transfer, bool createReturnRoute = false);
        IResult Update(TransferRoute transfer);

    }
}
