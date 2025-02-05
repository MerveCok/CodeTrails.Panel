using System.Collections.Generic;

namespace CodeTrails.Entities.Models
{
    public class FaqModel
    {
        public int FaqId { get; set; }
        public string? FaqCategoryName { get; set; }
        public string? FaqQuestion { get; set; }
        public Dictionary<int, bool> TranslationArr { get; set; }
    }
}