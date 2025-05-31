using CodeTrails.Admin;
using CodeTrails.Admin.Services.LanguageService;
using CodeTrails.Business.Abstract;
using CodeTrails.Controllers;
using CodeTrails.Entities.ReservationEntities;
using CodeTrails.Models.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CodeTrails.Areas.Transfer.Controllers
{
    [Authorize(Roles = "Administrator")]
    [Area("Transfer")]
    public class TransferWorkTypeController : AdminsController
    {
        private readonly ILanguageService _languageService;
        private readonly ITransferWorkTypesService _transferWorkTypesService;
        public TransferWorkTypeController(UserManager<ApplicationUser> userManager, ILanguageService languageService, ITransferWorkTypesService transferWorkTypesService) : base(userManager, languageService)
        {
            _languageService = languageService;
            _transferWorkTypesService = transferWorkTypesService;
        }
        [HttpGet(Routes.Transfer.TransferWorkTypes)]
        public ActionResult Index()
        {
            var translationResult = _transferWorkTypesService.GetAll();
            return translationResult.Success ? View(translationResult.Data) : (ActionResult)View(new List<TransferWorkType>());
        }

        [HttpGet(Routes.Transfer.TransferWorkTypeUpdate)]
        public ActionResult Translator(int? id)
        {

            if (!id.HasValue) return View(new TransferWorkType());
            var translationResult = _transferWorkTypesService.GetById(id.Value);
            if (translationResult.Success)
            {
                return View(translationResult.Data);
            }

            return View(new TransferWorkType());

        }
        [HttpPost(Routes.Transfer.TransferWorkTypeUpdate)]
        [ValidateAntiForgeryToken]
        public ActionResult Translator(TransferWorkType transferWorkTypes)
        {

            try
            {
                if (transferWorkTypes.WorkTypeId == 0)
                    _transferWorkTypesService.Add(transferWorkTypes);
                else
                    _transferWorkTypesService.Update(transferWorkTypes);
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
            }
   
            return View(transferWorkTypes);
        }

        [Route(Routes.Transfer.TransferWorkTypeDelete)]
        public ActionResult Delete(int id)
        {
            var result = _transferWorkTypesService.GetById(id).Data;
            var response = _transferWorkTypesService.Delete(result);

            return Json(response.Success);

        }
    }
}
