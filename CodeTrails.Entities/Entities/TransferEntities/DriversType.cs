using System.ComponentModel.DataAnnotations;


namespace CodeTrails.Entities.TransferEntities
{
    public class DriversType
    {
        public int TypeId { get; set; }
        public int TypeCode { get; set; }
        public string? TypeName { get; set; }
        public int LanguageId { get; set; }
        public virtual Language Language { get; set; }
    }
}
