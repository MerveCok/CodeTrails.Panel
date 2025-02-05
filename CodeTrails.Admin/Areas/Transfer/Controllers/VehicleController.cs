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
    public class VehicleController : AdminsController
    {
        private readonly ILanguageService _languageService;
        private readonly ISeoService _seoService;
        private readonly IVehicleService _vehiclesService;


        public VehicleController(UserManager<ApplicationUser> userManager, ILanguageService languageService, ISeoService seoService, IVehicleService vehiclesService) : base(userManager, languageService)
        {
            _languageService = languageService;
            _seoService = seoService;
            _vehiclesService = vehiclesService;
        }
        [HttpGet(Routes.Transfer.Vehicles)]
        public ActionResult Index()
        {
            var languages = _languageService.GetLanguagesForAdministrators();
            FillLanguageCodesViewBag();
            var translationResult = _vehiclesService.GetAll(languages);
            if (translationResult.Success)
            {
                return View(translationResult.Data);
            }
            else
                return View(new List<VehicleModel>());
        }

        [HttpGet(Routes.Transfer.VehicleUpdate)]
        public ActionResult Translator(int? languageId, int? vehicleId)
        {
            FillToViewbag();
            FillLanguageIdViewBag();
            if (!vehicleId.HasValue && !languageId.HasValue)
            {
                return View();
            }

            if (_languageService.Find(languageId.Value) == null)
            {
                return NotFound();
            }
          
            var translationResult = _vehiclesService.GetTranslation(vehicleId.Value, languageId.Value);
            if (translationResult.Success)
            {
                return View(translationResult.Data);
            }
            else
            {
                return View(new VehicleTranslation());
            }
        }
        [HttpPost(Routes.Transfer.VehicleUpdate)]
        [ValidateAntiForgeryToken]
        public ActionResult Translator(VehicleTranslation vehicleTranslation)
        {
            try
            {
                _vehiclesService.Update(vehicleTranslation);
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
            }
            FillToViewbag();
            FillLanguageIdViewBag();
            return View(vehicleTranslation);
        }

        [Route(Routes.Transfer.VehicleDelete)]
        public ActionResult Delete(int id)
        {
            var result = _vehiclesService.Delete(id);

            return Json(result.Success);

        }

        private void FillToViewbag()
        {
            ViewBag.LanguageId = new SelectList(_languageService.GetLanguagesForAdministrators(), "LanguageId", "LangName");
            ViewBag.SeoTypeSelect = SeoTypeList();

        }
        private List<SelectListItem> SeoTypeList()
        {
            var result = new List<SelectListItem>();
            result.Add(new SelectListItem { Text = "Vehicle", Value = SeoType.VehicleTranslation.GetHashCode().ToString() });
            return result;
        }
    }
}
