namespace CodeTrails.Entities
{
    public partial class AgencyToTourPriceList
    {
        public int AgencyId { get; set; }
        public int TourPriceListId { get; set; }
        public int ComissionTypeId { get; set; }
        public int ComissionValue { get; set; }
        public virtual Agency Agency { get; set; }
        //public virtual TourPriceList TourPriceList { get; set; }
    }
}
