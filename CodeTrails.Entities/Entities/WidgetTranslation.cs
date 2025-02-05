using CodeTrails.Core.Entities;

namespace CodeTrails.Entities
{
    public partial class WidgetTranslation : IEntity
    {
        public int WidgetTranslationId { get; set; }
        public int WidgetId { get; set; }
        public int LanguageId { get; set; }
        public string? Title { get; set; }
        public string? WidgetContent { get; set; }
        public virtual Widget Widget { get; set; }
        public virtual Language Language { get; set; }
    }
}
