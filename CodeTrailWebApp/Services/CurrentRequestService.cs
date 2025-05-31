using CodeTrails;
using CodeTrails.Entities;
using System.Globalization;
using CodeTrails.Business.Abstract;
using CodeTrails.Core.Business;
using CodeTrails.Core.Entities.Enums;


namespace CodeTrailWebApp.Services;

public class CurrentRequestService : ICurrentRequestService
{
    private const int DEFAULT_LANGUAGE_ID = 2;
    private const int DEFAULT_CURRENCY_ID = 2;
    private const string DEFAULT_SCRIPT_CODE = "messages_en.min.js";
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ISeoManager _seoManager;
    private readonly MerAppDbContext _dbContext;

    private readonly AppSettings _appSettings;

    public CurrentRequestService(IHttpContextAccessor httpContextAccessor, MerAppDbContext dbContext,
        AppSettings appSettings, ISeoManager seoManager)
    {
        _httpContextAccessor = httpContextAccessor;
        _dbContext = dbContext;
        _appSettings = appSettings;
        _seoManager = seoManager;
    }


    public int GetLanguageId()
    {
        var languageId = DEFAULT_LANGUAGE_ID;

        if (_httpContextAccessor?.HttpContext?.GetRouteData().Values.TryGetValue("languageId", out var seoLanguageId) ==
            true)
        {
            if (seoLanguageId != null)
            {
                languageId = (int)seoLanguageId;
            }
        }
        else
        {
            if (int.TryParse(_httpContextAccessor?.HttpContext?.Request.Cookies["LanguageId"],
                    out var cookieLanguageId))
            {
                languageId = cookieLanguageId;
            }
        }

        return languageId;

    }

    public int GetCurrencyId()
    {
        return int.TryParse(_httpContextAccessor?.HttpContext?.Request.Cookies["CurrencyId"], out var i) ? i : DEFAULT_CURRENCY_ID;
    }

    public string GetLanguageScriptCode()
    {
        var languageId = GetLanguageId();
        var languageCode = _dbContext.Languages.Where(x =>  x.LanguageId == languageId)
            .Select(x => x.LangCode)
            .FirstOrDefault();
        return string.IsNullOrEmpty(languageCode) ? DEFAULT_SCRIPT_CODE : languageCode;
    }

    public string BasePath()
    {
        var a = _httpContextAccessor?.HttpContext?.Request;
        if (a is null)
        {
            throw new Exception("");
        }

        return $"{a.Scheme}://{a.Host}{a.PathBase}";
    }

    public string GetIsoCode()
    {
        var langId = GetLanguageId();
        if (_httpContextAccessor.HttpContext == null) return "EN";
        var ısoCode = _dbContext.Languages.Where(x => x.LanguageId == langId).Select(x => x.LangCode)
            .FirstOrDefault();
        return ısoCode ?? "EN";

    }

    public string GetHomePath()
    {
        var langId = GetLanguageId();
        if (_httpContextAccessor.HttpContext == null) return "/";
        var homePath = _dbContext.Languages
            .Where(x =>  x.LanguageId == langId)
            .Select(x => x.HomePath)
            .FirstOrDefault();
        return homePath ?? "/";

    }

    public string GetPath(SeoType routeType)
    {
        var routeTypeId = routeType.GetHashCode();
        var languageId = this.GetLanguageId();
        var result = _seoManager.GetAll().Data.Where(k=>k.LanguageId== languageId && k.SeoTypeId== routeTypeId).Select(k=>k.Path).FirstOrDefault();
        return result;
    }

    public CultureInfo GetCurrentCulture()
    {
        return new CultureInfo(this.GetIsoCode());
    }
}