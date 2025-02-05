
using CodeTrails.Core.Entities;

namespace CodeTrails.Entities
{
    public partial class FaqCategoryTranslation
    {
        public int FaqCategoryTranslationId { get; set; }
        public int LanguageId { get; set; }
        public int FaqCategoryId { get; set; }
        public string? CategoryName { get; set; }
        public virtual FaqCategory FaqCategory { get; set; }
        public virtual Language Language { get; set; }
    }
}
