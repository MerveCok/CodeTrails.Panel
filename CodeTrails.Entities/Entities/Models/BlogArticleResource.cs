using System;
using System.Collections.Generic;

namespace CodeTrails.Entities.Models
{
    public class BlogArticleResource
    {
        public int BlogArticleId { get; set; }
        public bool IsActive { get; set; }
        public int BlogCategoryId { get; set; }
        public int BlogArticleTranslationId { get; set; }
        public int LanguageId { get; set; }
        public string? ArticleTitle { get; set; }
        public string? ArticleSummary { get; set; }
        public string? ArticleContent { get; set; }
        public int SeoId { get; set; }
        public DateTime? DateCreated { get; set; }
        public virtual SeoResource Seo { get; set; }
        public IList<int> ArticlesToCategories { get; set; }
    }
}
