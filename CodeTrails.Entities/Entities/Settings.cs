using CodeTrails.Core.Entities;

namespace CodeTrails.Entities
{
    public class Settings : IEntity
    {
        public string? Section { get; set; }
        public string? Key { get; set; }
        public string? Value { get; set; }
    }
}