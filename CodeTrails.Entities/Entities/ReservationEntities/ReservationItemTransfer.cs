using CodeTrails.Entities.Enums;
using CodeTrails.Entities.TransferEntities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeTrails.Entities.ReservationEntities
{
    public class ReservationItemTransfer
    {
        public int ReservationItemId { get; set; }
        [Required]
        public int TransferId { get; set; }
        [Required]
        public int FromPlaceId { get; set; }
        [Required]
        public int ToPlaceId { get; set; }
        [Required]
        public int VehicleId { get; set; }
        [Column(TypeName = "smalldatetime")]
        public DateTime? MeetingDate { get; set; }
        [StringLength(150)]
        public string? FromAdressDetails { get; set; }
        [StringLength(150)]
        public string? ToAdressDetails { get; set; }
        [Required]
        public TransferDirection Direction { get; set; }
        [Column(TypeName = "smalldatetime")]
        public DateTime? FlightDate { get; set; }
        [StringLength(50)]
        public string? FlightComp { get; set; }
        [StringLength(50)]
        public string? FlightNumber { get; set; }
        public virtual ReservationItem ReservationItem { get; set; }
        public virtual Place FromPlace { get; set; }
        public virtual Place ToPlace { get; set; }
        public virtual Vehicle Vehicle { get; set; }
    }
}
