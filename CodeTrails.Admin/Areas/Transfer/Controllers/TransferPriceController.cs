using CodeTrails.Admin.Services.LanguageService;
using CodeTrails.Business.Abstract;
using CodeTrails.Business.Abstract.Transfer;
using CodeTrails.Controllers;
using CodeTrails.Entities.Models;
using CodeTrails.Entities.TransferEntities;
using CodeTrails.Models.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CodeTrails.Areas.Transfer.Controllers
{
    [Authorize(Roles = "Administrator, Supplier")]
    [Area("Transfer")]
    public class TransferPriceController : AdminsController
    {
        private readonly ITransferPriceService _transferPriceService;
        private readonly IVehicleService _vehicleService;
        private readonly IPlacesService _placeService;
        private readonly ITransferRouteService _transferRouteService;

        public TransferPriceController(ITransferPriceService transferPriceService, IVehicleService vehicleService, IPlacesService placesService, ITransferRouteService transferRouteService, UserManager<ApplicationUser> userManager, ILanguageService languageService) : base(userManager, languageService)
        {
            _transferPriceService = transferPriceService;
            _vehicleService = vehicleService;
            _placeService = placesService;
            _transferRouteService = transferRouteService;
        }
        public ActionResult Index(int id)
        {
            ViewBag.AdminMi = (User.IsInRole("Administrator")).ToString();
            var transferRoutes = _transferRouteService.GetAllRoute().Data
                .ToList();
            ViewBag.Places = _placeService.GetAllPlaceTranslation().Data.Select(x => new SelectListItem
            {
                Value = "fromPlace" + x.PlaceId.ToString(),
                Text = x.Name
            }).Distinct().ToList();           
            var vehicles = _vehicleService.GetAllVehicle().Data;
            var transferPrices = _transferPriceService.GetAll().Data.Where(l => l.TransferPriceListId == id);
            var result = new TransferPriceViewModel(transferRoutes, vehicles, transferPrices, transferPriceListId: id);
            return View(result);
        }

        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public ActionResult SavePrice(int transferPriceListId, int transferRouteId, int vehicleId, decimal price)
        {
            var result = _transferPriceService.SavePrice(transferPriceListId, transferRouteId, vehicleId, price);
            return Json(result.Success ? "success" :
                    throw new ArgumentException("Değişiklik reddedildi.", nameof(price)));

        }
    }
}
