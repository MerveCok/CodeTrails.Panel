using System;
using System.Collections.Generic;
using System.Text;

namespace CodeTrails.Entities.Models
{
    public class BlogArticleTranslationMatrix
    {
        public int BlogArticleId { get; set; }
        public string? ArticleTitle { get; set; }
        public bool IsActive { get; set; }
        public List<int> LanguageIds { get; set; }
        public string? BlogCategoryName { get; set; }
    }
}
