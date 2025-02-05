using CodeTrails.Core.Entities;
using System.ComponentModel.DataAnnotations;

namespace CodeTrails.Entities
{
    public class Seo : IEntity
    {
        [Key]
        public int SeoId { get; set; }
        public int SeoTypeId { get; set; }
        //public SeoType SeoType { get; set; }
        public string? Title { get; set; }
        public string? Keywords { get; set; }
        public string? Description { get; set; }
        public int? TableMainId { get; set; }
        public int? TableTranslationId { get; set; }
        public int LanguageId { get; set; }
        public string? Path { get; set; }
        public bool IsCustomTitle { get; set; }=false;
        public bool IsCustomDescription { get; set; } = false;
        public string? RouteValues { get; set; }
        public bool NoIndex { get; set; }=false;
        public string? PathToRedirect { get; set; }
    }
}
