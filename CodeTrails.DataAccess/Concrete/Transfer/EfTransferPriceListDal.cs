using CodeTrails.Core.Languages;
using CodeTrails.DataAccess.Abstract.Transfer;
using CodeTrails.Entities;
using CodeTrails.Entities.Enums;
using CodeTrails.Entities.Models;
using CodeTrails.Entities.TransferEntities;
using Core.DataAccess.EntityFramework;
using Microsoft.EntityFrameworkCore;
using System.Web.Mvc;

namespace CodeTrails.DataAccess.Concrete.Transfer
{
    public class EfTransferPriceListDal : ITransferPriceListDal
    {
        private readonly MerAppDbContext _context;

        public EfTransferPriceListDal(MerAppDbContext context)
        {
            _context = context;
        }

        public void Create(TransferPriceListTranslation model)
        {
            _context.TransferPriceListTranslations.Add(model);
            _context.SaveChanges();
        }

        public bool Delete(int Id)
        {
            TransferPriceList transferPriceList = _context.TransferPriceLists
                 .Include(x => x.TransferPriceListTranslations)
                 .Include(x => x.TransferPrices)
                 .FirstOrDefault(x => x.TransferPriceListId == Id);
            if (transferPriceList != null)
            {
                try
                {
                    _context.TransferPriceListTranslations.RemoveRange(transferPriceList.TransferPriceListTranslations);
                    _context.TransferPriceLists.Remove(transferPriceList);
                    _context.AgencyToTransferPriceLists.RemoveRange(_context.AgencyToTransferPriceLists.Where(x => x.TransferPriceListId == Id).ToList());
                    _context.TransferPrices.RemoveRange(transferPriceList.TransferPrices);
                    var userTransferPriceLists = _context.UserTransferPriceLists.Where(x => x.TransferPriceListId == Id);
                    _context.UserTransferPriceLists.RemoveRange(userTransferPriceLists);
                    _context.SaveChanges();
                    return true;
                }
                catch (System.Exception)
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        public TransferPriceList Find(int Id)
        {
            return _context.TransferPriceLists.Find(Id);
        }

        public IQueryable<TransferPriceList> GetAll()
        {
            return _context.TransferPriceLists
                .Include(x => x.TransferPriceListTranslations)
                .Include(x => x.Currency)
                .Include(x => x.Agency)
                .Include(x => x.TransferPrices)
                .AsQueryable();
        }

        public IQueryable<TransferPriceListModel> GetAllModel(IQueryable<TransferPriceList> model, List<Language> languages, int languageId)
        {
            var result = new List<TransferPriceListModel>();
            foreach (var item in model)
            {
                var a = new Dictionary<int, bool>();
                foreach (var lang in languages)
                {
                    a.Add(lang.LanguageId, item.TransferPriceListTranslations.Any(p => p.LanguageId == lang.LanguageId));
                }
                string name = item.TransferPriceListTranslations
                    .Where(x => x.LanguageId == languageId)
                    .Select(x => x.Name)
                    .FirstOrDefault();
                result.Add(new TransferPriceListModel()
                {
                    TransferPriceListId = item.TransferPriceListId,
                    CurrencyName = item.Currency.Name,
                    SupplierName = item.Agency?.Name,
                    TransferPriceListName = name,
                    SaleStartDate = item.SaleStartDate,
                    SaleEndDate = item.SaleEndDate,
                    OperationStartDate = item.OperationStartDate,
                    OperationEndDate = item.OperationEndDate,
                    TranslationArr = a,
                });
            }
            return result.AsQueryable();
        }

        public TransferPriceListTranslation GetTranslationById(int Id, int languageId)
        {
            return _context.TransferPriceListTranslations
                .Include(x => x.TransferPriceList)
                .FirstOrDefault(x => x.TransferPriceListId == Id && x.LanguageId == languageId);
        }

        public void Update(TransferPriceListTranslation model)
        {
            if (!_context.TransferPriceListTranslations.Any(p => p.LanguageId == model.LanguageId && p.TransferPriceListId == model.TransferPriceListId))
            {
                _context.TransferPriceListTranslations.Add(model);
            }
            else
            {
                _context.Entry(model).State = EntityState.Modified;
            }
            _context.Entry(model.TransferPriceList).State = EntityState.Modified;
            _context.SaveChanges();
        }
    }
}
