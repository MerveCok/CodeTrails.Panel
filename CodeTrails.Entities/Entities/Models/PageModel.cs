using System.Collections.Generic;

namespace CodeTrails.Entities.Models
{
    public class PageModel
    {
        public int PageId { get; set; }
        public string? PageName { get; set; }
        public string? SeoTypeName { get; set; }
        public bool IsDeleteAble { get; set; }
        public Dictionary<int, bool> TranslationArr { get; set; }
    }
}