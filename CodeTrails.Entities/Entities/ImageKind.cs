using System.Collections.Generic;

namespace CodeTrails.Entities
{
    public partial class ImageKind
    {
        public ImageKind()
        {
            this.Images = new HashSet<Image>();
        }

        public int ImageKindId { get; set; }
        public string? ImageKindName { get; set; }=string.Empty;
        public string? ModuleId { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public string? PathFolder { get; set; } = string.Empty;
        public int ImageWidth { get; set; } = 0;
        public int ImageHeight { get; set; } = 0;
        public int ThumbWidth { get; set; } = 0;
        public int ThumbHeight { get; set; } = 0;
        public string? ModelName { get; set; } = string.Empty;
        public virtual ICollection<Image> Images { get; set; }
    }
}
