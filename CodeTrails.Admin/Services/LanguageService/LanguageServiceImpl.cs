using System.Collections.Generic;
using System.Linq;
using CodeTrails.Entities;
using CodeTrails.Services.LanguageService;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Bidy.Admin.Services.LanguageService
{
    public class LanguageServiceImpl : ILanguageService
    {
        private readonly MerAppDbContext _context;

        public LanguageServiceImpl(MerAppDbContext context)
        {
            _context = context;
        }

        public List<Language> GetLanguagesForAdministrators()
        {
            return _context.Languages
                .Where(x => x.IsActiveForAdministrators)
                .OrderBy(x => x.OrderId)
                .ToList();
        }

        public IEnumerable<SelectListItem> GetAsDropdown()
        {
            return _context.Languages
                .Where(x => x.IsActiveForAdministrators)
                .OrderBy(x => x.OrderId)
                .Select(x => new SelectListItem(x.LangName, x.LanguageId.ToString()))
                .AsNoTracking()
                .ToList();
        }

        public int GetLanguageId(string selectedLanguage)
        {
            return _context.Languages
                .Where(x => x.LangCode == selectedLanguage).AsNoTracking()
                .Select(x => x.LanguageId)
                .FirstOrDefault();
        }

        public bool? Find(string languageCode)
        {
            var result = (bool?)_context.Languages.Any(x => x.LangCode == languageCode);
            return result;
        }

        public bool? Find(int languageId)
        {
            var result = (bool?)_context.Languages.Any(x => x.LanguageId == languageId);
            return result;
        }
    }
}