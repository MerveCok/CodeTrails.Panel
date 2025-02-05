using MerApp.Core.Languages;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Options;
using TravelSite;
using MerApp.Entities;
using Microsoft.EntityFrameworkCore;
using MerApp.Core.Languages.Seo;
using TravelAsst.Helpers.RoutingHelpers;
using AutoMapper;
using MerApp.Languages;
using MerApp.Business.Abstract;
using MerApp.Business.Concrete;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddCors(options =>
               options.AddPolicy("myClients", builder =>
               {
                   builder.WithOrigins("https://localhost:44382").SetIsOriginAllowedToAllowWildcardSubdomains()
                       .AllowAnyHeader()
                       .AllowAnyMethod();
               }));
builder.Services
    .AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(builder.Environment.ContentRootPath, "DataProtection")));

builder.Services.AddDbContext<MerAppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DbEntities"));
});
builder.Services.AddAuthentication();
builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));
builder.Services.AddSingleton(cfg => cfg.GetService<IOptions<AppSettings>>()?.Value);

var a = builder.Services.AddControllersWithViews();
a.AddMvcOptions(x =>
{
    x.EnableEndpointRouting = false;
});

var mappingConfig = new MapperConfiguration(mc =>
{
});
IMapper mapper = mappingConfig.CreateMapper();
builder.Services.AddSingleton(mapper);

builder.Services.AddHttpContextAccessor();

builder.Services.AddControllersWithViews();


builder.Services.AddScoped<IActiveLanguageService, ActiveLanguageService>();
builder.Services.AddScoped<ILocalizationService, LocalizationManager>();
builder.Services.AddScoped<ISeoService, SeoService>();
builder.Services.AddScoped<IConfigurationSettingsService, ConfigurationSettingsService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseCustomRoutingMiddleware();
app.UseRequestLocalization();

app.UseMvc(routes =>
{
    routes.Routes.Add(new CustomRouter(routes.DefaultHandler, app));

    routes.MapRoute(
        name: "default",
        template: "{controller=Main}/{action=Index}/{id?}");
});
app.Run();
