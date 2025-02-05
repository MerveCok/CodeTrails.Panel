using CodeTrails.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CodeTrails.Entities
{
	public class Service : IEntity
    {
		public Service()
		{
			ServiceTranslations = new HashSet<ServiceTranslation>();
		}
		[Required]
		public int ServiceId { get; set; }
		public bool IsActive { get; set; }
		public bool IsDeleteable { get; set; }
		[Required]
		public DateTime DateCreated { get; set; }
		public virtual ICollection<ServiceTranslation> ServiceTranslations { get; set; }
	}
}
