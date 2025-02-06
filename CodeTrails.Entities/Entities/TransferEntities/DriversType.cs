using System.ComponentModel.DataAnnotations;


namespace CodeTrails.Entities.TransferEntities
{
    public class DriversType
    {
        [Key]
        public int TypeId { get; set; }
        public int TypeCode { get; set; }
        public string TypeName { get; set; }
        public int LanguageId { get; set; }
        public virtual Language langName { get; set; }
    }
}
