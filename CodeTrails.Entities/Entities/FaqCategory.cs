using System.Collections.Generic;

namespace CodeTrails.Entities
{
    public partial class FaqCategory
    {
        public FaqCategory()
        {
            FaqCategoryTranslations = new HashSet<FaqCategoryTranslation>();
            Faqs = new HashSet<Faq>();
        }

        public int FaqCategoryId { get; set; }
        public bool IsActive { get; set; }
        public int OrderId { get; set; }
        public virtual ICollection<FaqCategoryTranslation> FaqCategoryTranslations { get; set; }
        public virtual ICollection<Faq> Faqs { get; set; }
    }
}
