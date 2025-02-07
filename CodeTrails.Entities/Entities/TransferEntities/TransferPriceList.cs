using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace CodeTrails.Entities.TransferEntities
{
    public class TransferPriceList
    {
        public int TransferPriceListId { get; set; }
        public int CurrencyId { get; set; }
        [Column(TypeName = "smalldatetime")]
        public DateTime SaleStartDate { get; set; }
        [Column(TypeName = "smalldatetime")]
        public DateTime SaleEndDate { get; set; }
        [Column(TypeName = "smalldatetime")]
        public DateTime OperationStartDate { get; set; }
        [Column(TypeName = "smalldatetime")]
        public DateTime OperationEndDate { get; set; }
        public int? AgencyId { get; set; }
        public virtual Currency Currency { get; set; }
        public virtual Agency Agency { get; set; }
        public virtual ICollection<TransferPriceListTranslation> TransferPriceListTranslations { get; set; }
        public virtual ICollection<TransferPrice> TransferPrices { get; set; }
    }
}
