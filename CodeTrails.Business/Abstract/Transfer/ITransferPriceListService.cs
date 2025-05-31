using CodeTrails.Entities.Models;
using CodeTrails.Entities;
using System.Collections.Generic;
using CodeTrails.Core.Utilities.Results;
using System.Web.Mvc;
using CodeTrails.Entities.TransferEntities;

namespace CodeTrails.Business.Abstract.Transfer
{
    public interface ITransferPriceListService
    {
        IDataResult<IQueryable<TransferPriceList>> GetAll();
        IDataResult<TransferPriceListTranslation> GetTranslationById(int Id, int languageId);
        IDataResult<TransferPriceList> Find(int Id);
        IResult Update(TransferPriceListTranslation model);
        IResult Create(TransferPriceListTranslation model);
        IDataResult<bool> Delete(int Id);
        IDataResult<IQueryable<TransferPriceListModel>> GetAllModel(IQueryable<TransferPriceList> model, List<Language> languages, int languageId);
    }
}
