using CodeTrails.Admin;
using CodeTrails.Business.Abstract;
using CodeTrails.Controllers;
using CodeTrails.Entities.TransferEntities;
using CodeTrails.Models.Identity;
using CodeTrails.Services.LanguageService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CodeTrails.Areas.Transfer.Controllers
{
    [Authorize(Roles = "Administrator")]
    [Area("Transfer")]
    public class VehiclesOfDriversController : AdminsController
    {
        private readonly ILanguageService _languageService;
        private readonly IVehiclesOfDriversService _vehiclesOfDriversService;
        public VehiclesOfDriversController(UserManager<ApplicationUser> userManager, ILanguageService languageService, IVehiclesOfDriversService vehiclesOfDriversService) : base(userManager, languageService)
        {
            _languageService = languageService;
            _vehiclesOfDriversService = vehiclesOfDriversService;
        }
        [HttpGet(Routes.Transfer.VehicleOfDrivers)]
        public ActionResult Index()
        {
            var translationResult = _vehiclesOfDriversService.GetAll();
            return translationResult.Success ? View(translationResult.Data) : (ActionResult)View(new List<VehicleOfDrivers>());
        }

        [HttpGet(Routes.Transfer.VehicleOfDriversUpdate)]
        public ActionResult Translator(int? id)
        {
            ViewBag.DriverTypes = new SelectList(_vehiclesOfDriversService.GetDriverTypes().Data.Select(item => new SelectListItem
            {
                Value = item.Value,
                Text = item.Text
            }).ToList(), "Value", "Text");

            if (!id.HasValue) return View(new VehicleOfDrivers());
            var translationResult = _vehiclesOfDriversService.GetById(id.Value);
            if (translationResult.Success)
            {
                return View(translationResult.Data);
            }

            return View(new VehicleOfDrivers());

        }
        [HttpPost(Routes.Transfer.VehicleOfDriversUpdate)]
        [ValidateAntiForgeryToken]
        public ActionResult Translator(VehicleOfDrivers vehicleOfDrivers)
        {
            try
            {
                if (vehicleOfDrivers.DriverId == 0)
                    _vehiclesOfDriversService.Add(vehicleOfDrivers);
                else
                    _vehiclesOfDriversService.Update(vehicleOfDrivers);
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
            }
            ViewBag.DriverTypes = new SelectList(_vehiclesOfDriversService.GetDriverTypes().Data.Select(item => new SelectListItem
            {
                Value = item.Value,
                Text = item.Text
            }).ToList(), "Value", "Text");

            return View(vehicleOfDrivers);
        }

        [Route(Routes.Transfer.VehicleOfDriversDelete)]
        public ActionResult Delete(int id)
        {
            var result = _vehiclesOfDriversService.GetById(id).Data;
            var response = _vehiclesOfDriversService.Delete(result);

            return Json(response.Success);

        }
    }
}
