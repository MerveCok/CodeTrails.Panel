using System.Collections.Generic;

namespace CodeTrails.Entities
{
    public class PaymentType
    {
        public int PaymentTypeId { get; set; }
        public bool IsActive { get; set; }
        public virtual ICollection<PaymentTypeTranslation> PaymentTypeTranslations { get; set; }
        public virtual ICollection<AgencyToPaymentType> AgencyToPaymentTypes { get; set; }
    }
}
