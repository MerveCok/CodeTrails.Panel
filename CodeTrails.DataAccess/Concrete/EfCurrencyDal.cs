using CodeTrails.Core.Languages;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeTrails.DataAccess.Concrete
{
    public class EfCurrencyDal : ICurrencyDal
    {
        private readonly MerAppDbContext _context;
        private readonly IActiveLanguageService _languageService;
        public EfCurrencyDal(MerAppDbContext context, IActiveLanguageService languageService)
        {
            _context = context;
            _languageService = languageService;
        }

        public List<Currency> GetAll()
        {
            var currencies = _context.Currencies
               .ToList();
          
            return currencies;
        }
    }
}
