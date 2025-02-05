using CodeTrails.Core.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeTrails.Entities.TransferEntities
{
    public partial class PlaceTranslation : IEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PlaceTranslationId { get; set; }
        public int LanguageId { get; set; } = 0;
        public int PlaceId { get; set; } = 0;
        public int? SeoId { get; set; }
        public bool IsPopular { get; set; }
        public int? OrderId { get; set; }
        [StringLength(50)]
        public string? Name { get; set; }
        [StringLength(50)]
        public string? Url { get; set; }
        public virtual Place? Place { get; set; } 
        public virtual Language? Language { get; set; } 
        public string? UEDTSCountryCode { get; set; }
        public string? UEDTSCityCode { get; set; }
        public string? UEDTSDistrictCode { get; set; }
        public string? UEDTSAirportCode { get; set; }
        public string? PlaceContent { get; set; }
        public virtual Seo? Seo { get; set; }
    }
}
