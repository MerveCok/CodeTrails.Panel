
namespace CodeTrails.Entities.Models
{
    public class LanguageModel
    {
        public string? Path { get; set; }
        public string? ImagePath { get; set; }
        public string? LanguageTitle { get; set; }
        public Language  Language { get; set; }
    }
}
