using System.ComponentModel.DataAnnotations;


namespace CodeTrails.Entities.TransferEntities
{
    public class TransferPrice
    {
        public int TransferPriceId { get; set; }
        public int TransferPriceListId { get; set; }
        public int TransferRouteId { get; set; }
        public int VehicleId { get; set; }
        public decimal Price { get; set; }
        public int? Duration { get; set; }
        public virtual TransferPriceList TransferPriceList { get; set; }
        public virtual TransferRoute Route { get; set; }
        public virtual Vehicle Vehicle { get; set; }
    }
}
