using System.ComponentModel.DataAnnotations;
using CodeTrails.Core.Entities;

namespace CodeTrails.Entities.ReservationEntities
{
    public class TransferWorkType : IEntity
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
