using CodeTrails.Entities.ModelConfigurations;
using CodeTrails.Entities.ReservationEntities;
using CodeTrails.Entities.TransferEntities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace CodeTrails.Entities
{
    public class MerAppDbContext : DbContext
    {

        public MerAppDbContext(DbContextOptions<MerAppDbContext> options)
          : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseLazyLoadingProxies();
        }
        public virtual DbSet<Language> Languages { get; set; }
        public virtual DbSet<Seo> Seo { get; set; }
        public virtual DbSet<Settings> Settings { get; set; }
        public virtual DbSet<Resource> Resources { get; set; }
        public virtual DbSet<ResourceTranslation> ResourceTranslations { get; set; }
        public virtual DbSet<Widget> Widgets { get; set; }
        public virtual DbSet<WidgetTranslation> WidgetTranslations { get; set; }
        public virtual DbSet<Page> Pages { get; set; }
        public virtual DbSet<PageTranslation> PageTranslations { get; set; }
        public virtual DbSet<Image> Images { get; set; }
        public virtual DbSet<ImageTranslation> ImageTranslations { get; set; }
        public virtual DbSet<ImageKind> ImageKinds { get; set; }
        public virtual DbSet<Service> Services { get; set; }
        public virtual DbSet<ServiceTranslation> ServiceTranslations { get; set; }
        public virtual DbSet<BlogArticle> BlogArticle { get; set; }
        public virtual DbSet<BlogArticleToBlogCategory> BlogArticleToBlogCategory { get; set; }
        public virtual DbSet<BlogArticleTranslation> BlogArticleTranslation { get; set; }
        public virtual DbSet<BlogCategory> BlogCategory { get; set; }
        public virtual DbSet<BlogCategoryTranslation> BlogCategoryTranslation { get; set; }
        public virtual DbSet<Faq> Faqs { get; set; }
        public virtual DbSet<FaqTranslation> FaqTranslations { get; set; }
        public virtual DbSet<FaqCategory> FaqCategories { get; set; }
        public virtual DbSet<FaqCategoryTranslation> FaqCategoryTranslations { get; set; }
        public virtual DbSet<Agency> Agencies { get; set; }
        public virtual DbSet<AgencyBillingInformation> AgencyBillingInformation { get; set; }
        public virtual DbSet<AgencyContactDetail> AgencyContactDetails { get; set; }
        public virtual DbSet<AgencyToPaymentType> AgencyPaymentTypes { get; set; }
        public virtual DbSet<AgencyToTourPriceList> AgencyToTourPriceLists { get; set; }
        public virtual DbSet<AgencyToTransferPriceList> AgencyToTransferPriceLists { get; set; }
        public virtual DbSet<PaymentType> PaymentTypes { get; set; }
        public virtual DbSet<PaymentTypeTranslation> PaymentTypeTranslations { get; set; }
        public virtual DbSet<Currency> Currencies { get; set; }
        public virtual DbSet<Place> Places { get; set; }
        public virtual DbSet<PlaceTranslation> PlaceTranslations { get; set; }
        public virtual DbSet<Vehicle> Vehicles { get; set; }
        public virtual DbSet<VehicleTranslation> VehicleTranslations { get; set; }
        public virtual DbSet<Reservation> Reservations { get; set; }
        public virtual DbSet<VehicleOfDrivers> VehiclesOfDrivers { get; set; }
        public virtual DbSet<DriversType> DriversType { get; set; }
        public virtual DbSet<TransferWorkType> TransferWorkTypes { get; set; }
        public virtual DbSet<VehiclesOfPlates> VehiclesOfPlates { get; set; }
        public virtual DbSet<TransferPriceList> TransferPriceLists { get; set; }
        public virtual DbSet<TransferPriceListTranslation> TransferPriceListTranslations { get; set; }
        public virtual DbSet<TransferRoute> TransferRoutes { get; set; }
        public virtual DbSet<TransferPrice> TransferPrices { get; set; }
        public virtual DbSet<ReservationItem> ReservationItems { get; set; }
        public virtual DbSet<ReservationItemTransfer> ReservationItemTransfers { get; set; }
        public virtual DbSet<ReservationItemCost> ReservationItemsCosts { get; set; }
        public virtual DbSet<ReservationItemTour> ReservationItemTours { get; set; }
        public virtual DbSet<ReservationItemSupplier> ReservationItemsSuppliers { get; set; }
        public virtual DbSet<ReservationPassenger> ReservationPassengers { get; set; }
        public virtual DbSet<ReservationItemCancellation> ReservationItemCancellations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.ApplyConfiguration(new SettingsConfiguration());
            modelBuilder.ApplyConfiguration(new LanguageConfiguration());
            modelBuilder.ApplyConfiguration(new ResourceConfiguration());
            modelBuilder.ApplyConfiguration(new ResourceTranslationConfiguration());
            modelBuilder.ApplyConfiguration(new WidgetConfiguration());
            modelBuilder.ApplyConfiguration(new WidgetTranslationConfiguration());
            modelBuilder.ApplyConfiguration(new PageConfiguration());
            modelBuilder.ApplyConfiguration(new PageTranslationConfiguration());
            modelBuilder.ApplyConfiguration(new ImageConfiguration());
            modelBuilder.ApplyConfiguration(new ImageTranslationConfiguration());
            modelBuilder.ApplyConfiguration(new ImageKindConfiguration());
            modelBuilder.ApplyConfiguration(new ServiceConfiguration());
            modelBuilder.ApplyConfiguration(new ServiceTranslationConfiguration());
            modelBuilder.ApplyConfiguration(new PlaceConfiguration());
            modelBuilder.ApplyConfiguration(new PlaceTranslationConfiguration());
            modelBuilder.ApplyConfiguration(new BlogArticleConfiguration());
            modelBuilder.ApplyConfiguration(new BlogArticleTranslationConfiguration());
            modelBuilder.ApplyConfiguration(new BlogCategoryConfiguration());
            modelBuilder.ApplyConfiguration(new BlogCategoryTranslationConfiguration());
            modelBuilder.ApplyConfiguration(new BlogArticleToBlogCategoryConfiguration());
            modelBuilder.ApplyConfiguration(new FaqCategoryConfiguration());
            modelBuilder.ApplyConfiguration(new FaqCategoryTranslationConfiguration());
            modelBuilder.ApplyConfiguration(new FaqConfiguration());
            modelBuilder.ApplyConfiguration(new FaqTranslationConfiguration());
            modelBuilder.ApplyConfiguration(new VehicleConfiguration());
            modelBuilder.ApplyConfiguration(new VehicleTranslationConfiguration());
            modelBuilder.ApplyConfiguration(new CurrencyConfiguration());
            modelBuilder.ApplyConfiguration(new AgencyConfiguration());
            modelBuilder.ApplyConfiguration(new AgencyBillingInformationConfiguration());
            modelBuilder.ApplyConfiguration(new AgencyContactDetailConfiguration());
            modelBuilder.ApplyConfiguration(new PaymentTypeConfiguration());
            modelBuilder.ApplyConfiguration(new PaymentTypeTranslationConfiguration());
            modelBuilder.ApplyConfiguration(new AgencyToPaymentTypeConfiguration());
            modelBuilder.ApplyConfiguration(new AgencyToTourPriceListConfiguration());
            modelBuilder.ApplyConfiguration(new AgencyToTransferPriceListConfiguration());
            modelBuilder.ApplyConfiguration(new VehicleOfDriversConfiguration());
            modelBuilder.ApplyConfiguration(new DriversTypeConfiguration());
            modelBuilder.ApplyConfiguration(new TransferWorkTypeConfiguration());
            modelBuilder.ApplyConfiguration(new VehiclesOfPlatesConfiguration());
            modelBuilder.ApplyConfiguration(new ReservationConfiguration());
            modelBuilder.ApplyConfiguration(new ReservationItemConfiguration());
            modelBuilder.ApplyConfiguration(new ReservationItemCancellationConfiguration());
            modelBuilder.ApplyConfiguration(new ReservationItemCostConfiguration());
            modelBuilder.ApplyConfiguration(new ReservationItemSupplierConfiguration());
            modelBuilder.ApplyConfiguration(new ReservationItemTourConfiguration());
            modelBuilder.ApplyConfiguration(new ReservationPassengerConfiguration());
            modelBuilder.ApplyConfiguration(new TransferPriceListTranslationConfiguration());
            modelBuilder.ApplyConfiguration(new ReservationItemTransferConfiguration());
            modelBuilder.ApplyConfiguration(new TransferRouteConfiguration());
            modelBuilder.ApplyConfiguration(new TransferPriceConfiguration());

            base.OnModelCreating(modelBuilder);
        }
    }
}
