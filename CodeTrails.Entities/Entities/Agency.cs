using System.Collections.Generic;

namespace CodeTrails.Entities
{
    public partial class Agency
    {
        public Agency()
        {
            AgencyToPaymentTypes = new List<AgencyToPaymentType>();
        }

        public int AgencyId { get; set; }
        public string? Name { get; set; }
        public bool IsActive { get; set; }
        public bool IsSupplier { get; set; }
        public virtual AgencyContactDetail AgencyContactDetails { get; set; }
        public virtual AgencyBillingInformation AgencyBillingInformation { get; set; }
        public virtual ICollection<AgencyToPaymentType> AgencyToPaymentTypes { get; set; }
    }
}
