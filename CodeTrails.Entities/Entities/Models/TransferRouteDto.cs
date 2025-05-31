using CodeTrails.Entities.TransferEntities;
using System.Collections.Generic;

namespace CodeTrails.Entities.Models
{
    public class TransferRouteDto
    {
        public int TransferRouteId { get; set; }
        public string FromPlaceName { get; set; }
        public string ToPlaceName { get; set; }
        public int FromPlaceId { get; set; }
        public int ToPlaceId { get; set; }
        public TransferPrice TransferPrice { get; set; }
    }
}