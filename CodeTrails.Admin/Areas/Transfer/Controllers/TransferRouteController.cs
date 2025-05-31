using CodeTrails.Admin;
using CodeTrails.Admin.Services.LanguageService;
using CodeTrails.Business.Abstract;
using CodeTrails.Business.Abstract.Transfer;
using CodeTrails.Controllers;
using CodeTrails.Entities.TransferEntities;
using CodeTrails.Models.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CodeTrails.Areas.Transfer.Controllers
{
    [Authorize(Roles = "Administrator")]
    [Area("Transfer")]
    public class TransferRouteController : AdminsController
    {
        private readonly ITransferRouteService _transferRouteService;
        private readonly IPlacesService _placesService;

        public TransferRouteController(ITransferRouteService transferRouteService, IPlacesService placesService, UserManager<ApplicationUser> userManager, ILanguageService languageService) : base(userManager, languageService)
        {
            _transferRouteService = transferRouteService;
            _placesService = placesService;
        }

        [HttpGet(Routes.Transfer.TransferRoute)]
        public ActionResult Index()
        {
            return View(_transferRouteService.GetAll(SelectedLanguageId).Data);
        }
        [HttpGet(Routes.Transfer.TransferRouteCreate)]
        public ActionResult Create()
        {
            ViewBag.Places = new SelectList(_placesService.GetAllPlaceTranslation().Data.Where(x => x.LanguageId == SelectedLanguageId).Select(item => new SelectListItem
            {
                Value = item.PlaceId.ToString(),
                Text = item.Name
            }).ToList(), "Value", "Text");
            return View();
        }

        [HttpPost(Routes.Transfer.TransferRouteCreate)]
        [ValidateAntiForgeryToken]
        public ActionResult Create(TransferRoute transfer)
        {
            var createReturnRoute = false;
            bool.TryParse(Request.Form["CreateReturnRoute"], out createReturnRoute);
            _transferRouteService.Create(transfer, createReturnRoute);
            ViewBag.Places = new SelectList(_placesService.GetAllPlaceTranslation().Data.Where(x => x.LanguageId == SelectedLanguageId).Select(item => new SelectListItem
            {
                Value = item.PlaceId.ToString(),
                Text = item.Name
            }).ToList(), "Value", "Text");
            return View(transfer);
        }

        [HttpGet(Routes.Transfer.TransferRouteUpdate)]
        public ActionResult Edit(int? id)
        {
            ViewBag.Places = new SelectList(_placesService.GetAllPlaceTranslation().Data.Where(x => x.LanguageId == SelectedLanguageId).Select(item => new SelectListItem
            {
                Value = item.PlaceId.ToString(),
                Text = item.Name
            }).ToList(), "Value", "Text");

            if (id == null)
            {
                return BadRequest();
            }
            var transfer = _transferRouteService.Find((int)id).Data;
            if (transfer == null)
            {
                return NotFound();
            }
            var returnTransfer = _transferRouteService.GetAllRoute().Data.FirstOrDefault(x => x.FromPlaceId == transfer.ToPlaceId && x.ToPlaceId == transfer.FromPlaceId);
            ViewBag.CreateReturnRoute = returnTransfer == null ? false : true;
            return View(transfer);
        }

        // POST: Admin/Transfer/Edit/5

        [HttpPost(Routes.Transfer.TransferRouteUpdate)]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(TransferRoute transfer)
        {
            if (ModelState.IsValid)
            {
               _transferRouteService.Update(transfer);
                return RedirectToAction("Index");
            }
            ViewBag.Places = new SelectList(_placesService.GetAllPlaceTranslation().Data.Where(x => x.LanguageId == SelectedLanguageId).Select(item => new SelectListItem
            {
                Value = item.PlaceId.ToString(),
                Text = item.Name
            }).ToList(), "Value", "Text");
            return View(transfer);
        }

        [Route(Routes.Transfer.TransferRouteDelete)]
        public ActionResult Delete(int id)
        {
            //var json = new JsonModel();
            return Json(_transferRouteService.Delete(id).Data);
                
        }
    }
}