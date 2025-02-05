using System.Collections.Generic;

namespace CodeTrails.Entities.Models
{
    public class FaqCategoryModel
    {
        public int FaqCategoryId { get; set; }
        public string? FaqCategoryName { get; set; }
        public int OrderId { get; set; }
        public Dictionary<int, bool> TranslationArr { get; set; }
    }
    public class FaqCategorySelectListModel
    {
        public int FaqCategoryId { get; set; }
        public string? FaqCategoryName { get; set; }
    }
}