using CodeTrails.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CodeTrails.Entities
{
    public partial class Page : IEntity
    {
        public Page()
        {
            PageTranslations = new HashSet<PageTranslation>();
        }
        [Key]
        public int PageId { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleteAble { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateUpdated { get; set; }
        public virtual ICollection<PageTranslation> PageTranslations { get; set; }
        
    }
}
