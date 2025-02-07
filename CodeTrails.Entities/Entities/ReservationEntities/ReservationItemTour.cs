using System.ComponentModel.DataAnnotations;

namespace CodeTrails.Entities.ReservationEntities
{
    public class ReservationItemTour
    {
        public int ReservationItemId { get; set; }

        [Required]
        public int TourId { get; set; }

        [Required]
        public int TourRegionId { get; set; }
        public int? HotelRegionId { get; set; } = 0;

        [Required]
        public string? RegionName { get; set; }
        public string? HotelRegionName { get; set; } = string.Empty;
        public string? HotelName { get; set; } = string.Empty;

        [Required]
        public string? TourName { get; set; }

        [Required]
        public DateTime TourDate { get; set; }
        public DateTime PickupTime { get; set; } = DateTime.MinValue;

        [MaxLength(300)]
        public string? PickupAddressDetails { get; set; }

        public virtual ReservationItem ReservationItem { get; set; }

    }
}
