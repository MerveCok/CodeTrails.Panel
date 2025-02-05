using Microsoft.Extensions.Localization;
using System.Collections.Generic;

namespace CodeTrails.Services
{
    public interface ILocalizationService<T>
    {
        LocalizedString GetString(string key);
        Dictionary<string, string> GetAllStrings();
    }
}
