using AutoMapper;
using CodeTrails;
using CodeTrails.Admin.Services.LanguageService;
using CodeTrails.Business.Abstract;
using CodeTrails.Business.Abstract.Transfer;
using CodeTrails.Business.Concrete;
using CodeTrails.Business.Concrete.Transfer;
using CodeTrails.Business.Mapper;
using CodeTrails.Core.Languages;
using CodeTrails.Core.Languages.Seo;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.DataAccess.Abstract.Transfer;
using CodeTrails.DataAccess.Concrete;
using CodeTrails.DataAccess.Concrete.Transfer;
using CodeTrails.Entities;
using CodeTrails.Languages;
using CodeTrails.Models.Identity;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Globalization;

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

// DbContext ve Identity Ayarlarý
builder.Services.AddDbContext<MerAppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DbEntities")));

builder.Services.AddDbContext<CustomIdentityDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DbEntities")));

builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 8;
    options.SignIn.RequireConfirmedEmail = false;
    options.SignIn.RequireConfirmedAccount = false;
    options.SignIn.RequireConfirmedPhoneNumber = false;
})
    .AddEntityFrameworkStores<CustomIdentityDbContext>()
    .AddDefaultTokenProviders();
//builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options => options.SignIn.RequireConfirmedAccount = false)
//    .AddDefaultTokenProviders().AddEntityFrameworkStores<MerAppDbContext>();
builder.Services.Configure<IdentityOptions>(options =>
{
    // Password settings.
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 1;

    // Lockout settings.
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(0);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = false;

    // User settings.
    options.User.AllowedUserNameCharacters =
        "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
    options.User.RequireUniqueEmail = false;
});
builder.Services.AddSingleton<IConfigurationSettingsService, ConfigurationSettingsService>();
builder.Services.AddScoped<IActiveLanguageService, ActiveLanguageService>();
builder.Services.AddScoped<ISeoService, SeoService>();
builder.Services.AddScoped<ILanguageService, LanguageService>();
builder.Services.AddScoped<ILocalizationService, LocalizationManager>();
builder.Services.AddScoped<ISeoManager, SeoManager>();
builder.Services.AddScoped<ISeoDal, EfSeoDal>();
builder.Services.AddScoped<ISettingService, SettingManager>();
builder.Services.AddScoped<ISettingDal, EfSettingDal>();
builder.Services.AddScoped<IWidgetService, WidgetManager>();
builder.Services.AddScoped<IWidgetDal, EfWidgetDal>();
builder.Services.AddScoped<IImageService, ImageManager>();
builder.Services.AddScoped<IImageDal, EfImageDal>();
builder.Services.AddScoped<IPageService, PageManager>();
builder.Services.AddScoped<IPageDal, EfPageDal>();
builder.Services.AddScoped<IPlacesService, PlaceManager>();
builder.Services.AddScoped<IPlaceDal, EfPlaceDal>();
builder.Services.AddScoped<IServicesService, ServiceManager>();
builder.Services.AddScoped<IServiceDal, EfServiceDal>();
builder.Services.AddScoped<IFaqDal, EfFaqDal>();
builder.Services.AddScoped<IFaqService, FaqManager>();
builder.Services.AddScoped<IFaqCategoryService, FaqCategoryManager>();
builder.Services.AddScoped<IFaqCategoryDal, EfFaqCategoryDal>();
builder.Services.AddScoped<IBlogCategoryService, BlogCategoryManager>();
builder.Services.AddScoped<IBlogCategoryDal, EfBlogCategoryDal>();
builder.Services.AddScoped<IBlogArticleService, BlogArticleManager>();
builder.Services.AddScoped<IBlogArticleDal, EfBlogArticleDal>();
builder.Services.AddScoped<IAgencyService, AgencyManager>();
builder.Services.AddScoped<IAgencyDal, EfAgencyDal>();
builder.Services.AddScoped<IVehicleService, VehicleManager>();
builder.Services.AddScoped<IVehicleDal, EfVehicleDal>();
builder.Services.AddScoped<IVehiclesOfDriversService, VehicleOfDriversManager>();
builder.Services.AddScoped<IVehicleOfDriversDal, EfVehicleOfDriversDal>();
builder.Services.AddScoped<ICurrencyService, CurrencyManager>();
builder.Services.AddScoped<ICurrencyDal, EfCurrencyDal>();
builder.Services.AddScoped<ITransferPriceListService, TransferPriceListManager>();
builder.Services.AddScoped<ITransferPriceListDal, EfTransferPriceListDal>();
builder.Services.AddScoped<ITransferPriceService, TransferPriceManager>();
builder.Services.AddScoped<ITransferPriceDal, EfTransferPriceDal>();
builder.Services.AddScoped<ITransferRouteService, TransferRouteManager>();
builder.Services.AddScoped<ITransferRouteDal, EfTransferRouteDal>();
builder.Services.AddScoped<ITransferWorkTypesService, TransferWorkTypesManager>();
builder.Services.AddScoped<ITransferWorkTypesDal, EfTransferWorkTypesDal>();
builder.Services.AddScoped<IVehiclesOfPlatesService, VehiclesOfPlatesManager>();
builder.Services.AddScoped<IVehicleOfPlatesDal, EfVehicleOfPlatesDal>();

builder.Services.AddAuthentication();

// AutoMapper Konfigürasyonu
var mappingConfig = new MapperConfiguration(mc =>
{
    mc.AddProfile(new BlogCategoryMapper());
    mc.AddProfile(new BlogArticleMapper());
});
IMapper mapper = mappingConfig.CreateMapper();
builder.Services.AddSingleton(mapper);


builder.Services.AddControllersWithViews()
    .AddViewLocalization()
    .AddJsonOptions(o => o.JsonSerializerOptions.PropertyNamingPolicy = null);

builder.Services.AddHttpContextAccessor();

// Razor Pages
builder.Services.AddRazorPages();

builder.Services.AddLocalization(options => options.ResourcesPath = "");
var app = builder.Build();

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
// Localization
// Yerelleþtirme iþlemi burada uygulanýyor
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



// Diðer middleware'ler
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// Sonrasýnda ControllerRoute'lar veya baþka yönlendirmeler yapýlabilir
app.MapAreaControllerRoute(
    name: "Core",
    areaName: "Core",
    pattern: "Core/{controller=Home}/{action=Index}/{id?}");

app.MapAreaControllerRoute(
    name: "Estate",
    areaName: "Estate",
    pattern: "Estate/{controller=Home}/{action=Index}/{id?}");

app.MapAreaControllerRoute(
    name: "Cms",
    areaName: "Cms",
    pattern: "Cms/{controller=Home}/{action=Index}/{id?}");

app.MapAreaControllerRoute(
    name: "Transfer",
    areaName: "Transfer",
    pattern: "Transfer/{controller=Home}/{action=Index}/{id?}");

app.MapAreaControllerRoute(
    name: "Tour",
    areaName: "Tour",
    pattern: "Tour/{controller=Home}/{action=Index}/{id?}");

app.MapAreaControllerRoute(
    name: "Commerce",
    areaName: "Commerce",
    pattern: "Commerce/{controller=Home}/{action=Index}/{id?}");

// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
// Baþlatma
app.Run();
