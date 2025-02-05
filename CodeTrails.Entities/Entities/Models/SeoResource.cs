using System;
using System.Collections.Generic;
using System.Text;

namespace CodeTrails.Entities.Models
{
    public class SeoResource
    {
        public int SeoId { get; set; }
        public int SeoTypeId { get; set; }
        public string? Title { get; set; }
        public string? Keywords { get; set; }
        public string? Description { get; set; }
        public int? TableMainId { get; set; }
        public int? TableTranslationId { get; set; }
        public int LanguageId { get; set; }
        public string? Path { get; set; }
        public bool NoIndex { get; set; }
        public string? PathToRedirect{ get; set; }     
    }
}
