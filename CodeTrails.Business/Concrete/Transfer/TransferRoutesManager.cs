using CodeTrails.Business.Abstract;
using CodeTrails.Core.Utilities.Results;
using CodeTrails.DataAccess.Abstract.Transfer;
using CodeTrails.Entities.TransferEntities;
using System.Web.Mvc;

namespace CodeTrails.Business.Concrete
{
    public class TransferRoutesManager : ITransferRoutesService
    {
        ITransferRoutesDal _transferRoutesDal;
        public TransferRoutesManager(ITransferRoutesDal transferRoutesDal)
        {
            _transferRoutesDal = transferRoutesDal;
        }

        public IResult Add(TransferRoute transferRoutes)
        {
            _transferRoutesDal.Add(transferRoutes);
            return new SuccessResult();
        }

        public IResult AddRouteWithReturnRoute(TransferRoute transferRoute)
        {
            _transferRoutesDal.AddRouteWithReturnRoute(transferRoute);
            return new SuccessResult();
        }
        public IResult UpdateRouteWithReturnRoute(TransferRoute transferRoute)
        {
            _transferRoutesDal.UpdateRouteWithReturnRoute(transferRoute);
            return new SuccessResult();
        }

        public IResult Delete(TransferRoute transferRoutes)
        {
            _transferRoutesDal.Delete(transferRoutes);
            return new SuccessResult();
        }
        public IResult DeleteRoute(TransferRoute transferRoutes)
        {
            _transferRoutesDal.DeleteRoute(transferRoutes);
            return new SuccessResult();
        }

        public IDataResult<List<TransferRoute>> GetAll()
        {
            return new SuccessDataResult<List<TransferRoute>>(_transferRoutesDal.GetAll());
        }

        public IDataResult<TransferRoute> GetById(int id)
        {
            var transferRoutes = _transferRoutesDal.Get(u => u.TransferRouteId == id);
            if (transferRoutes is null)
            {
                return new ErrorDataResult<TransferRoute>();
            }
            return new SuccessDataResult<TransferRoute>(_transferRoutesDal.Get(u => u.TransferRouteId == id));
        }

        public IDataResult<List<SelectListItem>> GetPlacesSelectList(int languageId) =>
            new SuccessDataResult<List<SelectListItem>>(
                _transferRoutesDal.PlaceSelectListItems(languageId));

        public IResult Update(TransferRoute transferRoutes)
        {
            _transferRoutesDal.Update(transferRoutes);
            return new SuccessResult();
        }
    }
}
