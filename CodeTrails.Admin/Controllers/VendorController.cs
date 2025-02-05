using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Identity;
using CodeTrails.Entities;
using CodeTrails.Services.LanguageService;
using CodeTrails.Models.Identity;
using CodeTrails.Entities.Models;
using CodeTrails.Entities.Enums;

namespace CodeTrails.Controllers
{

    [Authorize(Roles = "Administrator")]
    public class SupplierController : AdminsController
    {
        private MerAppDbContext db;
        private IWebHostEnvironment _environment;

        public SupplierController(IWebHostEnvironment environment, MerAppDbContext db1, UserManager<ApplicationUser> userManager, ILanguageService languageService) : base(userManager, languageService)
        {
            _environment = environment;
            db = db1;
        }

        public ActionResult Index()
        {
            var suppliers = db.Agencies.Where(l => l.IsSupplier == true).ToList();
            return View(suppliers);
        }

        public ActionResult Create()
        {
            var agency = new Agency
            {
                IsActive = true,
                IsSupplier = true
            };
            return View(agency);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Create(Agency agency)
        {
            try
            {
 agency.IsSupplier = true;
                db.Agencies.Add(agency);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
            }

            return View(agency);
        }

        public ActionResult Edit(int id)
        {

            //var transferPriceListTranslations = db.TransferPriceListTranslations
            //    .Include(x => x.TransferPriceList)
            //    .Where(x => x.LanguageId == SelectedLanguageId)
            //    .OrderBy(x => x.Name).ToList();
            //var tourPriceListTranslations = db.TourPriceListTranslations
            //    .Include(x => x.TourPriceList)
            //    .Where(x => x.LanguageId == SelectedLanguageId)
            //    .OrderBy(x => x.Name).ToList();
            var paymentTypeTranslations = db.PaymentTypeTranslations
                .Include(x => x.PaymentType)
                .Where(x => x.LanguageId == SelectedLanguageId)
                .OrderBy(x => x.Name)
                .ToList();

            var agency = db.Agencies
                .Include(x => x.AgencyToPaymentTypes)
                .FirstOrDefault(x => x.AgencyId == id);
            if (agency == null)
            {
                throw new Exception();
            }

            var result = new AgencyViewModel
            {
                //AgencyToTransferPriceLists = db.AgencyToTransferPriceLists.Where(x => x.AgencyId == id).ToList(),
                //AgencyToTourPriceLists = db.AgencyToTourPriceLists.Where(x => x.AgencyId == id).ToList(),
                PaymentTypes = agency.AgencyToPaymentTypes.Select(x => x.PaymentType).ToList(),
                Name = agency.Name,
                AgencyId = agency.AgencyId,
                IsSupplier = agency.IsSupplier,
                IsActive = agency.IsActive
            };

            //foreach (var item in transferPriceListTranslations)
            //{
            //    if (result.AgencyToTransferPriceLists.All(x => x.TransferPriceListId != item.TransferPriceListId))
            //    {
            //        result.AgencyToTransferPriceLists.Add(new AgencyToTransferPriceList
            //        {
            //            AgencyId = id,
            //            TransferPriceListId = item.TransferPriceListId,
            //            TransferPriceList = item.TransferPriceList,

            //        });
            //    }
            //}

            //foreach (var item in tourPriceListTranslations)
            //{
            //    if (result.AgencyToTourPriceLists.All(x => x.TourPriceListId != item.TourPriceListId))
            //    {
            //        result.AgencyToTourPriceLists.Add(new AgencyToTourPriceList
            //        {
            //            AgencyId = id,
            //            TourPriceListId = item.TourPriceListId,
            //            TourPriceList = item.TourPriceList,

            //        });
            //    }
            //}
            //result.AgencyToTransferPriceLists = result.AgencyToTransferPriceLists.OrderBy(x => x.TransferPriceListId).ToList();
            //ViewBag.TransferPriceListTranslations =
            //    db.TransferPriceListTranslations.Where(x => x.LanguageId == SelectedLanguageId).ToList();

            //result.AgencyToTourPriceLists = result.AgencyToTourPriceLists.OrderBy(x => x.TourPriceListId).ToList();
            //ViewBag.TourPriceListTranslations =
            //    db.TourPriceListTranslations.Where(x => x.LanguageId == SelectedLanguageId).ToList();

            ViewBag.PaymentTypes = paymentTypeTranslations;

            ViewBag.DiscountTypes = new List<SelectListItem>()
            {
                new SelectListItem { Value = ComissionType.Amount.GetHashCode().ToString(), Text= ComissionType.Amount.ToString() },
                new SelectListItem { Value= ComissionType.Percent.GetHashCode().ToString(), Text=  ComissionType.Percent.ToString() }
            };
            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Edit(AgencyViewModel agency)
        {

using var transaction = db.Database.BeginTransaction();
                try
                {
                    var agency2 = db.Agencies
                        .Include(x => x.AgencyToPaymentTypes)
                        .FirstOrDefault(x => x.AgencyId == agency.AgencyId);
                    agency2.Name = agency.Name;
                    agency2.AgencyId = agency.AgencyId;
                    agency2.IsSupplier = agency.IsSupplier;
                    agency2.IsActive = agency.IsActive;
                    agency2.AgencyToPaymentTypes = new List<AgencyToPaymentType>();
                    var v = Request.Form["PaymentTypes[].PaymentTypeId"].ToString();
                    if (!string.IsNullOrEmpty(v))
                    {
                        var v1 = v.Split(',');
                        var paymentTypeIds = v1.Select(x => int.Parse(x));
                        var paymentTypes = db.PaymentTypes.Where(x => paymentTypeIds.Contains(x.PaymentTypeId)).ToList();
                        foreach (var item in paymentTypes)
                        {
                            agency2.AgencyToPaymentTypes.Add(new AgencyToPaymentType()
                            {
                                PaymentType = item
                            });
                        }
                    }

                    //db.Entry(agency2).State = EntityState.Modified;
                    db.SaveChanges();

                    db.AgencyToTransferPriceLists.RemoveRange(db.AgencyToTransferPriceLists.Where(x => x.AgencyId == agency.AgencyId));
                    db.AgencyToTourPriceLists.RemoveRange(db.AgencyToTourPriceLists.Where(x => x.AgencyId == agency.AgencyId));
                    db.SaveChanges();

                    //agency.AgencyToTransferPriceLists?.RemoveAll(x => x.ComissionTypeId == 0 || x.ComissionTypeId == 0);
                    //agency.AgencyToTourPriceLists?.RemoveAll(x => x.ComissionTypeId == 0 || x.ComissionTypeId == 0);
                    //db.AgencyToTransferPriceLists.AddRange(agency.AgencyToTransferPriceLists);
                    //db.AgencyToTourPriceLists.AddRange(agency.AgencyToTourPriceLists);
                    db.SaveChanges();
                    transaction.Commit();
                    return RedirectToAction("Index");
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    Console.WriteLine(e);
                    ModelState.AddModelError("", e.Message);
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
            Agency agency = db.Agencies.Find(id);
            if (agency != null)
            {
                try
                {
                    db.Agencies.Remove(agency);
                    db.SaveChanges();
                    return Json(true);
                }
                catch (Exception)
                {
                    return Json(false);
                }
            }
            return Json(false);
        }
    }
}
