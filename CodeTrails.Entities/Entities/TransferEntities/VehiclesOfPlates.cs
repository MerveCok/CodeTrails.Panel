using System.ComponentModel.DataAnnotations;


namespace CodeTrails.Entities.TransferEntities
{
    public partial class VehiclesOfPlates
    {
        [Key]
        public int LisancePlateID { get; set; }
        public int VehicleId { get; set; }
        [StringLength(20)]
        public string LisancePlate { get; set; }
        public virtual Vehicle Vehicle { get; set; }

        public string UETDSVehicleId { get; set; }
    }
}
