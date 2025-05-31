using System.ComponentModel.DataAnnotations;


namespace CodeTrails.Entities.TransferEntities
{
    public class UserTransferPriceList
    {
        public int UserTransferPriceListId { get; set; }

        public string UserId { get; set; }

        public int TransferPriceListId { get; set; }

        public int ComissionType { get; set; }

        public int ComissionRate { get; set; }

        public int ComissionAmount { get; set; }

        public virtual TransferPriceList TransferPriceList { get; set; }
    }
}
