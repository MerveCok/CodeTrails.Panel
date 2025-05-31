using CodeTrails.Admin;
using CodeTrails.Admin.Services.LanguageService;
using CodeTrails.Business.Abstract;
using CodeTrails.Controllers;
using CodeTrails.Entities.TransferEntities;
using CodeTrails.Models.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CodeTrails.Areas.Transfer.Controllers
{
    [Authorize(Roles = "Administrator")]
    [Area("Transfer")]
    public class VehiclesOfPlatesController : AdminsController
    {
        private readonly ILanguageService _languageService;
        private readonly IVehiclesOfPlatesService _vehiclesOfPlatesService;
        public VehiclesOfPlatesController(UserManager<ApplicationUser> userManager, ILanguageService languageService, IVehiclesOfPlatesService vehiclesOfPlatesService) : base(userManager, languageService)
        {
            _languageService = languageService;
            _vehiclesOfPlatesService = vehiclesOfPlatesService;
        }
        [HttpGet(Routes.Transfer.VehiclesOfPlates)]
        public ActionResult Index()
        {
            var translationResult = _vehiclesOfPlatesService.GetAll();
            return translationResult.Success ? View(translationResult.Data) : (ActionResult)View(new List<VehiclesOfPlates>());
        }

        [HttpGet(Routes.Transfer.VehiclesOfPlatesUpdate)]
        public ActionResult Translator(int? id)
        {
            ViewBag.Vehicles = new SelectList(_vehiclesOfPlatesService.GetVehicles().Data.Select(item => new SelectListItem
            {
                Value = item.Value,
                Text = item.Text
            }).ToList(), "Value", "Text");
            if (!id.HasValue) return View(new VehiclesOfPlates());
            var translationResult = _vehiclesOfPlatesService.GetById(id.Value);
            if (translationResult.Success)
            {
                return View(translationResult.Data);
            }

            return View(new VehiclesOfPlates());

        }
        [HttpPost(Routes.Transfer.VehiclesOfPlatesUpdate)]
        [ValidateAntiForgeryToken]
        public ActionResult Translator(VehiclesOfPlates vehiclesOfPlates)
        {
            ViewBag.Vehicles = new SelectList(_vehiclesOfPlatesService.GetVehicles().Data.Select(item => new SelectListItem
            {
                Value = item.Value,
                Text = item.Text
            }).ToList(), "Value", "Text");
            try
            {
                if (vehiclesOfPlates.LisancePlateId == 0)
                    _vehiclesOfPlatesService.Add(vehiclesOfPlates);
                else
                    _vehiclesOfPlatesService.Update(vehiclesOfPlates);
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
            }

            return View(vehiclesOfPlates);
        }

        [Route(Routes.Transfer.VehiclesOfPlatesDelete)]
        public ActionResult Delete(int id)
        {
            var result = _vehiclesOfPlatesService.GetById(id).Data;
            var response = _vehiclesOfPlatesService.Delete(result);

            return Json(response.Success);

        }
    }
}
