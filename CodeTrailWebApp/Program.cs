using CodeTrails;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Options;
using System.Globalization;
using CodeTrails.Entities;
using Microsoft.EntityFrameworkCore;
using CodeTrails.Business.Abstract;
using CodeTrails.Business.Concrete;
using CodeTrails.Core.Business;
using CodeTrails.Core.Languages;
using CodeTrails.Core.Languages.Seo;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.DataAccess.Concrete;
using CodeTrails.Languages;
using CodeTrailWebApp.Helpers;
using CodeTrailWebApp.Helpers.RoutingHelpers;
using CodeTrailWebApp.Services;
using CodeTrailWebApp.Services.LanguageService;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);
var keysFolder = Path.Combine(builder.Environment.ContentRootPath, "Keys");
builder.Services
    .AddDataProtection()
    .SetApplicationName("SharedCookieApp")
    .SetDefaultKeyLifetime(TimeSpan.FromDays(60))
    .PersistKeysToFileSystem(new DirectoryInfo(keysFolder));

builder.Services.Configure<CookiePolicyOptions>(options => { options.MinimumSameSitePolicy = SameSiteMode.None; });

// Configuration ve Environment'a eriþim saðlamak
builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));
builder.Services.AddSingleton(cfg => cfg.GetRequiredService<IOptions<AppSettings>>().Value);

builder.Services.AddMemoryCache();



builder.Services.ConfigureApplicationCookie(options =>
{
    // Cookie settings
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromDays(3);
    //options.LoginPath = Routes.Login;
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
    options.SlidingExpiration = true;
});

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// DbContext ve Identity Ayarlarý
builder.Services.AddDbContext<MerAppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DbEntities")));

// CORS Ayarlarý
builder.Services.AddCors(options =>
{
    options.AddPolicy("myClients", policy =>
    {
        policy.WithOrigins("https://localhost:44335")
            .SetIsOriginAllowedToAllowWildcardSubdomains()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddHttpContextAccessor();
builder.Services.ConfigureCustomRequestLocalizationOptions();
builder.Services.AddHttpContextAccessor();// HttpContextAccessor
builder.Services.AddSingleton<IConfigurationSettingsService, ConfigurationSettingsService>();
builder.Services.AddScoped<ICurrentRequestService, CurrentRequestService>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<ISeoManager, SeoManager>();
builder.Services.AddScoped<ISeoDal, EfSeoDal>();
builder.Services.AddScoped<IWidgetService, WidgetManager>();
builder.Services.AddScoped<IWidgetDal, EfWidgetDal>();
builder.Services.AddScoped<IActiveLanguageService, ActiveLanguageService>();
builder.Services.AddScoped<ILocalizationService, LocalizationManager>();
builder.Services.AddScoped<ILanguageService, LanguageService>();


//builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
//    {
//        options.User.RequireUniqueEmail = true;
//        options.Password.RequiredLength = 8;
//        options.SignIn.RequireConfirmedEmail = false;
//        options.SignIn.RequireConfirmedAccount = false;
//        options.SignIn.RequireConfirmedPhoneNumber = false;
//    })
//    .AddEntityFrameworkStores<CustomIdentityDbContext>()
//    .AddDefaultTokenProviders();
// Add services to the container.


builder.Services.AddControllersWithViews()
    .AddViewLocalization()
    .AddJsonOptions(o => o.JsonSerializerOptions.PropertyNamingPolicy = null);


// Razor Pages

builder.Services.AddLocalization(options => options.ResourcesPath = "");

var app = builder.Build();

// Configure the HTTP request pipeline.
// Middleware - Hata Yönetimi ve Yerelleþtirme
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
using (var scope = app.Services.CreateScope())
{
    var languageService = scope.ServiceProvider.GetRequiredService<ILanguageService>();
    var languages = languageService.GetLanguagesForAdministrators();

    var supportedCultures = languages
        .Select(x => new CultureInfo(x.LangCode))
        .ToArray();

    var defaultLangCode = languages.First().LangCode;
    var defaultRequestCulture = new RequestCulture(defaultLangCode);

    var options = new RequestLocalizationOptions
    {
        DefaultRequestCulture = defaultRequestCulture,
        SupportedCultures = supportedCultures,
        SupportedUICultures = supportedCultures
    };

    var cookieProvider = options.RequestCultureProviders
        .OfType<CookieRequestCultureProvider>()
        .First();

    cookieProvider.Options.DefaultRequestCulture = defaultRequestCulture;
    cookieProvider.CookieName = "LANGCODE";

    options.RequestCultureProviders.Clear();
    options.RequestCultureProviders.Add(cookieProvider);

    app.UseRequestLocalization(options);
}

app.UseCors("myClients");
app.UseHttpsRedirection();
app.UseStaticFiles();


app.UseAuthentication();
app.UseAuthorization();


//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}");
//app.UseEndpoints(endpoints =>
//{
//	var routeBuilder = new RouteBuilder(app);
//	routeBuilder.Routes.Add(new CustomRouter(routeBuilder.DefaultHandler, app));
//	var router = routeBuilder.Build();
//	endpoints.MapDynamicControllerRoute<CustomRouter>("{controller=Home}/{action=Index}/{id?}");

//	// Varsayýlan route ekleniyor
//	endpoints.MapControllerRoute(
//		name: "default",
//		pattern: "{controller=Home}/{action=Index}/{id?}");
//});

app.UseRouting();
app.UseMiddleware<CustomRoutingMiddleware>();
app.UseEndpoints(endpoints =>
{
	// MVC yapýlandýrmasý
	endpoints.MapControllerRoute(
		name: "default",
		pattern: "{controller=Home}/{action=Index}/{id?}");
});

app.Run();
