using CodeTrails.Business.Abstract;
using CodeTrails.Core.Utilities.Results;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.DataAccess.Concrete;
using CodeTrails.Entities.Models;
using CodeTrails.Entities;
using System.Collections.Generic;
using CodeTrails.Entities.TransferEntities;


namespace CodeTrails.Business.Concrete
{
    public class CurrencyManager : ICurrencyService
    {
        ICurrencyDal _currencyDal;
        public CurrencyManager(ICurrencyDal currencyDal)
        {
            _currencyDal = currencyDal;
        }
      
        public IDataResult<List<Currency>> GetAll()
        {
            return new SuccessDataResult<List<Currency>>(_currencyDal.GetAll());
        }
    }
}
