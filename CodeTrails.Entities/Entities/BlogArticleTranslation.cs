using System;

namespace CodeTrails.Entities
{
	public partial class BlogArticleTranslation
    {
        public int BlogArticleTranslationId { get; set; }
        public int LanguageId { get; set; }
        public int BlogArticleId { get; set; }
        public string? ArticleTitle { get; set; }
        public string? ArticleSummary { get; set; }
        public string? ArticleContent { get; set; }
        public int SeoId { get; set; }
        public DateTime DateCreated { get; set; }
        public virtual BlogArticle BlogArticle { get; set; }
        public virtual Language Language { get; set; }
        public virtual Seo Seo { get; set; }
    }
}
