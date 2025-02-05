using CodeTrails.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeTrails.Entities.TransferEntities
{
    public partial class VehicleTranslation:IEntity
    {
        public int VehicleTranslationId { get; set; }
        public int LanguageId { get; set; }
        public int VehicleId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public virtual Vehicle Vehicle { get; set; }
        public virtual Language Language { get; set; }
    }
}
