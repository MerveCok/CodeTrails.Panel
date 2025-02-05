using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CodeTrails.Models
{
	public class ServicesModel
	{
		public int ServiceId { get; set; }
		public int SeoId { get; set; }
		public bool IsDeleteAble { get; set; }
		public string? ServiceName { get; set; }
		public Dictionary<int, bool> TranslationArr { get; set; }
	}
}
