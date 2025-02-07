using CodeTrails.Core.Entities;
using System.ComponentModel.DataAnnotations;


namespace CodeTrails.Entities.TransferEntities
{
    public partial class VehicleOfDrivers:IEntity
    {
        public int DriverId { get; set; }
        public int TypeOfDriver { get; set; }
        [StringLength(10)]
        public string? Country { get; set; }
        [StringLength(30)]
        public string? TCKN { get; set; }
        [StringLength(50)]
        public string? Name { get; set; }
        [StringLength(50)]
        public string? Surname { get; set; }
        [StringLength(5)]
        public string? Gender { get; set; }
        [StringLength(20)]
        public string? Phone { get; set; }
        [StringLength(100)]
        public string? Address { get; set; }
        public virtual DriversType DriverTypeValue { get; set; }
        public string? UETDSDriverId { get; set; }
    }
}
