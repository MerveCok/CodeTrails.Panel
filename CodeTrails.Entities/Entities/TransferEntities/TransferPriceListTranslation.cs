using System.ComponentModel.DataAnnotations;


namespace CodeTrails.Entities.TransferEntities
{
    public class TransferPriceListTranslation
    {
        public int TransferPriceListTranslationId { get; set; }

        [Required]
        public int LanguageId { get; set; }

        [Required]
        public int TransferPriceListId { get; set; }

        [MaxLength(50)]
        public string? Name { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        public virtual TransferPriceList TransferPriceList { get; set; }

        public virtual Language Language { get; set; }
    }
}
