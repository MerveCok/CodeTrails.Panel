using System;

namespace CodeTrails.Entities.Models
{
    public class ImageResource
    {
        public int ImageId { get; set; } = 0;
        public int ImageKindId { get; set; }
        public string? ImageFileName { get; set; }
        public string? ImageKindIdDelete { get; set; }
        public int? ModuleContentId { get; set; } = 0;
        public DateTime? UploadedDate { get; set; }
        public bool IsExternal { get; set; }
        public bool IsActive { get; set; }
        public int? OrderId { get; set; } = 0;
        public int ImageTranslationId { get; set; } = 0;
        public int LanguageId { get; set; }
        public string? Title { get; set; }
        public string? Description1 { get; set; }
        public string? Description2 { get; set; }
        public string? Description3 { get; set; }
        public string? Link { get; set; }
        public virtual ImageKind ImageKind { get; set; }
    }
}
