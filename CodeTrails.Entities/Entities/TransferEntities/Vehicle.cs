using CodeTrails.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeTrails.Entities.TransferEntities
{
    public class Vehicle:IEntity
    {
        public Vehicle()
        {
            VehicleTranslations = new HashSet<VehicleTranslation>();
        }

        public int VehicleId { get; set; }

        public int MinPerson { get; set; }

        public int MaxPerson { get; set; }

        public int SuitcaseCapacity { get; set; }
        public bool IsActive { get; set; }
        public virtual ICollection<VehicleTranslation> VehicleTranslations { get; set; }
    }
}
