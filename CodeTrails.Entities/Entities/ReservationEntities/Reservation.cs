using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeTrails.Entities.ReservationEntities
{
    public class Reservation
    {
        public Reservation()
        {
            ReservationItems = new List<ReservationItem>();
        }
        public int ReservationId { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public Guid VoucherCode { get; set; }


        [StringLength(50, MinimumLength = 3)]
        public string? Name { get; set; }


        [StringLength(50, MinimumLength = 3)]
        public string? Surname { get; set; }

        //[Required]
        [Phone]
        [StringLength(15, MinimumLength = 10)]
        public string? Phone { get; set; }

        //[Required]

        [StringLength(50, MinimumLength = 7)]
        public string? Email { get; set; }
        public string? PassportNumber { get; set; } = string.Empty;
        public string? Nationality { get; set; } = string.Empty;

        [StringLength(500)]
        public string? GuestMessages { get; set; }
        public string? WelcomeSign { get; set; }

        [Required]
        public int LanguageId { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? ReservationDate { get; set; }

        public bool Confirmed { get; set; }

        public bool Completed { get; set; }

        [StringLength(500)]
        public string? AgencyMessages { get; set; }

        public string? SiteName { get; set; }

        public string? ReservationUrl { get; set; }

        [StringLength(50)]
        public string? CustomerIp { get; set; }
        [StringLength(50)]
        public string? ExternalReservationId { get; set; }
        [Required]
        public decimal Price { get; set; }
        public decimal CustomerPrice { get; set; }
        [Required]
        public Guid UserId { get; set; }

        public virtual ICollection<ReservationItem> ReservationItems { get; set; }

        [Required]
        public int AgencyId { get; set; }
        [Required]
        public int ReservationWorkTypeId { get; set; }

        public virtual Agency Agency { get; set; }
        public virtual Language Language { get; set; }

        public virtual ICollection<ReservationPassenger> Passengers { get; set; }
        public virtual TransferWorkType ReservationWorkType { get; set; }
    }
}
