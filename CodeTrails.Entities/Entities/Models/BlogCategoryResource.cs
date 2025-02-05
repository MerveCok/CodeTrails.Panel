using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeTrails.Entities.Models
{
    public class BlogCategoryResource
    {
        public int BlogCategoryId { get; set; }
        public bool IsActive { get; set; }
        public int BlogCategoryTranslationId { get; set; }
        public int LanguageId { get; set; }
        public string? CategoryName { get; set; }
        public Seo Seo { get; set; }
        public int? MainBlogCategoryId { get; set; }
    }
    public class BlogCategorySelectDto
    {
        public int BlogCategoryId { get; set; }
        public string? CategoryName { get; set; }
    }
}
