
namespace CodeTrails.Entities.Models
{
    public class VehicleModel
    {
        public int VehicleId { get; set; }
        public int MinPerson { get; set; }
        public int MaxPerson { get; set; }
        public string? Picture { get; set; }
        public int SuitcaseCapacity { get; set; }
        public string? Name { get; set; }
        public Dictionary<int, bool> TranslationArr { get; set; }
    }
}
