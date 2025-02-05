using CodeTrails.Core.Entities;
using System.Collections.Generic;

namespace CodeTrails.Entities
{
    public partial class BlogCategory:IEntity
    {
        public BlogCategory()
        {
            BlogArticles = new HashSet<BlogArticle>();
            BlogCategoryTranslations = new HashSet<BlogCategoryTranslation>();
            ArticlesToCategories = new HashSet<BlogArticleToBlogCategory>();
        }

        public int BlogCategoryId { get; set; }
        public int? MainBlogCategoryId { get; set; }
        public bool IsActive { get; set; }
        public virtual BlogCategory MainBlogCategory { get; set; }
        public virtual ICollection<BlogArticle> BlogArticles { get; set; }
        public virtual ICollection<BlogCategoryTranslation> BlogCategoryTranslations { get; set; }
        public virtual ICollection<BlogArticleToBlogCategory> ArticlesToCategories { get; set; }
    }
}
