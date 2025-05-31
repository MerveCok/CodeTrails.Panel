using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using CodeTrails.Entities.TransferEntities;
using Core.DataAccess;
using System.Collections.Generic;
using System.Web.Mvc;

namespace CodeTrails.DataAccess.Abstract.Transfer
{
    public interface ITransferRouteDal
    {
        List<TransferRouteDto> GetAll(int languageId);
        void Create(TransferRoute transfer, bool createReturnRoute = false);
        TransferRoute Find(int Id);
        void Update(TransferRoute transfer);
        bool Delete(int id);
        List<TransferRoute> GetAllRoute();
    }
}
