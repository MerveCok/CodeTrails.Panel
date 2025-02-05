using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Identity;
using CodeTrails.Entities;
using CodeTrails.Services.LanguageService;
using CodeTrails.Models.Identity;
using CodeTrails.Entities.Enums;
using CodeTrails.Entities.Models;
using CodeTrails.Business.Abstract;

namespace CodeTrails.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class AgencyController : AdminsController
    {
        private MerAppDbContext db;
        private IWebHostEnvironment _environment;
        private IAgencyService _agencyService;
        private IImageService _imageService;

        public AgencyController(IWebHostEnvironment environment, IAgencyService agencyService, IImageService imageService, MerAppDbContext db1, UserManager<ApplicationUser> userManager, ILanguageService languageService) : base(userManager, languageService)
        {
            _environment = environment;
            db = db1;
            _agencyService = agencyService;
            _imageService = imageService;
        }

        public ActionResult Index()
        {
            var agencies = _agencyService.GetAgencies(false);
            if (agencies.Success)
            {
                FillLanguageCodesViewBag();
                return View(agencies.Data);
            }
            return BadRequest();
        }
        public ActionResult SupplierIndex()
        {
            var agencies = _agencyService.GetAgencies(true);
            if (agencies.Success)
            {
                FillLanguageCodesViewBag();
                return View(agencies.Data);
            }
            return BadRequest();
        }

        public ActionResult Create(bool supplier)
        {
            var agency = new Agency
            {
                IsActive = true,
                IsSupplier = supplier,
            };
            return View(agency);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Create(Agency agency)
        {
            try
            {
               _agencyService.Add(agency);
                if (agency.IsSupplier)
                    return RedirectToAction("SupplierIndex");
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
            }

            return View(agency);
        }

        public ActionResult Edit(int id)
        {
            var paymentTypeTranslations = db.PaymentTypeTranslations
                .Include(x => x.PaymentType)
                .Where(x => x.LanguageId == SelectedLanguageId)
                .OrderBy(x => x.Name)
                .ToList();
            var result = _agencyService.GetAgencyModel(id);
            if (result.Success)
            {
                ViewBag.PaymentTypes = paymentTypeTranslations;

                ViewBag.DiscountTypes = new List<SelectListItem>()
            {
                new SelectListItem { Value = ComissionType.Amount.GetHashCode().ToString(), Text= ComissionType.Amount.ToString() },
                new SelectListItem { Value= ComissionType.Percent.GetHashCode().ToString(), Text=  ComissionType.Percent.ToString() }
            };
                return View(result.Data);
            }
            return BadRequest(result.Data);
            //result.AgencyToTransferPriceLists = result.AgencyToTransferPriceLists.OrderBy(x => x.TransferPriceListId).ToList();
            //ViewBag.TransferPriceListTranslations =
            //    db.TransferPriceListTranslations.Where(x => x.LanguageId == SelectedLanguageId).ToList();

            //result.AgencyToTourPriceLists = result.AgencyToTourPriceLists.OrderBy(x => x.TourPriceListId).ToList();
            //ViewBag.TourPriceListTranslations =
            //    db.TourPriceListTranslations.Where(x => x.LanguageId == SelectedLanguageId).ToList();

        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Edit(AgencyViewModel agency)
        {
            try
            {
 _agencyService.Update(agency);
                if (agency.IsSupplier)
                    return RedirectToAction("SupplierIndex");
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
            }
         
            var paymentTypeTranslations = db.PaymentTypeTranslations
                .Include(x => x.PaymentType)
                .Where(x => x.LanguageId == SelectedLanguageId)
                .OrderBy(x => x.Name)
                .ToList();

            ViewBag.PaymentTypes = paymentTypeTranslations;
            //ViewBag.TransferPriceListTranslations =
            //    db.TransferPriceListTranslations.Where(x => x.LanguageId == SelectedLanguageId).ToList();
            //ViewBag.TourPriceListTranslations =
            //    db.TourPriceListTranslations.Where(x => x.LanguageId == SelectedLanguageId).ToList();
            ViewBag.DiscountTypes = new List<SelectListItem>()
            {
                new SelectListItem
                {
                    Value = ComissionType.Amount.GetHashCode().ToString(),
                    Text = ComissionType.Amount.ToString()
                },
                new SelectListItem
                {
                    Value = ComissionType.Percent.GetHashCode().ToString(),
                    Text = ComissionType.Percent.ToString()
                }
            };
            return View(agency);
        }

        //[HttpDelete]
        public ActionResult Delete(int id)
        {
            var result = _agencyService.Delete(id);
            if (result.Success)
            {
                return RedirectToAction("Index");
            }
            return BadRequest();
        }

        [Authorize(Roles = "Administrator, Agent, Supplier")]
        public ActionResult Settings(int? id)
        {
            var agencyId = 0;
            if (id.HasValue && User.IsInRole("Administrator"))
            {
                agencyId = id.GetValueOrDefault();
            }
            else
            {
                agencyId = GetAuthenticatedUser().AgencyId.Value;
            }
            var model = _agencyService.GetAgency(agencyId);
            if (model.Success)
                return View(model.Data);
            return View();
        }

        [HttpPost]


        [Authorize(Roles = "Administrator, Agent, Supplier")]
        public ActionResult Settings(Agency request, IFormFile newPicture)
        {
            try
            {
 if (newPicture != null && newPicture.Length > 0)
                {
                    var result = _imageService.WriteImageFile(newPicture, "Agencies", _environment.WebRootPath);
                    if (result.Success)
                    {
                        request.AgencyContactDetails.AgencyLogoPath = result.Message;
                        _agencyService.SettingsAdd(request, result.Message);
                    }

                }
                else
                    _agencyService.SettingsAdd(request, "");
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
            }

            return View(request);
        }
    }
}
