
namespace CodeTrails.Entities
{
    public partial class FaqTranslation
    {
        public int FaqTranslationId { get; set; }
        public int LanguageId { get; set; }
        public int FaqId { get; set; }
        public string? FaqQuestion { get; set; }
        public string? FaqContent { get; set; }
        public virtual Faq Faq { get; set; }
        public virtual Language Language { get; set; }
    }
}
