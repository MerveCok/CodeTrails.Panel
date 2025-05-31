using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using CodeTrails.Entities.TransferEntities;
using Core.DataAccess;
using System.Collections.Generic;
using System.Web.Mvc;

namespace CodeTrails.DataAccess.Abstract.Transfer
{
    public interface ITransferPriceListDal
    {
        void Create(TransferPriceListTranslation model);
        bool Delete(int Id);
        TransferPriceList Find(int Id);
        IQueryable<TransferPriceList> GetAll();
        IQueryable<TransferPriceListModel> GetAllModel(IQueryable<TransferPriceList> model, List<Language> languages, int languageId);
        TransferPriceListTranslation GetTranslationById(int Id, int languageId);
        void Update(TransferPriceListTranslation model);
    }
}
