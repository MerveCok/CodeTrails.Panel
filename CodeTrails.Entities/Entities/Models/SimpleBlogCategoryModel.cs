using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeTrails.Entities.Models
{
    public class SimpleBlogCategoryModel
    {
        public int BlogCategoryId { get; set; }
        public int? MainCategoryId { get; set; }
        public string? BlogCategoryName { get; set; }
        public Dictionary<int, bool> TranslationArr { get; set; }
    }
}
