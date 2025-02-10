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
    public class TransferRouteController : AdminsController
    {
        private readonly ILanguageService _languageService;
        private readonly ITransferRoutesService _transferRoutesService;
        public TransferRouteController(UserManager<ApplicationUser> userManager, ILanguageService languageService, ITransferRoutesService transferRoutesService) : base(userManager, languageService)
        {
            _languageService = languageService;
            _transferRoutesService = transferRoutesService;
        }
        [HttpGet(Routes.Transfer.TransferRoutes)]
        public ActionResult Index()
        {
            var translationResult = _transferRoutesService.GetAll();
            return translationResult.Success ? View(translationResult.Data) : (ActionResult)View(new List<TransferRoute>());
        }

        [HttpGet(Routes.Transfer.TransferRoutesUpdate)]
        public ActionResult Translator(int? id)
        {
            ViewBag.Places = new SelectList(_transferRoutesService.GetPlacesSelectList(SelectedLanguageId).Data.Select(item => new SelectListItem
            {
                Value = item.Value,
                Text = item.Text
            }).ToList(), "Value", "Text");
            if (!id.HasValue) return View(new TransferRoute());
            var translationResult = _transferRoutesService.GetById(id.Value);
            if (translationResult.Success)
            {
                return View(translationResult.Data);
            }

            return View(new TransferRoute());

        }
        [HttpPost(Routes.Transfer.TransferRoutesUpdate)]
        [ValidateAntiForgeryToken]
        public ActionResult Translator(TransferRoute transferRoutes)
        {
            ViewBag.Places = new SelectList(_transferRoutesService.GetPlacesSelectList(SelectedLanguageId).Data.Select(item => new SelectListItem
            {
                Value = item.Value,
                Text = item.Text
            }).ToList(), "Value", "Text");
            try
            {
                if (transferRoutes.TransferRouteId == 0)
                    _transferRoutesService.AddRouteWithReturnRoute(transferRoutes);
                else
                    _transferRoutesService.UpdateRouteWithReturnRoute(transferRoutes);
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
            }

            return View(transferRoutes);
        }

        [Route(Routes.Transfer.TransferRoutesDelete)]
        public ActionResult Delete(int id)
        {
            var result = _transferRoutesService.GetById(id).Data;
            var response = _transferRoutesService.DeleteRoute(result);
            return Json(response.Success);

        }
    }
}
