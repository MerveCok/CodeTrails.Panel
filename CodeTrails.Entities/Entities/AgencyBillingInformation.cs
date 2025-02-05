namespace CodeTrails.Entities
{
    public class AgencyBillingInformation
    {
        public int AgencyId { get; set; }
        public string? CompanyName { get; set; }
        public string? CompanyAddress { get; set; }
        public string? TaxNumber { get; set; }
        public string? TaxOffice { get; set; }
        public virtual Agency Agency { get; set; }
    }
}
