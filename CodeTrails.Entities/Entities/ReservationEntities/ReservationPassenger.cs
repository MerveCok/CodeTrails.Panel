using System.ComponentModel.DataAnnotations;

namespace CodeTrails.Entities.ReservationEntities
{
    public class ReservationPassenger
    {
        [Required]
        public int ReservationPassengerId { get; set; }

        [Required]
        public int ReservationId { get; set; }

        [MaxLength(50)]
        public string? Name { get; set; }

        [MaxLength(50)]
        public string? Surname { get; set; }
        public string? PassportNumber { get; set; }
        [MaxLength(5)]
        public string? Gender { get; set; }
        [MaxLength(5)]
        public string? Nationality { get; set; }
        [MaxLength(15)]
        public string? Phone { get; set; }
        [MaxLength(11)]
        public string? TCKN { get; set; }
        public virtual Reservation Reservation { get; set; }
    }
}
