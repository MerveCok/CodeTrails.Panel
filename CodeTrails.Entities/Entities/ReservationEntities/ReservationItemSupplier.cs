
using CodeTrails.Entities.Enums;

namespace CodeTrails.Entities.ReservationEntities
{
    public class ReservationItemSupplier
    {
        public int ReservationItemId { get; set; }

        public int SupplierId { get; set; }
        public ReservationItemSupplierStatus SupplierStatusId { get; set; }

        public virtual ReservationItem ReservationItem { get; set; }

        public int? PlateId { get; set; }
        public int? DriverId { get; set; }
    }
}
