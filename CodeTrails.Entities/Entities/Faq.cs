using System.Collections.Generic;

namespace CodeTrails.Entities
{
    public partial class Faq
    {
        public Faq()
        {
            FaqTranslations = new HashSet<FaqTranslation>();
        }

        public int FaqId { get; set; }
        public int? FaqCategoryId { get; set; }
        public virtual FaqCategory FaqCategory { get; set; }
        public virtual ICollection<FaqTranslation> FaqTranslations { get; set; }
    }
}
