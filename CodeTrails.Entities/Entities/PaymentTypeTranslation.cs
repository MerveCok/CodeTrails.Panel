
namespace CodeTrails.Entities
{
    public class PaymentTypeTranslation
    {
        public int PaymentTypeTranslationId { get; set; }
        public int PaymentTypeId { get; set; }
        public int LanguageId { get; set; }
        public string? Name { get; set; }

        public virtual PaymentType PaymentType { get; set; }
        public virtual Language Language { get; set; }
    }
}
