using CodeTrails.Core.Entities;
using System.ComponentModel.DataAnnotations;


namespace CodeTrails.Entities.TransferEntities
{
    public class TransferRoute : IEntity
    {
        public int TransferRouteId { get; set; }
        public int FromPlaceId { get; set; }
        public int ToPlaceId { get; set; }
        public int? MainRouteId { get; set; }
        public int? ReturnRouteId { get; set; }
        public bool IsSyncronizedWithReturnRoute { get; set; }
        public decimal? DistanceInKm { get; set; }
        public int? DurationDay { get; set; }
        public int? DurationHour { get; set; }
        public int? DurationMinute { get; set; }
        public bool IsPopular { get; set; }
        public int? OrderId { get; set; }

        public virtual Place FromPlace { get; set; }
        public virtual Place ToPlace { get; set; }
    }
}
