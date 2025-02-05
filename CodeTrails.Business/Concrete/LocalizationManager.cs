using CodeTrails.Business.Abstract;
using CodeTrails.Core.Languages;
using CodeTrails.Entities;
using System.Collections.Generic;
using System.Linq;

namespace CodeTrails.Business.Concrete
{ 
    public class LocalizationManager : ILocalizationService
    {
        private readonly MerAppDbContext _dbContext;       
        private readonly bool _autoInsert=true;
        private readonly List<Resource> _resources; 
        private readonly List<ResourceTranslation> _resourceTranslations;
        private readonly IActiveLanguageService _activeLanguageService;


        public LocalizationManager(MerAppDbContext dbContext, IActiveLanguageService activeLanguageService)
        {
            _dbContext = dbContext;
            _resources = _dbContext.Resources
                .Select(x => new Resource()
                {
                    Id = x.Id,
                    Key = x.Key
                })
                .ToList();
            ;
            _resourceTranslations = _dbContext.ResourceTranslations
                .Select(x => new ResourceTranslation()
                {
                    Name = x.Name,
                    TranslationMasterId = x.TranslationMasterId,
                    TranslatedLanguageId = x.TranslatedLanguageId
                })
                .ToList();
            _activeLanguageService = activeLanguageService;
        }

        public string? Get(string key)
        {
            var resource = _resources
                 .Where(x => x.Key == key)
                 .Select(x => new Resource()
                 {
                     Id = x.Id
                 })
                 .FirstOrDefault();

            if (resource == null) //KEY YOK, HEM TRANSLATİON HEM KEY OLUŞTURULACAK
            {
                resource = new Resource()
                {
                    Key = key,
                    IsActive = true
                };
                if (_autoInsert)
                {
                    _dbContext.Resources.Add(resource);
                    _dbContext.SaveChanges();

                    _resources.Add(resource);
                }
            }

            var resourceTranslation = _resourceTranslations
                .Where(x => x.TranslationMasterId == resource.Id && x.TranslatedLanguageId == _activeLanguageService.LanguageId)
                .Select(x => new ResourceTranslation()
                {
                    Name = x.Name
                })
                .FirstOrDefault();

            if (resourceTranslation == null) //Resource var ama Bu dil için resoucre translation yok. 
            {
                resourceTranslation = new ResourceTranslation()
                {
                    Name = $"{key}",
                    TranslatedLanguageId = _activeLanguageService.LanguageId,
                    TranslationMasterId = resource.Id
                };

                if (_autoInsert)
                {
                    _dbContext.ResourceTranslations.Add(resourceTranslation);
                    _dbContext.SaveChanges();
                    _resourceTranslations.Add(resourceTranslation);
                }
            }

            return resourceTranslation.Name;
        }
    }
 }
