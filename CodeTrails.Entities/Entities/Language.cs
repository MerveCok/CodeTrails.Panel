using CodeTrails.Core.Entities;
using System.ComponentModel.DataAnnotations;


namespace CodeTrails.Entities
{
    public class Language : IEntity
    {
        [Key]
        public int LanguageId { get; set; }
        public string? LangCode { get; set; }
        public string? LangName { get; set; }
        public string? FlagPath { get; set; }
        public int OrderId { get; set; } = int.MaxValue;
        public bool IsActive { get; set; }
        public bool IsActiveForAdministrators { get; set; }
        public string? HomePath { get; set; }
    }
    public class Language1 : IEntity
    {
        public int LanguageId { get; set; }
        public string? LangCode { get; set; }
        public string? LangName { get; set; }
        public string? FlagPath { get; set; }
        public int OrderId { get; set; } = int.MaxValue;
        public bool IsActive { get; set; }
        public bool IsActiveForAdministrators { get; set; }
        public string? HomePath { get; set; }
    }
}
