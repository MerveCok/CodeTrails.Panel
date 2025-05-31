using CodeTrails.Entities;
using Microsoft.AspNetCore.Localization;
using System.Globalization;

namespace CodeTrailWebApp.Helpers
{
	public static class ServicesConfiguration
    {
        public static void ConfigureCustomRequestLocalizationOptions(this IServiceCollection services)
        {
            services.Configure<RequestLocalizationOptions>(options =>
            {
                var defaultRequestCulture = new RequestCulture(culture: "en", uiCulture: "en");

                var supportedCultures = new[]
                {
                    new CultureInfo("tr"),
                    new CultureInfo("en"),
                    new CultureInfo("de"),
                };
                options.DefaultRequestCulture = defaultRequestCulture;
                options.SupportedCultures = supportedCultures;
                options.SupportedUICultures = supportedCultures;
                options.RequestCultureProviders.Clear();
                options.AddInitialRequestCultureProvider(new CustomRequestCultureProvider(async context =>
                {
                    context.Items.TryGetValue("SeoRecord", out var seoObject);
                    context.Items.TryGetValue("LangCode", out var langCodeObject);
                    if (seoObject != null && langCodeObject != null)
                    {
                        var seo = (Seo)seoObject;
                        var langCode = langCodeObject.ToString();
                        if (seo != null && langCode != null)
                        {
                            // My custom request culture logic
                            return new ProviderCultureResult(langCode);
                        }
                    }

                    return new ProviderCultureResult("tr");
                }));
            });
        }
    }
}
