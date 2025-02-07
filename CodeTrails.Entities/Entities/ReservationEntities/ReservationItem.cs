using CodeTrails.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace CodeTrails.Entities.ReservationEntities
{
    public class ReservationItem
    {
        public int ReservationItemId { get; set; }
        public int ReservationId { get; set; }
        [Required]
        public decimal SalePrice { get; set; }
        public decimal CustomerPrice { get; set; }
        public int SaleCurrencyId { get; set; }
        public int ProductTypeId { get; set; }
        public ReservationItemStatus Status { get; set; } = ReservationItemStatus.JustCreated;
        public virtual Reservation Reservation { get; set; }
        public virtual ReservationItemTransfer Transfer { get; set; }
        public virtual ReservationItemTour Tour { get; set; }
        public virtual Currency SaleCurrency { get; set; }
        public int NumberOfPassengers { get; set; }
        public int Adults { get; set; }
        public int Children { get; set; }
        public int Infants { get; set; }
        public virtual ReservationItemCost Cost { get; set; }

        public virtual ReservationItemSupplier Supplier { get; set; }
        public virtual ReservationItemCancellation Cancellation { get; set; }
        public int PaymentTypeId { get; set; }
        public virtual PaymentType PaymentType { get; set; }
        public bool UETDSStatus { get; set; } = false;//uetds post edildi mi?
        public string? UETDSRequest { get; set; }
        public string? UETDSResponse { get; set; } //post işlemi gerçekleşti ise ıd buraya kaydedilsin.
        public string? UETDSSeferReferansNo { get; set; }
        public string? UETDSPdfAddress { get; set; }
        public DateTime? UETDSPostDate { get; set; }
    }
}
