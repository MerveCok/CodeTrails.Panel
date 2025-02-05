using CodeTrails.Core.Entities;
using CodeTrails.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.AccessControl;

namespace CodeTrails.Entities.TransferEntities
{
    public partial class Place : IEntity
    {
        public Place()
        {
            SubPlaces = new HashSet<Place>();
            PlaceTranslations = new HashSet<PlaceTranslation>();
        }
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PlaceId { get; set; } = 0;
        public bool IsActive { get; set; }
        public int? MainPlaceId { get; set; }
        public int? PageId { get; set; }
        public bool IsAvailableForTransfer { get; set; }
        public PlaceType PlaceTypeId { get; set; }
        public virtual ICollection<Place> SubPlaces { get; set; }
        public virtual Place MainPlace { get; set; }
        public virtual ICollection<PlaceTranslation> PlaceTranslations { get; set; }
        public virtual Page Page { get; set; }

    }
}
