using System.Collections.Generic;

namespace CodeTrails.Entities.Models
{
    public class BlogCategoryTranslationMatrix
    {
        public int BlogCategoryId { get; set; }
        public bool IsActive { get; set; }
        public string? CategoryName { get; set; }
        public string? SeoPath { get; set; }
        public List<int> LanguageIds { get; set; }
    }
}
