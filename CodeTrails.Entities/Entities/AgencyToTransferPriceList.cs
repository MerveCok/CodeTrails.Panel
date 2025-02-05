
namespace CodeTrails.Entities
{
    public class AgencyToTransferPriceList
    {
        public int AgencyId { get; set; }
        public int TransferPriceListId { get; set; }
        public int ComissionTypeId { get; set; }
        public int ComissionValue { get; set; }
        public virtual Agency Agency { get; set; }
       // public virtual TransferPriceList TransferPriceList { get; set; }
    }
}
