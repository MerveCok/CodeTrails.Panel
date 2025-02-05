using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.RegularExpressions;
using System.Text;
using CodeTrails.Controllers;
using CodeTrails.Entities;
using CodeTrails.Core.Languages.Seo;
using CodeTrails.Services.LanguageService;
using CodeTrails.Models.Identity;
using CodeTrails.Models;
using CodeTrails.Entities.Enums;
using CodeTrails.Entities.TransferEntities;
using CodeTrails.Admin;
using CodeTrails.Business.Abstract;
using CodeTrails.Business.ValidationRules.FluentValidation;
using Merapp.Core.Aspects.Autofac.Validation;
using System.Linq;
using CodeTrails.Entities.Models;

namespace CodeTrails.Areas.Transfer.Controllers
{
    [Authorize(Roles = "Administrator")]
    [Area("Transfer")]
    public class PlaceController : AdminsController
    {
        private readonly ILanguageService _languageService;
        private readonly ISeoService _seoService;
        private readonly IPlacesService _placesService;


        public PlaceController(UserManager<ApplicationUser> userManager, ILanguageService languageService, ISeoService seoService, IPlacesService placesService) : base(userManager, languageService)
        {
            _languageService = languageService;
            _seoService = seoService;
            _placesService = placesService;
        }
        [HttpGet(Routes.Transfer.Places)]
        public ActionResult Index()
        {
            var languages = _languageService.GetLanguagesForAdministrators();
            FillLanguageCodesViewBag();
            var translationResult = _placesService.GetAll(languages);
            if (translationResult.Success)
            {
                return View(translationResult.Data);
            }
            else
                return View(new List<PlacesModel>());
        }

        [HttpGet(Routes.Transfer.PlaceUpdate)]
        public ActionResult Translator(int? languageId, int? placeId)
        {
            FillToViewbag();
            if (!placeId.HasValue && !languageId.HasValue)
            {
                return View();
            }

            if (_languageService.Find(languageId.Value) == null)
            {
                return NotFound();
            }
            FillLanguageIdViewBag();
            var translationResult = _placesService.GetTranslation(placeId.Value, languageId.Value);
            if (translationResult.Success)
            {
                return View(translationResult.Data);
            }
            else
            {
                return View(new PlaceTranslation());
            }
        }
        [HttpPost(Routes.Transfer.PlaceUpdate)]
        [ValidateAntiForgeryToken]
        public ActionResult Translator(PlaceTranslation placeTranslation)
        {
            try
            {
                _placesService.Update(placeTranslation);
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
            }
            FillToViewbag();
            FillLanguageIdViewBag();
            return View(placeTranslation);
        }

        [Route(Routes.Transfer.PlaceDelete)]
        public ActionResult Delete(int id)
        {
            var result = _placesService.Delete(id);

            return Json(result.Success);

        }

        private void FillToViewbag()
        {
            ViewBag.LanguageId = new SelectList(_languageService.GetLanguagesForAdministrators(), "LanguageId", "LangName");
            var mainPlaceList= _placesService.GetPlaceSelectList(SelectedLanguageId).Data.Select(item => new SelectListItem
            {
                Value = item.Value,
                Text = item.Text
            }).ToList();
            mainPlaceList.Insert(0, new SelectListItem
            {
                Value = "",
                Text = "Lütfen bir seçenek seçin",
                Selected = true
            });

            ViewBag.MainPlaces = new SelectList(mainPlaceList, "Value", "Text");
            ViewBag.SeoTypeSelect = SeoTypeList();
            ViewBag.PlaceTypes = Enum.GetValues(typeof(PlaceType)).Cast<PlaceType>().Select(x => new SelectListItem()
            {
                Text = x.ToString(),
                Value = x.GetHashCode().ToString()
            }).ToList();
        }
        private List<SelectListItem> SeoTypeList()
        {
            var result = new List<SelectListItem>();
            result.Add(new SelectListItem { Text = "Place", Value = SeoType.PlaceTranslation.GetHashCode().ToString() });
            return result;
        }
    }
}
