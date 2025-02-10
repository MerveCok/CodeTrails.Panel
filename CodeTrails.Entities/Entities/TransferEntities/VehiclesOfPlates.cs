using System.ComponentModel.DataAnnotations;
using CodeTrails.Core.Entities;


namespace CodeTrails.Entities.TransferEntities
{
    public partial class VehiclesOfPlates:IEntity
    {
        public int LisancePlateId { get; set; }
        public int VehicleId { get; set; }
        [StringLength(20)]
        public string? LisancePlate { get; set; }
        public virtual Vehicle Vehicle { get; set; }

        public string? UETDSVehicleId { get; set; }
    }
}
