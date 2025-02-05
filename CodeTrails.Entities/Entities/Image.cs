using System;
using System.Collections.Generic;

namespace CodeTrails.Entities
{
    public partial class Image
    {
        public int ImageId { get; set; }
        public int ImageKindId { get; set; }
        public string? ImageFileName { get; set; }
        public string? ImageKindIdDelete { get; set; }
        public int? ModuleContentId { get; set; }
        public DateTime? UploadedDate { get; set; }
        public bool IsExternal { get; set; }
        public bool IsActive { get; set; }
        public string? Title { get; set; }
        public string? Description1 { get; set; }
        public string? Description2 { get; set; }
        public int? OrderId { get; set; }
        public virtual ImageKind ImageKind { get; set; }

        public virtual ICollection<ImageTranslation> ImageTranslations { get; set; }
    }
}
