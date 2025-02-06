using System.ComponentModel.DataAnnotations;


namespace CodeTrails.Entities.TransferEntities
{
    public class TransferPriceList
    {
        public int TransferPriceListId { get; set; }
        public int CurrencyId { get; set; }
        public DateTime SaleStartDate { get; set; }
        public DateTime SaleEndDate { get; set; }
        public DateTime OperationStartDate { get; set; }
        public DateTime OperationEndDate { get; set; }
        public int? SupplierId { get; set; }
        public virtual Currency Currency { get; set; }
        public virtual Agency Supplier { get; set; }
        public virtual ICollection<TransferPriceListTranslation> TransferPriceListTranslations { get; set; }
        public virtual ICollection<TransferPrice> TransferPrices { get; set; }
    }
}
