using System.Collections.Generic;

namespace CodeTrails.Entities
{
    public partial class BlogArticle
    {
        public BlogArticle()
        {
            BlogArticleTranslations = new HashSet<BlogArticleTranslation>();
        }

        public int BlogArticleId { get; set; }
        public bool IsActive { get; set; }
        public int BlogCategoryId { get; set; }
        public virtual BlogCategory BlogCategory { get; set; }
        public virtual ICollection<BlogArticleTranslation> BlogArticleTranslations { get; set; }
        public virtual ICollection<BlogArticleToBlogCategory> ArticlesToCategories { get; set; }
    }
}
