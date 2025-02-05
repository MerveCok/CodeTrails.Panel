using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace TravelSite.Components
{
	public class ReferanceViewComponent : ViewComponent
	{
		//private readonly BidyDbContext _context;

		//public LanguageViewComponent(BidyDbContext db)
		//{
		//	_context = db;
		//}

		public async Task<IViewComponentResult> InvokeAsync()
		{
			//return View("_LanguageComponentView", _context.SEO
			//		.Where(x => x.SeoTypeId == SeoType.HomeIndex.GetHashCode()).ToList());
			return View();
		}
	}
}
