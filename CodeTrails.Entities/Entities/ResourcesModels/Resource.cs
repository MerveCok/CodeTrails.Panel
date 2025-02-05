using System.Collections.Generic;

namespace CodeTrails.Entities
{
    public class Resource
    {
        public Resource()
        {
            Translations = new List<ResourceTranslation>();
        }
        public int Id { get; set; }
        public string? Key { get; set; }
        public virtual List<ResourceTranslation> Translations { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
    }

    public class ResourceTranslation
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public virtual Resource TranslationMaster { get; set; }
        public int TranslationMasterId { get; set; }
        public int TranslatedLanguageId { get; set; }
    }
}
