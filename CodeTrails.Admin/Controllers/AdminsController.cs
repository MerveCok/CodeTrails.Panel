using CodeTrails.Admin.Services.LanguageService;
using CodeTrails.Models.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CodeTrails.Controllers
{
    public class AdminsController : Controller
    {
        private readonly ILanguageService _languageService;
        protected int SelectedLanguageId;
        protected string SelectedLanguage;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminsController(UserManager<ApplicationUser> userManager, ILanguageService languageService)
        {
            _languageService = languageService;
            SelectedLanguage = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName;
            SelectedLanguageId = _languageService.GetLanguageId(SelectedLanguage);
            _userManager = userManager;

            ViewData["LanguageCodes"] = _languageService.GetLanguagesForAdministrators()
                .Select(x => new KeyValuePair<int, string>(x.LanguageId, x.LangCode))
                .ToDictionary(x => x.Key, x => x.Value);
        }

        protected ApplicationUser GetAuthenticatedUser()
        {
            return _userManager.GetUserAsync(HttpContext.User).Result;
        }

        protected int GetAgencyId(int agencyId)
        {
            var user = GetAuthenticatedUser();
            if (!User.IsInRole("Administrator"))
            {
                agencyId = user.AgencyId ?? throw new ArgumentNullException();
            }
            return agencyId;
        }

        protected void FillLanguageCodesViewBag()
        {
            ViewData["LanguageCodes"] = _languageService.GetLanguagesForAdministrators()
                .Select(x => new KeyValuePair<int, string>(x.LanguageId, x.LangCode))
                .ToDictionary(x => x.Key, x => x.Value);
        }

        protected void FillLanguageIdViewBag()
        {
            ViewBag.LanguageId = _languageService.GetLanguagesForAdministrators()
                .Select(x => new SelectListItem()
                {
                    Text = x.LangName,
                    Value = x.LanguageId.ToString()
                }).ToList();
        }
    }
}