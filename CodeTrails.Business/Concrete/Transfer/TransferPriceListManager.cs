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
    public class TransferPriceListManager : ITransferPriceListService
    {
        ITransferPriceListDal _transferPriceListDal;
        public TransferPriceListManager(ITransferPriceListDal transferPriceListDal)
        {
            _transferPriceListDal = transferPriceListDal;
        }

        public IResult Create(TransferPriceListTranslation model)
        {
            _transferPriceListDal.Create(model);
            return new SuccessResult();
        }

        public IDataResult<bool> Delete(int Id)
        {
            return new SuccessDataResult<bool>(_transferPriceListDal.Delete(Id));
        }

        public IDataResult<TransferPriceList> Find(int Id)
        {
            return new SuccessDataResult<TransferPriceList>(_transferPriceListDal.Find(Id));
        }

        public IDataResult<IQueryable<TransferPriceList>> GetAll()
        {
            return new SuccessDataResult<IQueryable<TransferPriceList>>(_transferPriceListDal.GetAll());
        }

        public IDataResult<IQueryable<TransferPriceListModel>> GetAllModel(IQueryable<TransferPriceList> model, List<Language> languages, int languageId)
        {
            return new SuccessDataResult<IQueryable<TransferPriceListModel>>(_transferPriceListDal.GetAllModel(model,languages,languageId));
        }

        public IDataResult<TransferPriceListTranslation> GetTranslationById(int Id, int languageId)
        {
            return new SuccessDataResult<TransferPriceListTranslation>(_transferPriceListDal.GetTranslationById(Id,languageId));
        }

        public IResult Update(TransferPriceListTranslation model)
        {
            _transferPriceListDal.Update(model);
            return new SuccessResult();
        }
    }
}
