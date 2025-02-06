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
        public virtual DbSet<VehicleOfDrivers> VehicleOfDrivers { get; set; }
        public virtual DbSet<DriversType> DriversType { get; set; }
        public virtual DbSet<ReservationWorkType> ReservationWorkTypes { get; set; }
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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.ApplyConfiguration(new SettingsConfiguration());
            modelBuilder.ApplyConfiguration(new LanguageConfiguration());
            modelBuilder.ApplyConfiguration(new ResourceConfiguration());
            modelBuilder.ApplyConfiguration(new ResourceTranslationConfiguration());
            modelBuilder.ApplyConfiguration(new WidgetConfiguration());
            modelBuilder.ApplyConfiguration(new WidgetTranslationConfiguration());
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
            modelBuilder.ApplyConfiguration(new PageTranslationConfiguration());


         
            modelBuilder.Entity<WidgetTranslation>()
                .Property(x => x.Title)
                .HasMaxLength(50);

            modelBuilder.Entity<WidgetTranslation>()
                .HasOne(x => x.Language)
                .WithMany()
                .HasForeignKey("LanguageId");

            modelBuilder.Entity<Page>()
               .ToTable("Pages")
               .HasMany(e => e.PageTranslations)
               .WithOne(e => e.Page)
               .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<PageTranslation>()
                .ToTable("PageTranslations")
                .HasOne(x => x.Language)
                .WithMany()
                .HasForeignKey("LanguageId");

            modelBuilder.Entity<PageTranslation>()
                .Property(x => x.PageName)
                .HasMaxLength(50);

            modelBuilder.Entity<PageTranslation>()
                .HasOne(x => x.Language)
                .WithMany()
                .HasForeignKey("LanguageId");

            modelBuilder.Entity<Image>()
                .ToTable("Images")
                .HasMany(x => x.ImageTranslations)
                .WithOne(x => x.Image);

            modelBuilder.Entity<ImageTranslation>()
                .ToTable("ImageTranslations");

            modelBuilder.Entity<ImageKind>()
                .ToTable("ImageKinds");

            modelBuilder.Entity<Service>()
                .ToTable("Services")
                .HasMany(e => e.ServiceTranslations)
                .WithOne(e => e.Service)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<ServiceTranslation>()
               .ToTable("ServiceTranslations")
               .HasOne(x => x.Language)
               .WithMany()
               .HasForeignKey("LanguageId");

            modelBuilder.Entity<Place>()
            .ToTable("Places")
            .HasKey(x => x.PlaceId);
            modelBuilder.Entity<Place>()
           .HasMany(p => p.PlaceTranslations)
            .WithOne(pt => pt.Place)
            .HasForeignKey(pt => pt.PlaceId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PlaceTranslation>()
             .ToTable("PlaceTranslations")
             .HasKey(x => x.PlaceTranslationId); ;

            modelBuilder.Entity<PlaceTranslation>()
             .HasOne(pt => pt.Language)
             .WithMany()
             .HasForeignKey(pt => pt.LanguageId);

            modelBuilder.Entity<BlogArticle>()
               .ToTable("BlogArticles")
               .HasMany(e => e.BlogArticleTranslations)
               .WithOne(e => e.BlogArticle)
               .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<BlogArticleTranslation>()
               .ToTable("BlogArticleTranslations")
               .HasOne(x => x.Language)
               .WithMany()
               .HasForeignKey("LanguageId");

            modelBuilder.Entity<BlogCategory>()
               .ToTable("BlogCategories")
               .HasMany(e => e.BlogArticles)
               .WithOne(e => e.BlogCategory)
               .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<BlogCategory>()
                .HasMany(e => e.BlogCategoryTranslations)
                .WithOne(e => e.BlogCategory)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<BlogCategoryTranslation>()
                .ToTable("BlogCategoryTranslations")
                .HasOne(x => x.Language)
                .WithMany()
                .HasForeignKey("LanguageId");

            modelBuilder.Entity<BlogCategoryTranslation>()
               .HasOne(x => x.Language)
               .WithMany()
               .HasForeignKey("LanguageId");

            modelBuilder.Entity<BlogCategoryTranslation>().Property(x => x.CategoryName).HasMaxLength(50).IsRequired();

            modelBuilder.Entity<BlogArticleToBlogCategory>()
                .ToTable("BlogArticleToBlogCategory")
                .HasKey(x => new { x.BlogArticleId, x.BlogCategoryId });

            modelBuilder.Entity<FaqCategory>()
               .ToTable("FaqCategories")
               .HasMany(e => e.FaqCategoryTranslations)
               .WithOne(e => e.FaqCategory)
               .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<FaqCategoryTranslation>()
                .ToTable("FaqCategoryTranslations")
                .HasOne(x => x.Language)
                .WithMany()
                .HasForeignKey("LanguageId");

            modelBuilder.Entity<FaqCategoryTranslation>().Property(x => x.CategoryName).HasMaxLength(50).IsRequired();

            modelBuilder.Entity<Faq>()
                .ToTable("Faqs")
                .HasMany(e => e.FaqTranslations)
                .WithOne(e => e.Faq)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<FaqTranslation>()
                .ToTable("FaqTranslations")
                .HasOne(x => x.Language)
                .WithMany()
                .HasForeignKey("LanguageId");
            modelBuilder.Entity<Vehicle>()
               .ToTable("Vehicles")
               .HasMany(e => e.VehicleTranslations)
               .WithOne(e => e.Vehicle)
               .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<VehicleTranslation>()
                .ToTable("VehicleTranslations")
                .HasOne(x => x.Language)
                .WithMany()
                .HasForeignKey("LanguageId");

            modelBuilder.Entity<VehicleTranslation>()
                .HasOne(x => x.Language)
                .WithMany()
                .HasForeignKey("LanguageId");
            modelBuilder.Entity<FaqTranslation>().Property(x => x.FaqQuestion).HasMaxLength(500);

            modelBuilder.Entity<Currency>().ToTable("Currencies")
               .HasKey(x => x.CurrencyId);
            modelBuilder.Entity<Currency>().Property(x => x.Name).HasMaxLength(50).IsRequired();
            modelBuilder.Entity<Currency>().Property(x => x.Icon).HasMaxLength(1);
            modelBuilder.Entity<Currency>().Property(x => x.Code).HasMaxLength(3).IsRequired();
            modelBuilder.Entity<Currency>().Property(x => x.IconCssClass).HasMaxLength(50);

            modelBuilder.Entity<Agency>().ToTable("Agencies");
            modelBuilder.Entity<Agency>().HasOne(x => x.AgencyBillingInformation).WithOne(x => x.Agency);
            modelBuilder.Entity<Agency>().HasOne(x => x.AgencyContactDetails).WithOne(x => x.Agency);

            modelBuilder.Entity<AgencyBillingInformation>()
               .ToTable("AgencyBillingInformations")
               .HasKey(x => x.AgencyId);
            modelBuilder.Entity<AgencyBillingInformation>().Property(x => x.CompanyName).HasMaxLength(100);
            modelBuilder.Entity<AgencyBillingInformation>().Property(x => x.CompanyAddress).HasMaxLength(500);
            modelBuilder.Entity<AgencyBillingInformation>().Property(x => x.TaxNumber).HasMaxLength(15);
            modelBuilder.Entity<AgencyBillingInformation>().Property(x => x.TaxOffice).HasMaxLength(150);

            modelBuilder.Entity<AgencyContactDetail>()
                .ToTable("AgencyContactDetails")
                .HasKey(x => x.AgencyId);
            modelBuilder.Entity<AgencyContactDetail>().Property(x => x.Email).HasMaxLength(100);
            modelBuilder.Entity<AgencyContactDetail>().Property(x => x.Address).HasMaxLength(500);
            modelBuilder.Entity<AgencyContactDetail>().Property(x => x.PhoneNumber).HasMaxLength(15);
            modelBuilder.Entity<AgencyContactDetail>().Property(x => x.MobilePhoneNumber).HasMaxLength(15);
            modelBuilder.Entity<AgencyContactDetail>().Property(x => x.OtherPublicDetails).HasMaxLength(1000);
            modelBuilder.Entity<AgencyContactDetail>().Property(x => x.OtherPrivateDetails).HasMaxLength(1000);

            modelBuilder.Entity<PaymentType>().ToTable("PaymentTypes");
            modelBuilder.Entity<PaymentTypeTranslation>().ToTable("PaymentTypeTranslations");
            modelBuilder.Entity<PaymentTypeTranslation>()
                .HasOne(x => x.Language)
                .WithMany()
                .HasForeignKey("LanguageId");

            modelBuilder.Entity<AgencyToPaymentType>()
               .ToTable("AgencyPaymentTypes")
               .HasKey(x => new { x.AgencyId, x.PaymentTypeId });

            modelBuilder.Entity<AgencyToPaymentType>()
                .HasOne(x => x.Agency)
                .WithMany(x => x.AgencyToPaymentTypes);

            modelBuilder.Entity<AgencyToPaymentType>()
                .HasOne(x => x.PaymentType)
                .WithMany(x => x.AgencyToPaymentTypes);

            modelBuilder.Entity<AgencyToTourPriceList>()
                .ToTable("AgencyToTourPriceLists")
                .HasKey(x => new { x.AgencyId, x.TourPriceListId });
            modelBuilder.Entity<AgencyToTransferPriceList>()
               .ToTable("AgencyToTransferPriceLists")
               .HasKey(x => new { x.AgencyId, x.TransferPriceListId });

            modelBuilder.Entity<VehicleOfDrivers>()
               .ToTable("VehicleOfDrivers")
               .HasOne(k => k.DriverTypeValue)
               .WithMany()
               .HasForeignKey("TypeOfDriver");
            modelBuilder.Entity<DriversType>()
                .ToTable("DriversType")
               .HasOne(x => x.langName)
               .WithMany()
               .HasForeignKey("LanguageId");
            modelBuilder.Entity<ReservationWorkType>()
               .ToTable("ReservationWorkTypes")
               .HasKey(x => new { x.WorkTypeId });
            modelBuilder.Entity<ReservationWorkType>()
               .HasOne(x => x.langName)
               .WithMany()
               .HasForeignKey("LanguageId");

            modelBuilder.Entity<VehiclesOfPlates>()
               .ToTable("VehiclesOfPlates")
                .HasOne(x => x.Vehicle)
                .WithMany()
                .HasForeignKey("VehicleId");
            modelBuilder.Entity<Reservation>()
               .ToTable("Reservations")
               .HasKey(x => x.ReservationId);
            modelBuilder.Entity<Reservation>()
              .Property(e => e.CustomerPrice)
              .HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Reservation>()
              .Property(e => e.Price)
              .HasColumnType("money");
            modelBuilder.Entity<Reservation>()
              .HasOne(x => x.Agency)
              .WithMany()
              .HasForeignKey(x => x.AgencyId);

            modelBuilder.Entity<ReservationItem>()
                .ToTable("ReservationItems")
                .HasKey(x => x.ReservationItemId);

            modelBuilder.Entity<ReservationItem>()
                .HasOne(x => x.Reservation)
                .WithMany(x => x.ReservationItems)
                .HasForeignKey("ReservationId");

            modelBuilder.Entity<ReservationItem>()
                .HasOne(x => x.SaleCurrency)
                .WithMany()
                .HasForeignKey("SaleCurrencyId");

            modelBuilder.Entity<ReservationItem>()
                .HasOne<ReservationItemTransfer>(x => x.Transfer)
                .WithOne(x => x.ReservationItem)
                .HasForeignKey<ReservationItemTransfer>(x => x.ReservationItemId);
            modelBuilder.Entity<ReservationItem>()
              .Property(e => e.CustomerPrice)
              .HasColumnType("decimal(18,2)");
            modelBuilder.Entity<ReservationItem>()
              .Property(e => e.SalePrice)
              .HasColumnType("money");
            modelBuilder.Entity<TransferRoute>().ToTable("TransferRoutes");
            modelBuilder.Entity<TransferRoute>().HasOne(x => x.FromPlace).WithMany().HasForeignKey("FromPlaceId");
            modelBuilder.Entity<TransferRoute>().HasOne(x => x.ToPlace).WithMany().HasForeignKey("ToPlaceId");
            modelBuilder.Entity<TransferRoute>()
               .Property(e => e.DistanceInKm)
               .HasColumnType("decimal(9,1)");
            modelBuilder.Entity<TransferPrice>().ToTable("TransferPrices");
            modelBuilder.Entity<TransferPrice>()
              .Property(e => e.Price)
              .HasColumnType("decimal(18,2)");


            modelBuilder.Entity<ReservationItemCancellation>().ToTable("ReservationItemCancellations")
                .HasKey(x => x.ReservationItemId);
            modelBuilder.Entity<ReservationItemCancellation>()
                .HasOne(x => x.ReservationItem)
                .WithOne(x => x.Cancellation);

            modelBuilder.Entity<ReservationItemTransfer>()
                .ToTable("ReservationItemTransfers")
                .HasKey(x => x.ReservationItemId);
            modelBuilder.Entity<ReservationItemTransfer>()
                .HasOne(x => x.ReservationItem)
                .WithOne(x => x.Transfer);
            modelBuilder.Entity<ReservationItemTransfer>().HasOne(x => x.FromPlace).WithMany()
                .HasForeignKey("FromPlaceId");
            modelBuilder.Entity<ReservationItemTransfer>().HasOne(x => x.ToPlace).WithMany()
                .HasForeignKey("ToPlaceId");

            modelBuilder.Entity<ReservationItemCost>()
                .ToTable("ReservationItemsCosts")
                .HasKey(x => x.ReservationItemId);

            modelBuilder.Entity<ReservationItemSupplier>()
                .ToTable("ReservationItemsSuppliers")
                .HasKey(x => x.ReservationItemId);

            modelBuilder.Entity<ReservationItemTour>()
                .ToTable("ReservationItemTours")
                .HasKey(x => x.ReservationItemId);
            modelBuilder.Entity<ReservationItemTour>().HasOne(x => x.ReservationItem)
                .WithOne(x => x.Tour);
            modelBuilder.Entity<ReservationPassenger>()
                .ToTable("ReservationPassengers");
            modelBuilder.Entity<ReservationPassenger>().HasOne(x => x.Reservation)
                .WithMany(x => x.Passengers);

            modelBuilder.Entity<TransferPriceListTranslation>()
                .ToTable("TransferPriceListTranslations")
                .HasOne(x => x.Language)
                .WithMany()
                .HasForeignKey("LanguageId");
            base.OnModelCreating(modelBuilder);
        }
    }
}
