
namespace CodeTrails.Entities.Models
{
    public class PlacesModel
    {
        public int PlaceId { get; set; }
        public string? PlaceName { get; set; }
        public bool IsPopular { get; set; }
        public string? SeoTypeName { get; set; }
        public int? MainPlaceId { get; set; }
        public Dictionary<int, bool> TranslationArr { get; set; }
    }
}
