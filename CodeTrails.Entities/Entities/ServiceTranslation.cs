using CodeTrails.Core.Entities;

namespace CodeTrails.Entities
{
	public class ServiceTranslation:IEntity
    {
        public int ServiceTranslationId { get; set; }
        public int ServiceId { get; set; }
        public int LanguageId { get; set; }
        public int SeoId { get; set; }
        public string? ServiceName { get; set; }
        public string? ServiceSummary { get; set; }
        public string? ServiceContent { get; set; }
        public virtual Service Service { get; set; }
        public virtual Language Language { get; set; }
        public virtual Seo Seo { get; set; }
    }
}
