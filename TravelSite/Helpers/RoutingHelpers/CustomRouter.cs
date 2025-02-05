
using MerApp.Entities;
using MerApp.Entities.Enums;

namespace TravelAsst.Helpers.RoutingHelpers
{
    public class CustomRouter : IRouter
    {
        private readonly IRouter _defaultRouter;
        private readonly IApplicationBuilder _app;

        public CustomRouter(IRouter defaultRouteHandler, IApplicationBuilder app)
        {
            _defaultRouter = defaultRouteHandler;
            _app = app;
        }

        public VirtualPathData GetVirtualPath(VirtualPathContext context)
        {
            return _defaultRouter.GetVirtualPath(context);
        }

        public async Task RouteAsync(RouteContext routeContext)
        {
            routeContext.HttpContext.Items.TryGetValue("SeoRecord", out var seoObject);
            var seo = (Seo)seoObject;
            if (seo != null)
            {
                switch (seo.SeoTypeId)
                {
                    case (int)SeoType.HomeIndex:
                        routeContext.RouteData.Values["controller"] = "Main";
                        routeContext.RouteData.Values["action"] = "Index";
                        routeContext.RouteData.Values["languageId"] = seo.LanguageId;
                        break;
                    case (int)SeoType.HomeContact:
                        routeContext.RouteData.Values["controller"] = "Home";
                        routeContext.RouteData.Values["action"] = "Contact";
                        break;
                    case (int)SeoType.HomeAbout:
                        routeContext.RouteData.Values["controller"] = "AboutUs";
                        routeContext.RouteData.Values["action"] = "Index";
                        routeContext.RouteData.Values["pageTranslationId"] = seo.TableTranslationId;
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
                    case (int)SeoType.TransferCreateReservation:
                        routeContext.RouteData.Values["controller"] = "TransferReservation";
                        routeContext.RouteData.Values["action"] = "CreateReservation";
                        break;
                    case (int)SeoType.TourSearch:
                        routeContext.RouteData.Values["controller"] = "TourSearch";
                        routeContext.RouteData.Values["action"] = "Index";
                        break;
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
                        routeContext.RouteData.Values["controller"] = "TourSearch";
                        routeContext.RouteData.Values["action"] = "TourRegionTranslation";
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
                    default:
                        throw new ArgumentOutOfRangeException();
                }

                routeContext.RouteData.Values["title"] = seo.Title;
                routeContext.RouteData.Values["description"] = seo.Description;
                await _defaultRouter.RouteAsync(routeContext);
            }
        }
    }
}