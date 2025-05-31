using CodeTrails.Core.Entities;
using System.ComponentModel.DataAnnotations;

namespace CodeTrails.Entities.ReservationEntities
{
    public class TransferWorkType:IEntity
    {
        [Key]
        public int WorkTypeId { get; set; }
        [StringLength(50, MinimumLength = 3)]
        public string? TypeName { get; set; }
        public int LanguageId { get; set; }
        public virtual Language Language { get; set; }
        public virtual ICollection<Reservation> Reservations { get; set; }
    }
}
