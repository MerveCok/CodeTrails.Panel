using CodeTrails.Core.Entities;
using System.Collections.Generic;

namespace CodeTrails.Entities
{
    public partial class Widget:IEntity
    {
        public Widget()
        {
            WidgetTranslations = new HashSet<WidgetTranslation>();
        }

        public int WidgetId { get; set; }
        public string? WidgetKey { get; set; }
        public virtual ICollection<WidgetTranslation> WidgetTranslations { get; set; }
    }
}
