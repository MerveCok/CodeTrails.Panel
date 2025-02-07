

namespace CodeTrails.Entities.ReservationEntities
{
    public class ReservationItemCancellation
    {
        public int ReservationItemId { get; set; }
        public string? CancellationMessage { get; set; }
        public virtual ReservationItem ReservationItem { get; set; }
    }
}
