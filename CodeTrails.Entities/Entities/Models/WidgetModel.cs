using System.Collections.Generic;

namespace CodeTrails.Entities.Models
{
    public class WidgetModel
    {
        public int WidgetId { get; set; }
        public string? Title { get; set; }
        public Dictionary<int, bool> TranslationArr { get; set; }
        public string? WidgetKey { get; set; }
    }
}
