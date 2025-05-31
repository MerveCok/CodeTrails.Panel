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
    [Authorize(Roles = "Administrator, Supplier")]
    [Area("Transfer")]
    public class TransferPriceListController : AdminsController
    {
        private readonly ILanguageService _languageService;
        private readonly ITransferPriceListService _transferPriceListService;
        private readonly ITransferPriceService _transferPriceService;
        private readonly IAgencyService _agencyService;
        private readonly ICurrencyService _currencyService;

        public TransferPriceListController(ITransferPriceListService transferPriceListService,ITransferPriceService transferPriceService,IAgencyService agencyService, ICurrencyService currencyService, UserManager<ApplicationUser> userManager, ILanguageService languageService) : base(userManager, languageService)
        {
            _languageService = languageService;
            _transferPriceListService = transferPriceListService;
            _transferPriceService = transferPriceService;
            _agencyService = agencyService;
            _currencyService = currencyService;
        }


        [Authorize(Roles = "Administrator, Supplier")]
        [HttpGet(Routes.Transfer.TransferPriceList)]
        public ActionResult Index()
        {
            var languages = _languageService.GetLanguagesForAdministrators().OrderBy(p => p.LanguageId).ToList();
            var transferPriceLists = _transferPriceListService.GetAll().Data;

            if (User.IsInRole("Supplier"))
            {
                var agencyId = GetAgencyId(-1);
                transferPriceLists = transferPriceLists.Where(x => x.AgencyId == agencyId).AsQueryable();
            }

            var result = _transferPriceListService.GetAllModel(transferPriceLists, languages,SelectedLanguageId).Data.ToList();
            FillLanguageCodesViewBag();
            return View(result);
        }
        [HttpGet(Routes.Transfer.TransferPriceListUpdate)]
        public ActionResult Translator(int languageId, int transferPriceListId)
        {
            if (transferPriceListId == 0 && languageId == null)
            {
                return BadRequest();
            }

            if (_languageService.Find(languageId) == null && _transferPriceListService.Find(transferPriceListId) == null)
            {
                return NotFound();
            }

            var transferPriceListTranslation = _transferPriceListService.GetTranslationById(transferPriceListId, languageId).Data;
            if (transferPriceListTranslation == null)
            {
                transferPriceListTranslation = new TransferPriceListTranslation()
                {
                    LanguageId = languageId,
                    TransferPriceListId = transferPriceListId,
                    TransferPriceList = _transferPriceListService.Find(transferPriceListId).Data
                };
            }
            ViewBag.LanguageId = GetLanguagesAsSelectListItems();
            ViewBag.CurrencyId = GetCurrenciesAsSelectListItems();
            ViewBag.SupplierId = GetSuppliersAsSelectListItems();
            FillLanguageIdViewBag();
            return View(transferPriceListTranslation);
        }

        [HttpPost(Routes.Transfer.TransferPriceListUpdate)]
        [ValidateAntiForgeryToken]

        public ActionResult Translator(TransferPriceListTranslation transferPriceListTranslation)
        {
            if (ModelState.IsValid)
            {
                _transferPriceListService.Update(transferPriceListTranslation);
                return RedirectToAction("Index");
            }
            ViewBag.LanguageId = GetLanguagesAsSelectListItems();
            ViewBag.CurrencyId = GetCurrenciesAsSelectListItems();
            ViewBag.SupplierId = GetSuppliersAsSelectListItems();
            FillLanguageIdViewBag();
            return View(transferPriceListTranslation);
        }
        [HttpGet(Routes.Transfer.TransferPriceListCreate)]
        public ActionResult Create()
        {
            ViewBag.LanguageId = GetLanguagesAsSelectListItems();
            ViewBag.CurrencyId = GetCurrenciesAsSelectListItems();
            ViewBag.SupplierId = GetSuppliersAsSelectListItems();
            var model = new TransferPriceListTranslation
            {
                TransferPriceList = new TransferPriceList()
            };
            return View(model);
        }

        [HttpPost(Routes.Transfer.TransferPriceListCreate)]
        [ValidateAntiForgeryToken]
        public ActionResult Create(TransferPriceListTranslation transferPriceListTranslation)
        {
            if (ModelState.IsValid)
            {

                _transferPriceListService.Create(transferPriceListTranslation);
                return RedirectToAction("Index");
            }

            ViewBag.LanguageId = GetLanguagesAsSelectListItems();
            ViewBag.CurrencyId = GetCurrenciesAsSelectListItems();
            ViewBag.SupplierId = GetSuppliersAsSelectListItems();
            return View(transferPriceListTranslation);
        }
        [HttpGet(Routes.Transfer.TransferPriceListCopy)]
        public ActionResult Copy(int id)
        {
            var result = _transferPriceListService.GetTranslationById(id, SelectedLanguageId).Data;
            result.TransferPriceListId = 0;
            result.TransferPriceListTranslationId = 0;
            result.TransferPriceList.TransferPriceListId = 0;
            result.Name = result.Name + " (Copy)";
            ViewBag.LanguageId = GetLanguagesAsSelectListItems();
            ViewBag.CurrencyId = GetCurrenciesAsSelectListItems();
            return View(result);
        }

        [HttpPost(Routes.Transfer.TransferPriceListCopy)]
        [ValidateAntiForgeryToken]

        public ActionResult Copy(int id, TransferPriceListTranslation transferPriceListTranslation)
        {
            if (ModelState.IsValid)
            {
                transferPriceListTranslation.TransferPriceList.TransferPrices = new List<TransferPrice>();
                var prices = _transferPriceService.GetAll().Data.Where(x => x.TransferPriceListId == id).ToList()
                    .Select(x => new TransferPrice()
                    {
                        Duration = x.Duration,
                        Price = x.Price,
                        TransferRouteId = x.TransferRouteId,
                        VehicleId = x.VehicleId
                    }).ToList();
                foreach (var item in prices)
                {
                    transferPriceListTranslation.TransferPriceList.TransferPrices.Add(item);
                }
                _transferPriceListService.Create(transferPriceListTranslation);
                return RedirectToAction("Index");
            }

            ViewBag.LanguageId = GetLanguagesAsSelectListItems();
            ViewBag.CurrencyId = GetCurrenciesAsSelectListItems();
            return View(transferPriceListTranslation);
        }

        private IQueryable<SelectListItem> GetCurrenciesAsSelectListItems()
        {
            return _currencyService.GetAll().Data.Select(x => new SelectListItem()
            {
                Value = x.CurrencyId.ToString(),
                Text = x.Name
            }).AsQueryable();
        }

        private IEnumerable<SelectListItem> GetLanguagesAsSelectListItems()
        {
            return _languageService.GetLanguagesForAdministrators().Select(x => new SelectListItem()
            {
                Value = x.LanguageId.ToString(),
                Text = x.LangName
            });
        }

        private IQueryable<SelectListItem> GetSuppliersAsSelectListItems()
        {
            return _agencyService.GetAgencies(false).Data
                .Select(x => new SelectListItem()
            {
                Value = x.AgencyId.ToString(),
                Text = x.Name
            }).AsQueryable();
        }

        [Route(Routes.Transfer.TransferPriceListDelete)]
        public ActionResult Delete(int id)
        {
            return Json(_transferPriceListService.Delete(id).Data);
        }
    }
}
