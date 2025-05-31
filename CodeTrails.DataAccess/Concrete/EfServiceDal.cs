using CodeTrails.Core.Languages;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities;
using CodeTrails.Entities.Enums;
using CodeTrails.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using CodeTrails.Languages;

namespace CodeTrails.DataAccess.Concrete
{
    public class EfServiceDal : IServiceDal
    {
        private readonly MerAppDbContext _context;
        public EfServiceDal(MerAppDbContext context)
        {
            _context = context;
        }

        public void Add(ServiceTranslation ServiceTranslation, string Path)
        {
            ServiceTranslation.Seo.Path = Path;
            if (!_context.ServiceTranslations.Any(p => p.LanguageId == ServiceTranslation.LanguageId && p.ServiceId == ServiceTranslation.ServiceId))
            {
                ServiceTranslation.Seo.LanguageId = ServiceTranslation.LanguageId;
                ServiceTranslation.Seo.SeoTypeId = SeoType.ServiceDetailPage.GetHashCode();
                ServiceTranslation.Service = null;
                _context.ServiceTranslations.Add(ServiceTranslation);
            }
            else
            {
                _context.Entry(ServiceTranslation).State = EntityState.Modified;
                _context.Entry(ServiceTranslation.Service).State = EntityState.Modified;
                _context.Entry(ServiceTranslation.Seo).State = EntityState.Modified;
            }
            _context.SaveChanges();
            ServiceTranslation.Seo.TableMainId = ServiceTranslation.ServiceId;
            ServiceTranslation.Seo.TableTranslationId = ServiceTranslation.ServiceTranslationId;
            _context.Entry(ServiceTranslation.Seo).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void Delete(int Id)
        {
            var Service = _context.Services.FirstOrDefault(x => x.ServiceId == Id);
            if (Service != null && Service.IsDeleteable)
            {
                var ServiceTranslations = _context.ServiceTranslations.Where(x => x.ServiceId == Service.ServiceId).Include(x => x.Seo).ToList();
                var seos = ServiceTranslations.Select(x => x.Seo).ToList();
                _context.Seo.RemoveRange(seos);
                _context.ServiceTranslations.RemoveRange(ServiceTranslations);
                _context.Services.Remove(Service);

                var images = _context.ImageTranslations.Include(x => x.Image)
                    .Where(x => x.Image.ModuleContentId == Service.ServiceId && x.Image.ImageKindId == ImageKindType.Service.GetHashCode()).ToList();
                if (images.Count() > 0)
                {
                    foreach (var item in images)
                    {
                        _context.ImageTranslations.Remove(item);
                        _context.Images.Remove(item.Image);
                    }
                    //DeleteFile(imagePaths, ImageKindType.Service.GetHashCode());
                }
                _context.SaveChanges();
            }
        }

        public Service Find(int Id)
        {
            return _context.Services.Find(Id);
        }

        public List<ServicesModel> GetAll(List<Language> languages)
        {
            var ServicesModels = new List<ServicesModel>();
            foreach (var services in _context.Services.Include(x => x.ServiceTranslations))
            {
                var a = new Dictionary<int, bool>();
                foreach (var lang in languages)
                {
                    if ((services.ServiceTranslations.Count(p => p.LanguageId == lang.LanguageId)) > 0)
                    {
                        a.Add(lang.LanguageId, true);
                    }
                    else
                    {
                        a.Add(lang.LanguageId, false);
                    }
                }
                var ServiceTranslations = services.ServiceTranslations
                    .Where(f => f.ServiceId == services.ServiceId).FirstOrDefault();
                if (ServiceTranslations != null)
                {
                    ServicesModels.Add(new ServicesModel()
                    {
                        ServiceId = services.ServiceId,
                        ServiceName = ServiceTranslations.ServiceName,
                        SeoId = ServiceTranslations.SeoId,
                        IsDeleteAble = services.IsDeleteable,
                        TranslationArr = a
                    });
                }
            }
            return ServicesModels;
        }
        public List<Service> GetAll(int languageId)
        {
           
            return _context.Services.Include(K=>K.ServiceTranslations.Where(L=>L.LanguageId== languageId)).ToList();
        }

        public ServiceTranslation GetTranslation(int Id, int LangId)
        {
            var ServiceTranslations = _context.ServiceTranslations
                .Include(x => x.Service)
                .Include(x => x.Seo)
                .FirstOrDefault(p => p.LanguageId == LangId && p.ServiceId == Id);
            if (ServiceTranslations == null)
            {
                var service = _context.Services.FirstOrDefault(x => x.ServiceId == Id);
                ServiceTranslations = new ServiceTranslation()
                {
                    LanguageId = LangId,
                    ServiceId = Id,
                    Service = service == null ? new Service() : service
                };
                ServiceTranslations.Seo = new Seo();
            }
            return ServiceTranslations;
        }

        public void Update(ServiceTranslation ServiceTranslation, string Path)
        {
            ServiceTranslation.Service.DateCreated = DateTime.Now;
            ServiceTranslation.Service.IsDeleteable = true;
            ServiceTranslation.Seo.SeoTypeId = SeoType.ServiceDetailPage.GetHashCode();
            ServiceTranslation.Seo.LanguageId = ServiceTranslation.LanguageId;
            ServiceTranslation.Seo.Path = Path;
            _context.ServiceTranslations.Add(ServiceTranslation);
            _context.SaveChanges();
            ServiceTranslation.Seo.TableMainId = ServiceTranslation.ServiceId;
            ServiceTranslation.Seo.TableTranslationId = ServiceTranslation.ServiceTranslationId;
            _context.Entry(ServiceTranslation.Seo).State = EntityState.Modified;
            _context.SaveChanges();
        }
    }
}

