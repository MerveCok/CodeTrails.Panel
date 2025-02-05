
namespace CodeTrails.Entities
{
    public partial class BlogCategoryTranslation
    {
        public int BlogCategoryTranslationId { get; set; }
        public int LanguageId { get; set; }
        public int BlogCategoryId { get; set; }
        public string? CategoryName { get; set; }
        public int SeoId { get; set; }
        public virtual BlogCategory BlogCategory { get; set; }
        public virtual Language Language { get; set; }
        public virtual Seo Seo { get; set; }
    }
}
