using CodeTrails.Entities.TransferEntities;
using System.Collections.Generic;

namespace CodeTrails.Entities.Models
{
    public class TransferPriceViewModel
    {
        public TransferPriceViewModel(List<TransferRoute> transferRoutes, List<Vehicle> vehicles, IQueryable<TransferPrice> transferPrices, int transferPriceListId)
        {
            TransferRoutes = transferRoutes;
            Vehicles = vehicles;
            TransferPrices = transferPrices;
            TransferPriceListId = transferPriceListId;
        }

        public List<TransferRoute> TransferRoutes { get; }

        public List<Vehicle> Vehicles { get; }

        public IQueryable<TransferPrice> TransferPrices { get; }

        public int TransferPriceListId { get; }
    }
}