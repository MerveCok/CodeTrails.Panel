using System;
using System.Collections.Generic;
using System.Text;

namespace CodeTrails.Entities.Models
{
    public class ImageTranslationMatrix
    {
        public int ImageId { get; set; }
        public string? ImageFileName { get; set; }
        public DateTime? UploadedDate { get; set; }
        public bool IsExternal { get; set; }
        public bool IsActive { get; set; }
        public int? OrderId { get; set; }
        public List<int> LanguageIds { get; set; }
    }
}
