using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities;
using CodeTrails.Entities.TransferEntities;
using CodeTrails.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using CodeTrails.Entities.Models;
using System.Web.Mvc;

namespace CodeTrails.DataAccess.Concrete
{
    public class EfPlaceDal : IPlaceDal
    {
        private readonly MerAppDbContext _context;
        public EfPlaceDal(MerAppDbContext context)
        {
            _context = context;
        }

        public void Delete(int Id)
        {
            var Place = _context.Places.FirstOrDefault(x => x.PlaceId == Id);
            if (Place != null /*&& !db.TransferRoutes.Any(x => x.ToPlaceId == id) && !db.PlaceTranslations.Any(x => x.ToPlaceId == id || x.FromPlaceId == id)*/)
			{
                var PlaceTranslations = _context.PlaceTranslations.Where(x => x.PlaceId == Place.PlaceId).Include(x => x.Seo).ToList();
                var seos = PlaceTranslations.Select(x => x.Seo).ToList();
                _context.Seo.RemoveRange(seos);
                _context.PlaceTranslations.RemoveRange(PlaceTranslations);
                _context.Places.Remove(Place);

                var images = _context.ImageTranslations.Include(x => x.Image)
                    .Where(x => x.Image.ModuleContentId == Place.PlaceId && x.Image.ImageKindId == ImageKindType.Place.GetHashCode()).ToList();
                if (images.Count() > 0)
                {
                    foreach (var item in images)
                    {
                        _context.ImageTranslations.Remove(item);
                        _context.Images.Remove(item.Image);
                    }
                    //DeleteFile(imagePaths, ImageKindType.Place.GetHashCode());
                }
                _context.SaveChanges();
            }
        }

        public Place Find(int Id)
        {
            return _context.Places.Find(Id);
        }

        public List<PlacesModel> GetAll(List<Language> languages)
        {
            var PlacesModels = new List<PlacesModel>();
            foreach (var Places in _context.Places.Include(x => x.PlaceTranslations))
            {
                var a = new Dictionary<int, bool>();
                foreach (var lang in languages)
                {
                    if ((Places.PlaceTranslations.Count(p => p.LanguageId == lang.LanguageId)) > 0)
                    {
                        a.Add(lang.LanguageId, true);
                    }
                    else
                    {
                        a.Add(lang.LanguageId, false);
                    }
                }
                var PlaceTranslations = Places.PlaceTranslations
                    .Where(f => f.PlaceId == Places.PlaceId).FirstOrDefault();
                if (PlaceTranslations != null)
                {
                    PlacesModels.Add(new PlacesModel()
                    {
                        PlaceId = Places.PlaceId,
                        PlaceName = PlaceTranslations.Name,
                        MainPlaceId = Places.MainPlaceId,
                        IsPopular = PlaceTranslations.IsPopular,
                        TranslationArr = a,
                        SeoTypeName= SeoType.PlaceTranslation.ToString()
                    });
                }
            }
            return PlacesModels;
        }

        public List<SelectListItem> GetAll(int langId)
        {
            var model= _context.PlaceTranslations
                 .Where(x => x.LanguageId == langId)
                 .Select(x => new SelectListItem() { Text = x.Name, Value = x.PlaceId.ToString() })
                 .ToList();
            return model;
        }
        public List<PlaceTranslation> GetAllPlaceTranslation()
        {
            var model = _context.PlaceTranslations
                 .Include(k=>k.Place)
                    .Where(x => x.Place.PlaceTypeId == PlaceType.City)
                 .ToList();
            return model;
        }

        public PlaceTranslation GetTranslation(int Id, int LangId)
        {
            var PlaceTranslations = _context.PlaceTranslations
                .Include(x => x.Place)
                .Include(x => x.Seo)
                .FirstOrDefault(p => p.LanguageId == LangId && p.PlaceId == Id);
            if (PlaceTranslations == null)
            {
                var Place = _context.Places.FirstOrDefault(x => x.PlaceId == Id);
                PlaceTranslations = new PlaceTranslation()
                {
                    LanguageId = LangId,
                    PlaceId = Id,
                    Place = Place == null ? new Place() : Place
                };
                PlaceTranslations.Seo = new Seo();
            }
            return PlaceTranslations;
        }

        public void Update(PlaceTranslation placeTranslation)
        {
            if (placeTranslation.PlaceId == 0)
            {
                var newPlace = new Place();
                _context.Places.Add(newPlace);
                _context.SaveChanges();

                placeTranslation.PlaceId = newPlace.PlaceId;
            }
            var place= _context.Places
                .Where(p => p.PlaceId == placeTranslation.PlaceId)
                .Include(p=>p.PlaceTranslations)
                .FirstOrDefault();
            if(place is null)
            {
                return;
            }
            place.MainPlaceId = placeTranslation.Place.MainPlaceId;
            place.PlaceTypeId = placeTranslation.Place.PlaceTypeId;
            place.IsActive = placeTranslation.Place.IsActive;
            place.IsAvailableForTransfer = placeTranslation.Place.IsAvailableForTransfer;
            var existingTranslation = place.PlaceTranslations
                .FirstOrDefault(p => p.LanguageId == placeTranslation.LanguageId && p.PlaceId == placeTranslation.PlaceId);

            if (existingTranslation == null)
            {
                if (placeTranslation.Seo == null)
                {
                    placeTranslation.Seo = new Seo();
                }

                placeTranslation.Seo.LanguageId = placeTranslation.LanguageId;
                placeTranslation.Seo.SeoTypeId = SeoType.PlaceTranslation.GetHashCode();

                place.PlaceTranslations.Add(placeTranslation);
                _context.Entry(place).State = EntityState.Modified;
            }
            else
            {
                _context.Entry(existingTranslation).CurrentValues.SetValues(placeTranslation);
               
                _context.Entry(existingTranslation).State = EntityState.Modified;

                if (placeTranslation.Seo != null && existingTranslation.Seo != null)
                {
                    _context.Entry(existingTranslation.Seo).CurrentValues.SetValues(placeTranslation.Seo);
                }
            }

            _context.SaveChanges();

        }
    }
}

