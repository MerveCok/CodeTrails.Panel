using System.ComponentModel.DataAnnotations;

namespace CodeTrails.Entities.ReservationEntities
{
    public class ReservationWorkType
    {
        [Key]
        public int WorkTypeId { get; set; }
        [StringLength(50, MinimumLength = 3)]
        public string TypeName { get; set; }
        public int LanguageId { get; set; }
        public virtual Language langName { get; set; }
        public virtual ICollection<Reservation> Reservations { get; set; }
    }
}
