using CodeTrails.Core.Entities.Enums;
using CodeTrails.Entities;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace CodeTrailWebApp.Helpers.RoutingHelpers
{
	public class CustomRouter : IRouter
	{
		private readonly IRouter _defaultRouter;
		private readonly MerAppDbContext _dbContext;
		private readonly IMemoryCache _cache;

		public CustomRouter(IRouter defaultRouter, MerAppDbContext dbContext, IMemoryCache cache)
		{
			_defaultRouter = defaultRouter;
			_dbContext = dbContext;
			_cache = cache;
		}


		public VirtualPathData GetVirtualPath(VirtualPathContext context)
		{
			return _defaultRouter.GetVirtualPath(context);
		}


		public async Task RouteAsync(RouteContext routeContext)
		{
			var path = routeContext.HttpContext.Request.Path.Value;
			var cacheKey = $"SeoData_{path}";

			if (!_cache.TryGetValue(cacheKey, out Seo seo))
			{
				seo = await _dbContext.Seo
					.FirstOrDefaultAsync(x => x.Path == path);

				if (seo != null)
				{
					_cache.Set(cacheKey, seo, TimeSpan.FromMinutes(10)); // 10 dakika önbellekle
				}
			}

			if (seo != null)
			{
				if (!string.IsNullOrEmpty(seo.PathToRedirect))
				{
					routeContext.HttpContext.Response.Redirect(seo.PathToRedirect, true);
					return;
				}
				//SEO ile ilgili işlemi burada yapabilirsin(SEO yönlendirme)
				// Örneğin, SEO'ya göre doğru controller ve action'a yönlendirme
				routeContext.HttpContext.Items.Add("routeRecord", seo);
				switch (seo.SeoTypeId)
				{
					case (int)SeoType.HomeIndex:
						routeContext.RouteData.Values["controller"] = "Home";
						routeContext.RouteData.Values["action"] = "Index";
						routeContext.RouteData.Values["languageId"] = seo.LanguageId;
						break;
					case (int)SeoType.HomeContact:
						routeContext.RouteData.Values["controller"] = "Home";
						routeContext.RouteData.Values["action"] = "Contact";
						break;
					case (int)SeoType.PageTranslation:
						routeContext.RouteData.Values["controller"] = "Page";
						routeContext.RouteData.Values["action"] = "Index";
						routeContext.RouteData.Values["pageTranslationId"] = seo.TableTranslationId;
						break;
					case (int)SeoType.GetQuote:
						routeContext.RouteData.Values["controller"] = "Page";
						routeContext.RouteData.Values["action"] = "GetQuote";
						routeContext.RouteData.Values["pageTranslationId"] = seo.TableTranslationId;
						break;
					case (int)SeoType.ProductTranslation:
						routeContext.RouteData.Values["controller"] = "Product";
						routeContext.RouteData.Values["action"] = "Index";
						routeContext.RouteData.Values["productTranslationId"] = seo.TableTranslationId;
						break;
					case (int)SeoType.CategoryTranslation:
						routeContext.RouteData.Values["controller"] = "Category";
						routeContext.RouteData.Values["action"] = "Index";
						routeContext.RouteData.Values["categoryTranslationId"] = seo.TableTranslationId;
						break;
					//case (int)SeoType.CompanySubCategoryTranslation:
					//    routeContext.RouteData.Values["controller"] = "MemberShip";
					//    routeContext.RouteData.Values["action"] = "GetCompanyWithSubCategory";
					//    routeContext.RouteData.Values["companyTranslationId"] = seo.TableTranslationId;
					//    break;
					//case (int)SeoType.HistoricalPlaceSubCategoryTranslation:
					//    routeContext.RouteData.Values["controller"] = "HistoricalPlaces";
					//    routeContext.RouteData.Values["action"] = "GetHistoricalPlaceWithSubCategory";
					//    routeContext.RouteData.Values["HistoricalPlaceTranslationId"] = seo.TableTranslationId;
					//    break;
					//case (int)SeoType.HistoricalPlaceTranslation:
					//    routeContext.RouteData.Values["controller"] = "HistoricalPlaces";
					//    routeContext.RouteData.Values["action"] = "HistoricalPlaceDetail";
					//    routeContext.RouteData.Values["Id"] = seo.TableMainId;
					//    break;
					case (int)SeoType.BlogHome:
						routeContext.RouteData.Values["controller"] = "Blog";
						routeContext.RouteData.Values["action"] = "Index";
						routeContext.RouteData.Values["articleTranslationId"] = seo.TableTranslationId;
						break;
					case (int)SeoType.BlogArticleTranslation:
						routeContext.RouteData.Values["controller"] = "Blog";
						routeContext.RouteData.Values["action"] = "Article";
						routeContext.RouteData.Values["articleTranslationId"] = seo.TableTranslationId;
						break;
					case (int)SeoType.BlogCategoryTranslation:
						routeContext.RouteData.Values["controller"] = "Blog";
						routeContext.RouteData.Values["action"] = "Category";
						routeContext.RouteData.Values["blogCategoryId"] = seo.TableTranslationId;
						break;
					case (int)SeoType.ServicesPage:
						routeContext.RouteData.Values["controller"] = "AllServices";
						routeContext.RouteData.Values["action"] = "Index";
						break;
					case (int)SeoType.ServiceDetailPage:
						routeContext.RouteData.Values["controller"] = "AllServices";
						routeContext.RouteData.Values["action"] = "ServiceDetail";
						routeContext.RouteData.Values["serviceTranslationId"] = seo.TableTranslationId;
						routeContext.RouteData.Values["languageId"] = seo.LanguageId;
						break;
					case (int)SeoType.FaqIndex:
						routeContext.RouteData.Values["controller"] = "Faq";
						routeContext.RouteData.Values["action"] = "Index";
						routeContext.RouteData.Values["languageId"] = seo.LanguageId;
						routeContext.RouteData.Values["path"] = seo.Path;
						routeContext.RouteData.Values["title"] = seo.Title;
						break;
					case (int)SeoType.FaqItem:
						routeContext.RouteData.Values["controller"] = "Faq";
						routeContext.RouteData.Values["action"] = "Item";
						routeContext.RouteData.Values["faqTranslationId"] = seo.TableTranslationId;
						break;
					case (int)SeoType.TransferSearch:
						routeContext.RouteData.Values["controller"] = "TransferSearch";
						routeContext.RouteData.Values["action"] = "Index";
						break;
					case (int)SeoType.Companies:
						routeContext.RouteData.Values["controller"] = "Membership";
						routeContext.RouteData.Values["action"] = "IndexAllCompany";
						break;
					//case (int)SeoType.HistoricalPlaces:
					//    routeContext.RouteData.Values["controller"] = "HistoricalPlaces";
					//    routeContext.RouteData.Values["action"] = "HistoricalPlaces";
					//    break;
					//case (int)SeoType.PopularTour:
					//    routeContext.RouteData.Values["controller"] = "Tour";
					//    routeContext.RouteData.Values["action"] = "IndexByCoupon";
					//    routeContext.RouteData.Values["couponCode"] = seo.TableMainId;
					//    break;
					case (int)SeoType.TransferCreateReservation:
						routeContext.RouteData.Values["controller"] = "TransferReservation";
						routeContext.RouteData.Values["action"] = "CreateReservation";
						break;
					case (int)SeoType.TourSearch:
						routeContext.RouteData.Values["controller"] = "TourSearch";
						routeContext.RouteData.Values["action"] = "Index";
						break;
					//case (int)SeoType.HistoricalPlaceSearch:
					//    routeContext.RouteData.Values["controller"] = "HistoricalPlaces";
					//    routeContext.RouteData.Values["action"] = "HistoricalPlacesByFilter";
					//    break;
					case (int)SeoType.TourCategoryTranslation:
						routeContext.RouteData.Values["controller"] = "TourSearch";
						routeContext.RouteData.Values["action"] = "TourCategoryTranslation";
						break;
					case (int)SeoType.TourPrivateSearch:
						routeContext.RouteData.Values["controller"] = "TourSearch";
						routeContext.RouteData.Values["action"] = "TourPrivateSearch";
						break;
					case (int)SeoType.TourRegularSearch:
						routeContext.RouteData.Values["controller"] = "TourSearch";
						routeContext.RouteData.Values["action"] = "TourRegularSearch";
						break;
					case (int)SeoType.TourServiceTranslation:
						routeContext.RouteData.Values["controller"] = "TourSearch";
						routeContext.RouteData.Values["action"] = "TourServiceTranslation";
						break;
					case (int)SeoType.TourLanguageTranslation:
						routeContext.RouteData.Values["controller"] = "TourSearch";
						routeContext.RouteData.Values["action"] = "TourLanguageTranslation";
						break;
					case (int)SeoType.RegionTranslation:
						routeContext.RouteData.Values["controller"] = "Tour";
						routeContext.RouteData.Values["action"] = "IndexByRegion";
						routeContext.RouteData.Values["languageId"] = seo.LanguageId;
						routeContext.RouteData.Values["seoTitle"] = seo.Title;
						routeContext.RouteData.Values["regionId"] = seo.TableMainId;
						break;
					case (int)SeoType.TourIndex:
						routeContext.RouteData.Values["controller"] = "Tour";
						routeContext.RouteData.Values["action"] = "Index";
						routeContext.RouteData.Values["languageId"] = seo.LanguageId;
						routeContext.RouteData.Values["seoTitle"] = seo.Title;
						break;
					case (int)SeoType.TourTranslation:
						routeContext.RouteData.Values["controller"] = "Tour";
						routeContext.RouteData.Values["action"] = "TourDetail";
						routeContext.RouteData.Values["tourTranslationId"] = seo.TableTranslationId;
						break;
					case (int)SeoType.TourCreateReservation:
						routeContext.RouteData.Values["controller"] = "TourReservation";
						routeContext.RouteData.Values["action"] = "CreateReservation";
						break;
					case (int)SeoType.TransferReservationCompleted:
						routeContext.RouteData.Values["controller"] = "TransferReservation";
						routeContext.RouteData.Values["action"] = "ReservationCompleted";
						break;
					case (int)SeoType.VehicleTranslation:
						routeContext.RouteData.Values["controller"] = "Vehicle";
						routeContext.RouteData.Values["action"] = "Index";
						break;
					case (int)SeoType.CompanyCategoryTranslation:
						routeContext.RouteData.Values["controller"] = "MemberShip";
						routeContext.RouteData.Values["action"] = "GetCompanyWithCategory";
						routeContext.RouteData.Values["companyTranslationId"] = seo.TableTranslationId;
						break;
					//case (int)SeoType.HistoricalPlaceCategoryTranslation:
					//    routeContext.RouteData.Values["controller"] = "HistoricalPlaces";
					//    routeContext.RouteData.Values["action"] = "GetHistoricalPlaceWithCategory";
					//    break;
					//case (int)SeoType.HistoricalPlaceByRegion:
					//    routeContext.RouteData.Values["controller"] = "HistoricalPlaces";
					//    routeContext.RouteData.Values["action"] = "GetHistoricalPlaces";
					//    routeContext.RouteData.Values["regionId"] = seo.TableMainId;
					//    break;
					default:
						throw new ArgumentOutOfRangeException();
				}
				routeContext.RouteData.Values["title"] = seo.Title;
				routeContext.RouteData.Values["description"] = seo.Description;
				routeContext.RouteData.Values["noindex"] = seo.NoIndex;

				var language = await _dbContext.Languages
					.Where(x => x.LanguageId == seo.LanguageId)
					.Select(x => x.LangCode.ToLower())
					.FirstOrDefaultAsync();
				routeContext.HttpContext.Items["langCode"] = language ?? "en";
				await _defaultRouter.RouteAsync(routeContext);
			}
		}
	}
	//public class CustomRouter : DynamicRouteValueTransformer
	//{
	//	public override async ValueTask<RouteValueDictionary> TransformAsync(HttpContext httpContext, RouteValueDictionary values)
	//	{
	//		// SEO mantığını buraya taşı
	//		if (!httpContext.Items.TryGetValue("SeoRecord", out var seoObject) || seoObject is not Seo seo)
	//		{
	//			return values; // SEO kaydı yoksa varsayılan route değerlerini koru
	//		}

	//		switch (seo.SeoTypeId)
	//		{
	//			case (int)SeoType.HomeIndex:
	//				values["controller"] = "Home";
	//				values["action"] = "Index";
	//				values["languageId"] = seo.LanguageId;
	//				break;

	//			case (int)SeoType.HomeContact:
	//				values["controller"] = "Home";
	//				values["action"] = "Contact";
	//				break;

	//			case (int)SeoType.PageTranslation:
	//				values["controller"] = "Page";
	//				values["action"] = "Index";
	//				values["pageTranslationId"] = seo.TableTranslationId;
	//				break;

	//			case (int)SeoType.GetQuote:
	//				values["controller"] = "Page";
	//				values["action"] = "GetQuote";
	//				values["pageTranslationId"] = seo.TableTranslationId;
	//				break;

	//			case (int)SeoType.ProductTranslation:
	//				values["controller"] = "Product";
	//				values["action"] = "Index";
	//				values["productTranslationId"] = seo.TableTranslationId;
	//				break;

	//			case (int)SeoType.CategoryTranslation:
	//				values["controller"] = "Category";
	//				values["action"] = "Index";
	//				values["categoryTranslationId"] = seo.TableTranslationId;
	//				break;
	//			case (int)SeoType.BlogHome:
	//				values["controller"] = "Blog";
	//				values["action"] = "Index";
	//				values["articleTranslationId"] = seo.TableTranslationId;
	//				break;
	//			case (int)SeoType.BlogArticleTranslation:
	//				values["controller"] = "Blog";
	//				values["action"] = "Article";
	//				values["articleTranslationId"] = seo.TableTranslationId;
	//				break;
	//			case (int)SeoType.BlogCategoryTranslation:
	//				values["controller"] = "Blog";
	//				values["action"] = "Category";
	//				values["blogCategoryId"] = seo.TableTranslationId;
	//				break;
	//			case (int)SeoType.ServicesPage:
	//				values["controller"] = "AllServices";
	//				values["action"] = "Index";
	//				break;
	//			case (int)SeoType.ServiceDetailPage:
	//				values["controller"] = "AllServices";
	//				values["action"] = "ServiceDetail";
	//				values["serviceTranslationId"] = seo.TableTranslationId;
	//				values["languageId"] = seo.LanguageId;
	//				break;
	//			case (int)SeoType.FaqIndex:
	//				values["controller"] = "Faq";
	//				values["action"] = "Index";
	//				values["languageId"] = seo.LanguageId;
	//				values["path"] = seo.Path;
	//				values["title"] = seo.Title;
	//				break;
	//			case (int)SeoType.FaqItem:
	//				values["controller"] = "Faq";
	//				values["action"] = "Item";
	//				values["faqTranslationId"] = seo.TableTranslationId;
	//				break;
	//			case (int)SeoType.TransferSearch:
	//				values["controller"] = "TransferSearch";
	//				values["action"] = "Index";
	//				break;
	//			case (int)SeoType.Companies:
	//				values["controller"] = "Membership";
	//				values["action"] = "IndexAllCompany";
	//				break;
	//		}
	//		return values;
	//	}
	//}

	//public class CustomRouter : IRouter
 //   {
 //       private readonly IRouter _defaultRouter;
 //       private readonly IApplicationBuilder _app;

 //       public CustomRouter(IRouter defaultRouteHandler, IApplicationBuilder app)
 //       {
 //           _defaultRouter = defaultRouteHandler;
 //           _app = app;
 //       }

 //       public VirtualPathData GetVirtualPath(VirtualPathContext context)
 //       {
 //           return _defaultRouter.GetVirtualPath(context);
 //       }

 //       public async Task RouteAsync(RouteContext routeContext)
 //       {
 //           routeContext.HttpContext.Items.TryGetValue("SeoRecord", out var seoObject);
 //           var seo = (Seo)seoObject;
 //           if (seo != null)
 //           {
 //               switch (seo.SeoTypeId)
 //               {
 //                   case (int)SeoType.HomeIndex:
 //                       routeContext.RouteData.Values["controller"] = "Home";
 //                       routeContext.RouteData.Values["action"] = "Index";
 //                       routeContext.RouteData.Values["languageId"] = seo.LanguageId;
 //                       break;
 //                   case (int)SeoType.HomeContact:
 //                       routeContext.RouteData.Values["controller"] = "Home";
 //                       routeContext.RouteData.Values["action"] = "Contact";
 //                       break;
 //                   case (int)SeoType.PageTranslation:
 //                       routeContext.RouteData.Values["controller"] = "Page";
 //                       routeContext.RouteData.Values["action"] = "Index";
 //                       routeContext.RouteData.Values["pageTranslationId"] = seo.TableTranslationId;
 //                       break;
 //                   case (int)SeoType.GetQuote:
 //                       routeContext.RouteData.Values["controller"] = "Page";
 //                       routeContext.RouteData.Values["action"] = "GetQuote";
 //                       routeContext.RouteData.Values["pageTranslationId"] = seo.TableTranslationId;
 //                       break;
 //                   case (int)SeoType.ProductTranslation:
 //                       routeContext.RouteData.Values["controller"] = "Product";
 //                       routeContext.RouteData.Values["action"] = "Index";
 //                       routeContext.RouteData.Values["productTranslationId"] = seo.TableTranslationId;
 //                       break;
 //                   case (int)SeoType.CategoryTranslation:
 //                       routeContext.RouteData.Values["controller"] = "Category";
 //                       routeContext.RouteData.Values["action"] = "Index";
 //                       routeContext.RouteData.Values["categoryTranslationId"] = seo.TableTranslationId;
 //                       break;
 //                   //case (int)SeoType.CompanySubCategoryTranslation:
 //                   //    routeContext.RouteData.Values["controller"] = "MemberShip";
 //                   //    routeContext.RouteData.Values["action"] = "GetCompanyWithSubCategory";
 //                   //    routeContext.RouteData.Values["companyTranslationId"] = seo.TableTranslationId;
 //                   //    break;
 //                   //case (int)SeoType.HistoricalPlaceSubCategoryTranslation:
 //                   //    routeContext.RouteData.Values["controller"] = "HistoricalPlaces";
 //                   //    routeContext.RouteData.Values["action"] = "GetHistoricalPlaceWithSubCategory";
 //                   //    routeContext.RouteData.Values["HistoricalPlaceTranslationId"] = seo.TableTranslationId;
 //                   //    break;
 //                   //case (int)SeoType.HistoricalPlaceTranslation:
 //                   //    routeContext.RouteData.Values["controller"] = "HistoricalPlaces";
 //                   //    routeContext.RouteData.Values["action"] = "HistoricalPlaceDetail";
 //                   //    routeContext.RouteData.Values["Id"] = seo.TableMainId;
 //                   //    break;
 //                   case (int)SeoType.BlogHome:
 //                       routeContext.RouteData.Values["controller"] = "Blog";
 //                       routeContext.RouteData.Values["action"] = "Index";
 //                       routeContext.RouteData.Values["articleTranslationId"] = seo.TableTranslationId;
 //                       break;
 //                   case (int)SeoType.BlogArticleTranslation:
 //                       routeContext.RouteData.Values["controller"] = "Blog";
 //                       routeContext.RouteData.Values["action"] = "Article";
 //                       routeContext.RouteData.Values["articleTranslationId"] = seo.TableTranslationId;
 //                       break;
 //                   case (int)SeoType.BlogCategoryTranslation:
 //                       routeContext.RouteData.Values["controller"] = "Blog";
 //                       routeContext.RouteData.Values["action"] = "Category";
 //                       routeContext.RouteData.Values["blogCategoryId"] = seo.TableTranslationId;
 //                       break;
 //                   case (int)SeoType.ServicesPage:
 //                       routeContext.RouteData.Values["controller"] = "AllServices";
 //                       routeContext.RouteData.Values["action"] = "Index";
 //                       break;
 //                   case (int)SeoType.ServiceDetailPage:
 //                       routeContext.RouteData.Values["controller"] = "AllServices";
 //                       routeContext.RouteData.Values["action"] = "ServiceDetail";
 //                       routeContext.RouteData.Values["serviceTranslationId"] = seo.TableTranslationId;
 //                       routeContext.RouteData.Values["languageId"] = seo.LanguageId;
 //                       break;
 //                   case (int)SeoType.FaqIndex:
 //                       routeContext.RouteData.Values["controller"] = "Faq";
 //                       routeContext.RouteData.Values["action"] = "Index";
 //                       routeContext.RouteData.Values["languageId"] = seo.LanguageId;
 //                       routeContext.RouteData.Values["path"] = seo.Path;
 //                       routeContext.RouteData.Values["title"] = seo.Title;
 //                       break;
 //                   case (int)SeoType.FaqItem:
 //                       routeContext.RouteData.Values["controller"] = "Faq";
 //                       routeContext.RouteData.Values["action"] = "Item";
 //                       routeContext.RouteData.Values["faqTranslationId"] = seo.TableTranslationId;
 //                       break;
 //                   case (int)SeoType.TransferSearch:
 //                       routeContext.RouteData.Values["controller"] = "TransferSearch";
 //                       routeContext.RouteData.Values["action"] = "Index";
 //                       break;
 //                   case (int)SeoType.Companies:
 //                       routeContext.RouteData.Values["controller"] = "Membership";
 //                       routeContext.RouteData.Values["action"] = "IndexAllCompany";
 //                       break;
 //                   //case (int)SeoType.HistoricalPlaces:
 //                   //    routeContext.RouteData.Values["controller"] = "HistoricalPlaces";
 //                   //    routeContext.RouteData.Values["action"] = "HistoricalPlaces";
 //                   //    break;
 //                   //case (int)SeoType.PopularTour:
 //                   //    routeContext.RouteData.Values["controller"] = "Tour";
 //                   //    routeContext.RouteData.Values["action"] = "IndexByCoupon";
 //                   //    routeContext.RouteData.Values["couponCode"] = seo.TableMainId;
 //                   //    break;
 //                   case (int)SeoType.TransferCreateReservation:
 //                       routeContext.RouteData.Values["controller"] = "TransferReservation";
 //                       routeContext.RouteData.Values["action"] = "CreateReservation";
 //                       break;
 //                   case (int)SeoType.TourSearch:
 //                       routeContext.RouteData.Values["controller"] = "TourSearch";
 //                       routeContext.RouteData.Values["action"] = "Index";
 //                       break;
 //                   //case (int)SeoType.HistoricalPlaceSearch:
 //                   //    routeContext.RouteData.Values["controller"] = "HistoricalPlaces";
 //                   //    routeContext.RouteData.Values["action"] = "HistoricalPlacesByFilter";
 //                   //    break;
 //                   case (int)SeoType.TourCategoryTranslation:
 //                       routeContext.RouteData.Values["controller"] = "TourSearch";
 //                       routeContext.RouteData.Values["action"] = "TourCategoryTranslation";
 //                       break;
 //                   case (int)SeoType.TourPrivateSearch:
 //                       routeContext.RouteData.Values["controller"] = "TourSearch";
 //                       routeContext.RouteData.Values["action"] = "TourPrivateSearch";
 //                       break;
 //                   case (int)SeoType.TourRegularSearch:
 //                       routeContext.RouteData.Values["controller"] = "TourSearch";
 //                       routeContext.RouteData.Values["action"] = "TourRegularSearch";
 //                       break;
 //                   case (int)SeoType.TourServiceTranslation:
 //                       routeContext.RouteData.Values["controller"] = "TourSearch";
 //                       routeContext.RouteData.Values["action"] = "TourServiceTranslation";
 //                       break;
 //                   case (int)SeoType.TourLanguageTranslation:
 //                       routeContext.RouteData.Values["controller"] = "TourSearch";
 //                       routeContext.RouteData.Values["action"] = "TourLanguageTranslation";
 //                       break;
 //                   case (int)SeoType.RegionTranslation:
 //                       routeContext.RouteData.Values["controller"] = "Tour";
 //                       routeContext.RouteData.Values["action"] = "IndexByRegion";
 //                       routeContext.RouteData.Values["languageId"] = seo.LanguageId;
 //                       routeContext.RouteData.Values["seoTitle"] = seo.Title;
 //                       routeContext.RouteData.Values["regionId"] = seo.TableMainId;
 //                       break;
 //                   case (int)SeoType.TourIndex:
 //                       routeContext.RouteData.Values["controller"] = "Tour";
 //                       routeContext.RouteData.Values["action"] = "Index";
 //                       routeContext.RouteData.Values["languageId"] = seo.LanguageId;
 //                       routeContext.RouteData.Values["seoTitle"] = seo.Title;
 //                       break;
 //                   case (int)SeoType.TourTranslation:
 //                       routeContext.RouteData.Values["controller"] = "Tour";
 //                       routeContext.RouteData.Values["action"] = "TourDetail";
 //                       routeContext.RouteData.Values["tourTranslationId"] = seo.TableTranslationId;
 //                       break;
 //                   case (int)SeoType.TourCreateReservation:
 //                       routeContext.RouteData.Values["controller"] = "TourReservation";
 //                       routeContext.RouteData.Values["action"] = "CreateReservation";
 //                       break;
 //                   case (int)SeoType.TransferReservationCompleted:
 //                       routeContext.RouteData.Values["controller"] = "TransferReservation";
 //                       routeContext.RouteData.Values["action"] = "ReservationCompleted";
 //                       break;
 //                   case (int)SeoType.VehicleTranslation:
 //                       routeContext.RouteData.Values["controller"] = "Vehicle";
 //                       routeContext.RouteData.Values["action"] = "Index";
 //                       break;
 //                   case (int)SeoType.CompanyCategoryTranslation:
 //                       routeContext.RouteData.Values["controller"] = "MemberShip";
 //                       routeContext.RouteData.Values["action"] = "GetCompanyWithCategory";
 //                       routeContext.RouteData.Values["companyTranslationId"] = seo.TableTranslationId;
 //                       break;
 //                   //case (int)SeoType.HistoricalPlaceCategoryTranslation:
 //                   //    routeContext.RouteData.Values["controller"] = "HistoricalPlaces";
 //                   //    routeContext.RouteData.Values["action"] = "GetHistoricalPlaceWithCategory";
 //                   //    break;
 //                   //case (int)SeoType.HistoricalPlaceByRegion:
 //                   //    routeContext.RouteData.Values["controller"] = "HistoricalPlaces";
 //                   //    routeContext.RouteData.Values["action"] = "GetHistoricalPlaces";
 //                   //    routeContext.RouteData.Values["regionId"] = seo.TableMainId;
 //                   //    break;
 //                   default:
 //                       throw new ArgumentOutOfRangeException();
 //               }

 //               routeContext.RouteData.Values["title"] = seo.Title;
 //               routeContext.RouteData.Values["description"] = seo.Description;
 //               await _defaultRouter.RouteAsync(routeContext);
 //           }
 //       }
 //   }
}