using CodeTrails.Core.Utilities.Results;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using CodeTrails.Entities.TransferEntities;
using System.Web.Mvc;

namespace CodeTrails.Business.Abstract
{
    public interface ITransferRoutesService
    {
        IResult Add(TransferRoute transferRoute);
        IResult AddRouteWithReturnRoute(TransferRoute transferRoute);
        IResult Update(TransferRoute transferRoute);
        IResult UpdateRouteWithReturnRoute(TransferRoute transferRoute);
        IResult Delete(TransferRoute transferRoute);
        IResult DeleteRoute(TransferRoute transferRoute);
        IDataResult<List<TransferRoute>> GetAll();
        IDataResult<TransferRoute> GetById(int id);
        IDataResult<List<SelectListItem>> GetPlacesSelectList(int languageId);
    }
}