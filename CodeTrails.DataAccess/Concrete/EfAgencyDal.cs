using CodeTrails.Core.Languages;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeTrails.DataAccess.Concrete
{
    public class EfAgencyDal : IAgencyDal
    {
        private MerAppDbContext db;
        private IActiveLanguageService _activeLanguageService;
        public EfAgencyDal(MerAppDbContext _db, IActiveLanguageService activeLanguageService)
        {
            db = _db;
            _activeLanguageService = activeLanguageService;
        }

        public void Add(Agency agency)
        {
            db.Agencies.Add(agency);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            Agency agency = db.Agencies.Find(id);
            if (agency != null)
            {
                var billing = db.AgencyBillingInformation.Where(k => k.AgencyId == id).ToList();
                db.AgencyBillingInformation.RemoveRange(billing);
                db.SaveChanges();
                var contact = db.AgencyContactDetails.Where(k => k.AgencyId == id).ToList();
                db.AgencyContactDetails.RemoveRange(contact);
                db.SaveChanges();
                var tours = db.AgencyToTourPriceLists.Where(k => k.AgencyId == id).ToList();
                db.AgencyToTourPriceLists.RemoveRange(tours);
                db.SaveChanges();
                var transfer = db.AgencyToTransferPriceLists.Where(k => k.AgencyId == id).ToList();
                db.AgencyToTransferPriceLists.RemoveRange(transfer);
                db.SaveChanges();
                db.Agencies.Remove(agency);
                db.SaveChanges();
            }
        }

        public List<Agency> GetAgencies(bool isSupplier)
        {
            return db.Agencies.Where(l => l.IsSupplier == isSupplier).ToList();
        }

        public Agency GetAgency(int id)
        {
            return db.Agencies
               .Include(x => x.AgencyBillingInformation)
               .Include(x => x.AgencyContactDetails)
               .FirstOrDefault(x => x.AgencyId == id);
        }

        public AgencyViewModel GetAgencyModel(int id)
        {
            //var transferPriceListTranslations = db.TransferPriceListTranslations
            //     .Include(x => x.TransferPriceList)
            //     .Where(x => x.LanguageId == SelectedLanguageId)
            //     .OrderBy(x => x.Name).ToList();
            //var tourPriceListTranslations = db.TourPriceListTranslations
            //    .Include(x => x.TourPriceList)
            //    .Where(x => x.LanguageId == SelectedLanguageId)
            //    .OrderBy(x => x.Name).ToList();
            var agency = db.Agencies
                .Include(x => x.AgencyToPaymentTypes)
                .FirstOrDefault(x => x.AgencyId == id);
            if (agency is null)
            {
                throw new Exception();
            }

            var result = new AgencyViewModel
            {
                //AgencyToTransferPriceLists = db.AgencyToTransferPriceLists.Where(x => x.AgencyId == id).ToList(),
                // AgencyToTourPriceLists = db.AgencyToTourPriceLists.Where(x => x.AgencyId == id).ToList(),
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
            return result;
        }

        public void Update(AgencyViewModel agency)
        {
            var agency2 = db.Agencies
                        .Include(x => x.AgencyToPaymentTypes)
                        .FirstOrDefault(x => x.AgencyId == agency.AgencyId);
            agency2.Name = agency.Name;
            agency2.AgencyId = agency.AgencyId;
            agency2.IsSupplier = agency.IsSupplier;
            agency2.IsActive = agency.IsActive;
            agency2.AgencyToPaymentTypes = new List<AgencyToPaymentType>();
            //var v = Request.Form["PaymentTypes[].PaymentTypeId"].ToString();
            //if (!string.IsNullOrEmpty(v))
            //{
            //    var v1 = v.Split(',');
            //    var paymentTypeIds = v1.Select(x => int.Parse(x));
            //    var paymentTypes = db.PaymentTypes.Where(x => paymentTypeIds.Contains(x.PaymentTypeId)).ToList();
            //    foreach (var item in paymentTypes)
            //    {
            //        agency2.AgencyToPaymentTypes.Add(new AgencyToPaymentType()
            //        {
            //            PaymentType = item
            //        });
            //    }
            //}
            db.SaveChanges();

            //db.AgencyToTransferPriceLists.RemoveRange(db.AgencyToTransferPriceLists.Where(x => x.AgencyId == agency.AgencyId));
            //db.AgencyToTourPriceLists.RemoveRange(db.AgencyToTourPriceLists.Where(x => x.AgencyId == agency.AgencyId));
            //db.SaveChanges();

            // agency.AgencyToTransferPriceLists?.RemoveAll(x => x.ComissionTypeId == 0 || x.ComissionTypeId == 0);
            //agency.AgencyToTourPriceLists?.RemoveAll(x => x.ComissionTypeId == 0 || x.ComissionTypeId == 0);
            // db.AgencyToTransferPriceLists.AddRange(agency.AgencyToTransferPriceLists);
            //db.AgencyToTourPriceLists.AddRange(agency.AgencyToTourPriceLists);
            //db.SaveChanges();
        }
        public void SettingsAdd(Agency agency, string path)
        {
            var item = db.Agencies
                .Include(x => x.AgencyBillingInformation)
                .Include(x => x.AgencyContactDetails)
                .FirstOrDefault(x => x.AgencyId == agency.AgencyId);
            if (agency.AgencyBillingInformation != null)
            {
                if (item.AgencyBillingInformation == null)
                {
                    item.AgencyBillingInformation = new AgencyBillingInformation()
                    {
                        AgencyId = item.AgencyId
                    };
                    db.Entry(item.AgencyBillingInformation).State = EntityState.Added;
                }
                else
                {
                    db.Entry(item.AgencyBillingInformation).State = EntityState.Modified;
                }
                item.AgencyBillingInformation.CompanyName = agency.AgencyBillingInformation.CompanyName;
                item.AgencyBillingInformation.CompanyAddress = agency.AgencyBillingInformation.CompanyAddress;
                item.AgencyBillingInformation.TaxNumber = agency.AgencyBillingInformation.TaxNumber;
                item.AgencyBillingInformation.TaxOffice = agency.AgencyBillingInformation.TaxOffice;
            }

            if (agency.AgencyContactDetails != null)
            {
                if (item.AgencyContactDetails == null)
                {
                    item.AgencyContactDetails = new AgencyContactDetail()
                    {
                        AgencyId = item.AgencyId
                    };
                    db.Entry(item.AgencyContactDetails).State = EntityState.Added;
                }
                else
                {
                    db.Entry(item.AgencyContactDetails).State = EntityState.Modified;
                }
                if (!string.IsNullOrEmpty(path)) item.AgencyContactDetails.AgencyLogoPath = path;
                item.AgencyContactDetails.OtherPrivateDetails = agency.AgencyContactDetails.OtherPrivateDetails;
                item.AgencyContactDetails.Address = agency.AgencyContactDetails.Address;
                item.AgencyContactDetails.PhoneNumber = agency.AgencyContactDetails.PhoneNumber;
                item.AgencyContactDetails.Email = agency.AgencyContactDetails.Email;
                item.AgencyContactDetails.MobilePhoneNumber = agency.AgencyContactDetails.MobilePhoneNumber;
                item.AgencyContactDetails.OtherPublicDetails = agency.AgencyContactDetails.OtherPublicDetails;
            }
            db.Agencies.Attach(item);
            db.Entry(item).State = EntityState.Modified;
            db.SaveChanges();
        }
    }
}
