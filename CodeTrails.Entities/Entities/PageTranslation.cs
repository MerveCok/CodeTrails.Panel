
using CodeTrails.Core.Entities;

namespace CodeTrails.Entities
{
    public partial class PageTranslation : IEntity
    {
        public int PageTranslationId { get; set; }
        public int PageId { get; set; }
        public int LanguageId { get; set; }
        public string? PageName { get; set; }
        public string? PageContent { get; set; }
        public int? SeoId { get; set; }
        public virtual Page Page { get; set; }
        public virtual Language Language { get; set; }
        public virtual Seo Seo { get; set; }
    }
}
