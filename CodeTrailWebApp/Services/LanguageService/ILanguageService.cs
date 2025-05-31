using System.Collections.Generic;
using CodeTrails.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CodeTrailWebApp.Services.LanguageService
{
    public interface ILanguageService
    {
        List<Language> GetLanguagesForAdministrators();
        bool? Find(string langCode);

        bool? Find(int languageId);

        IEnumerable<SelectListItem> GetAsDropdown();
        int GetLanguageId(string selectedLanguage);
    }
}
