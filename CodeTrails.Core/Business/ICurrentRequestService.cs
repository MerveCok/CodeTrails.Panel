using System.Globalization;
using CodeTrails.Core.Entities.Enums;

namespace CodeTrails.Core.Business;
public interface ICurrentRequestService
{
    public int GetLanguageId();
    public int GetCurrencyId();
    public string GetLanguageScriptCode();
    string BasePath();
    string GetIsoCode();
    string GetHomePath();
    string GetPath(SeoType routeType);
    CultureInfo GetCurrentCulture();
}