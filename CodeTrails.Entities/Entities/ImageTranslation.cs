namespace CodeTrails.Entities
{
	public partial class ImageTranslation
    {
        public int ImageTranslationId { get; set; }
        public int ImageId { get; set; }
        public int LanguageId { get; set; }
        public string? Title { get; set; }
        public string? Description1 { get; set; }
        public string? Description2 { get; set; }   
        public string? Description3 { get; set; }
        public string? Link { get; set; }
        public virtual Image Image { get; set; }
    }
}
