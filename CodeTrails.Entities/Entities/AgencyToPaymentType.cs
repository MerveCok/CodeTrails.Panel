namespace CodeTrails.Entities
{
    public class AgencyToPaymentType
    {
        public int AgencyId { get; set; }
        public int PaymentTypeId { get; set; }
        public virtual Agency Agency { get; set; }
        public virtual PaymentType PaymentType { get; set; }
    }
}