using System.ComponentModel.DataAnnotations.Schema;

namespace CodeTrails.Entities.ReservationEntities
{
    public class ReservationItemCost
    {
        public int ReservationItemId { get; set; }

        [Column(TypeName = "money")]
        public decimal CostPrice { get; set; }

        public int CostCurrencyId { get; set; }

        public virtual ReservationItem ReservationItem { get; set; }
    }
}
