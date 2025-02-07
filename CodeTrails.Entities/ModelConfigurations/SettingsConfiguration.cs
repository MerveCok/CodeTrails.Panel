using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using CodeTrails.Entities.TransferEntities;
using CodeTrails.Entities.ReservationEntities;

namespace CodeTrails.Entities.ModelConfigurations
{
    public class SettingsConfiguration : IEntityTypeConfiguration<Settings>
    {
        public void Configure(EntityTypeBuilder<Settings> builder)
        {
            builder.ToTable("Settings")
                   .HasKey(x => new { x.Section, x.Key });
        }
    }
    public class LanguageConfiguration : IEntityTypeConfiguration<Language>
    {
        public void Configure(EntityTypeBuilder<Language> builder)
        {
            builder.ToTable("Languages")
                   .HasKey(x => x.LanguageId);
        }
    }

    public class ResourceConfiguration : IEntityTypeConfiguration<Resource>
    {
        public void Configure(EntityTypeBuilder<Resource> builder)
        {
            builder.ToTable("Resources").HasKey(k => k.Id);
            builder.HasMany(x => x.Translations)
            .WithOne(x => x.TranslationMaster)
            .HasForeignKey(x => x.TranslationMasterId);
        }
    }

    public class ResourceTranslationConfiguration : IEntityTypeConfiguration<ResourceTranslation>
    {
        public void Configure(EntityTypeBuilder<ResourceTranslation> builder)
        {
            builder.ToTable("ResourceTranslations").HasKey(x => x.Id);
        }
    }

    public class WidgetConfiguration : IEntityTypeConfiguration<Widget>
    {
        public void Configure(EntityTypeBuilder<Widget> builder)
        {
            builder.ToTable("Widgets").HasKey(k => k.WidgetId);
            builder
                   .HasMany(e => e.WidgetTranslations)
                   .WithOne(e => e.Widget)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }

    public class WidgetTranslationConfiguration : IEntityTypeConfiguration<WidgetTranslation>
    {
        public void Configure(EntityTypeBuilder<WidgetTranslation> builder)
        {
            builder.ToTable("WidgetTranslations").HasKey(k => k.WidgetTranslationId);
            builder.HasOne(x => x.Language)
                   .WithMany()
                   .HasForeignKey("LanguageId");

            builder.Property(x => x.Title)
                   .HasMaxLength(50);
        }
    }
    public class PageConfiguration : IEntityTypeConfiguration<Page>
    {
        public void Configure(EntityTypeBuilder<Page> builder)
        {
            builder.ToTable("Pages").HasKey(k => k.PageId);
            builder
                   .HasMany(e => e.PageTranslations)
                   .WithOne(e => e.Page)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
    public class PageTranslationConfiguration : IEntityTypeConfiguration<PageTranslation>
    {
        public void Configure(EntityTypeBuilder<PageTranslation> builder)
        {
            builder.ToTable("PageTranslations").HasKey(k => k.PageTranslationId);
            builder.HasOne(x => x.Language)
                   .WithMany()
                   .HasForeignKey("LanguageId");

            builder.Property(x => x.PageName)
                   .HasMaxLength(50);
        }
    }
    public class ImageConfiguration : IEntityTypeConfiguration<Image>
    {
        public void Configure(EntityTypeBuilder<Image> builder)
        {
            builder.ToTable("Images").HasKey(k => k.ImageId);
            builder.HasMany(x => x.ImageTranslations)
                   .WithOne(x => x.Image)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }

    public class ImageTranslationConfiguration : IEntityTypeConfiguration<ImageTranslation>
    {
        public void Configure(EntityTypeBuilder<ImageTranslation> builder)
        {
            builder.ToTable("ImageTranslations").HasKey(k => k.ImageTranslationId);
        }
    }

    public class ImageKindConfiguration : IEntityTypeConfiguration<ImageKind>
    {
        public void Configure(EntityTypeBuilder<ImageKind> builder)
        {
            builder.ToTable("ImageKinds").HasKey(k => k.ImageKindId);
        }
    }

    public class ServiceConfiguration : IEntityTypeConfiguration<Service>
    {
        public void Configure(EntityTypeBuilder<Service> builder)
        {
            builder.ToTable("Services").HasKey(k => k.ServiceId);
            builder.HasMany(e => e.ServiceTranslations)
                   .WithOne(e => e.Service)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }

    public class ServiceTranslationConfiguration : IEntityTypeConfiguration<ServiceTranslation>
    {
        public void Configure(EntityTypeBuilder<ServiceTranslation> builder)
        {
            builder.ToTable("ServiceTranslations").HasKey(k => k.ServiceTranslationId);
            builder.HasOne(x => x.Language)
                   .WithMany()
                   .HasForeignKey("LanguageId");
        }
    }

    public class PlaceConfiguration : IEntityTypeConfiguration<Place>
    {
        public void Configure(EntityTypeBuilder<Place> builder)
        {
            builder.ToTable("Places");
            builder.HasKey(x => x.PlaceId);
            builder.HasMany(p => p.PlaceTranslations)
                   .WithOne(pt => pt.Place)
                   .HasForeignKey(pt => pt.PlaceId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class PlaceTranslationConfiguration : IEntityTypeConfiguration<PlaceTranslation>
    {
        public void Configure(EntityTypeBuilder<PlaceTranslation> builder)
        {
            builder.ToTable("PlaceTranslations");
            builder.HasKey(x => x.PlaceTranslationId);
            builder.HasOne(pt => pt.Language)
                   .WithMany()
                   .HasForeignKey(pt => pt.LanguageId);
        }
    }

    public class BlogArticleConfiguration : IEntityTypeConfiguration<BlogArticle>
    {
        public void Configure(EntityTypeBuilder<BlogArticle> builder)
        {
            builder.ToTable("BlogArticles").HasKey(k => k.BlogArticleId);
            builder.HasMany(e => e.BlogArticleTranslations)
                   .WithOne(e => e.BlogArticle)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }

    public class BlogArticleTranslationConfiguration : IEntityTypeConfiguration<BlogArticleTranslation>
    {
        public void Configure(EntityTypeBuilder<BlogArticleTranslation> builder)
        {
            builder.ToTable("BlogArticleTranslations").HasKey(k => k.BlogArticleTranslationId);
            builder.HasOne(x => x.Language)
                   .WithMany()
                   .HasForeignKey("LanguageId");
        }
    }

    public class BlogCategoryConfiguration : IEntityTypeConfiguration<BlogCategory>
    {
        public void Configure(EntityTypeBuilder<BlogCategory> builder)
        {
            builder.ToTable("BlogCategories").HasKey(k => k.BlogCategoryId);
            builder.HasMany(e => e.BlogArticles)
                   .WithOne(e => e.BlogCategory)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(e => e.BlogCategoryTranslations)
                   .WithOne(e => e.BlogCategory)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }

    public class BlogCategoryTranslationConfiguration : IEntityTypeConfiguration<BlogCategoryTranslation>
    {
        public void Configure(EntityTypeBuilder<BlogCategoryTranslation> builder)
        {
            builder.ToTable("BlogCategoryTranslations").HasKey(k => k.BlogCategoryTranslationId);
            builder.HasOne(x => x.Language)
                   .WithMany()
                   .HasForeignKey("LanguageId");

            builder.Property(x => x.CategoryName)
                   .HasMaxLength(50)
                   .IsRequired();
        }
    }

    public class BlogArticleToBlogCategoryConfiguration : IEntityTypeConfiguration<BlogArticleToBlogCategory>
    {
        public void Configure(EntityTypeBuilder<BlogArticleToBlogCategory> builder)
        {
            builder.ToTable("BlogArticleToBlogCategory");
            builder.HasKey(x => new { x.BlogArticleId, x.BlogCategoryId });
        }
    }
    public class FaqCategoryConfiguration : IEntityTypeConfiguration<FaqCategory>
    {
        public void Configure(EntityTypeBuilder<FaqCategory> builder)
        {
            builder.ToTable("FaqCategories").HasKey(k => k.FaqCategoryId);
            builder.HasMany(e => e.FaqCategoryTranslations)
                   .WithOne(e => e.FaqCategory)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }

    public class FaqCategoryTranslationConfiguration : IEntityTypeConfiguration<FaqCategoryTranslation>
    {
        public void Configure(EntityTypeBuilder<FaqCategoryTranslation> builder)
        {
            builder.ToTable("FaqCategoryTranslations").HasKey(k => k.FaqCategoryTranslationId);
            builder.HasOne(x => x.Language)
                   .WithMany()
                   .HasForeignKey("LanguageId");

            builder.Property(x => x.CategoryName)
                   .HasMaxLength(50)
                   .IsRequired();
        }
    }

    public class FaqConfiguration : IEntityTypeConfiguration<Faq>
    {
        public void Configure(EntityTypeBuilder<Faq> builder)
        {
            builder.ToTable("Faqs").HasKey(k => k.FaqId);
            builder.HasMany(e => e.FaqTranslations)
                   .WithOne(e => e.Faq)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }

    public class FaqTranslationConfiguration : IEntityTypeConfiguration<FaqTranslation>
    {
        public void Configure(EntityTypeBuilder<FaqTranslation> builder)
        {
            builder.ToTable("FaqTranslations").HasKey(k => k.FaqTranslationId);
            builder.HasOne(x => x.Language)
                   .WithMany()
                   .HasForeignKey("LanguageId");

            builder.Property(x => x.FaqQuestion)
                   .HasMaxLength(500);
        }
    }

    public class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
    {
        public void Configure(EntityTypeBuilder<Vehicle> builder)
        {
            builder.ToTable("Vehicles");
            builder.HasMany(e => e.VehicleTranslations)
                   .WithOne(e => e.Vehicle)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }

    public class VehicleTranslationConfiguration : IEntityTypeConfiguration<VehicleTranslation>
    {
        public void Configure(EntityTypeBuilder<VehicleTranslation> builder)
        {
            builder.ToTable("VehicleTranslations").HasKey(k => k.VehicleTranslationId);
            builder.HasOne(x => x.Language)
                   .WithMany()
                   .HasForeignKey("LanguageId");
        }
    }
    public class CurrencyConfiguration : IEntityTypeConfiguration<Currency>
    {
        public void Configure(EntityTypeBuilder<Currency> builder)
        {
            builder.ToTable("Currencies");
            builder.HasKey(x => x.CurrencyId);
            builder.Property(x => x.Name).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Icon).HasMaxLength(1);
            builder.Property(x => x.Code).HasMaxLength(3).IsRequired();
            builder.Property(x => x.IconCssClass).HasMaxLength(50);
        }
    }

    public class AgencyConfiguration : IEntityTypeConfiguration<Agency>
    {
        public void Configure(EntityTypeBuilder<Agency> builder)
        {
            builder.ToTable("Agencies").HasKey(k => k.AgencyId);
            builder.HasOne(x => x.AgencyBillingInformation).WithOne(x => x.Agency);
            builder.HasOne(x => x.AgencyContactDetails).WithOne(x => x.Agency);
        }
    }

    public class AgencyBillingInformationConfiguration : IEntityTypeConfiguration<AgencyBillingInformation>
    {
        public void Configure(EntityTypeBuilder<AgencyBillingInformation> builder)
        {
            builder.ToTable("AgencyBillingInformations");
            builder.HasKey(x => x.AgencyId);
            builder.Property(x => x.CompanyName).HasMaxLength(100);
            builder.Property(x => x.CompanyAddress).HasMaxLength(500);
            builder.Property(x => x.TaxNumber).HasMaxLength(15);
            builder.Property(x => x.TaxOffice).HasMaxLength(150);
        }
    }

    public class AgencyContactDetailConfiguration : IEntityTypeConfiguration<AgencyContactDetail>
    {
        public void Configure(EntityTypeBuilder<AgencyContactDetail> builder)
        {
            builder.ToTable("AgencyContactDetails");
            builder.HasKey(x => x.AgencyId);
            builder.Property(x => x.Email).HasMaxLength(100);
            builder.Property(x => x.Address).HasMaxLength(500);
            builder.Property(x => x.PhoneNumber).HasMaxLength(15);
            builder.Property(x => x.MobilePhoneNumber).HasMaxLength(15);
            builder.Property(x => x.OtherPublicDetails).HasMaxLength(1000);
            builder.Property(x => x.OtherPrivateDetails).HasMaxLength(1000);
        }
    }

    public class PaymentTypeConfiguration : IEntityTypeConfiguration<PaymentType>
    {
        public void Configure(EntityTypeBuilder<PaymentType> builder)
        {
            builder.ToTable("PaymentTypes").HasKey(k => k.PaymentTypeId);
            builder.HasMany(e => e.PaymentTypeTranslations)
                   .WithOne(e => e.PaymentType)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }

    public class PaymentTypeTranslationConfiguration : IEntityTypeConfiguration<PaymentTypeTranslation>
    {
        public void Configure(EntityTypeBuilder<PaymentTypeTranslation> builder)
        {
            builder.ToTable("PaymentTypeTranslations").HasKey(l => l.PaymentTypeTranslationId);
            builder.HasOne(x => x.Language).WithMany().HasForeignKey("LanguageId");
        }
    }

    public class AgencyToPaymentTypeConfiguration : IEntityTypeConfiguration<AgencyToPaymentType>
    {
        public void Configure(EntityTypeBuilder<AgencyToPaymentType> builder)
        {
            builder.ToTable("AgencyPaymentTypes");
            builder.HasKey(x => new { x.AgencyId, x.PaymentTypeId });
            builder.HasOne(x => x.Agency).WithMany(x => x.AgencyToPaymentTypes);
            builder.HasOne(x => x.PaymentType).WithMany(x => x.AgencyToPaymentTypes);
        }
    }
    public class AgencyToTourPriceListConfiguration : IEntityTypeConfiguration<AgencyToTourPriceList>
    {
        public void Configure(EntityTypeBuilder<AgencyToTourPriceList> builder)
        {
            builder.ToTable("AgencyToTourPriceLists");
            builder.HasKey(x => new { x.AgencyId, x.TourPriceListId });
        }
    }

    public class AgencyToTransferPriceListConfiguration : IEntityTypeConfiguration<AgencyToTransferPriceList>
    {
        public void Configure(EntityTypeBuilder<AgencyToTransferPriceList> builder)
        {
            builder.ToTable("AgencyToTransferPriceLists");
            builder.HasKey(x => new { x.AgencyId, x.TransferPriceListId });
        }
    }

    public class VehicleOfDriversConfiguration : IEntityTypeConfiguration<VehicleOfDrivers>
    {
        public void Configure(EntityTypeBuilder<VehicleOfDrivers> builder)
        {
            builder.ToTable("VehiclesOfDrivers").HasKey(k => k.DriverId);
            builder.HasOne(k => k.DriverTypeValue).WithMany().HasForeignKey("TypeOfDriver");
        }
    }

    public class DriversTypeConfiguration : IEntityTypeConfiguration<DriversType>
    {
        public void Configure(EntityTypeBuilder<DriversType> builder)
        {
            builder.ToTable("DriversType")
                .HasKey(k => k.TypeId);
            builder
               .HasOne(x => x.Language)
               .WithMany()
               .HasForeignKey("LanguageId");
        }
    }
    public class TransferWorkTypeConfiguration : IEntityTypeConfiguration<TransferWorkType>
    {
        public void Configure(EntityTypeBuilder<TransferWorkType> builder)
        {
            builder.ToTable("TransferWorkTypes")
               .HasKey(x => new { x.WorkTypeId });
            builder.HasOne(x => x.Language)
               .WithMany()
               .HasForeignKey("LanguageId");
        }
    }
    public class VehiclesOfPlatesConfiguration : IEntityTypeConfiguration<VehiclesOfPlates>
    {
        public void Configure(EntityTypeBuilder<VehiclesOfPlates> builder)
        {
            builder.ToTable("VehiclesOfPlates").HasKey(k => k.LisancePlateId);
            builder.HasOne(x => x.Vehicle)
            .WithMany()
            .HasForeignKey("VehicleId");
        }
    }

    public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
    {
        public void Configure(EntityTypeBuilder<Reservation> builder)
        {
            builder.ToTable("Reservations");
            builder.HasKey(x => x.ReservationId);
            builder.Property(e => e.CustomerPrice).HasColumnType("decimal(18,2)");
            builder.Property(e => e.Price).HasColumnType("money");
            builder.Property(e => e.ReservationDate).HasColumnType("smalldatetime");
            builder.HasOne(x => x.Agency).WithMany().HasForeignKey(x => x.AgencyId);
        }
    }

    public class ReservationItemConfiguration : IEntityTypeConfiguration<ReservationItem>
    {
        public void Configure(EntityTypeBuilder<ReservationItem> builder)
        {
            builder.ToTable("ReservationItems");
            builder.HasKey(x => x.ReservationItemId);
            builder.HasOne(x => x.Reservation).WithMany(x => x.ReservationItems).HasForeignKey("ReservationId");
            builder.HasOne(x => x.SaleCurrency).WithMany().HasForeignKey("SaleCurrencyId");
            builder.HasOne<ReservationItemTransfer>(x => x.Transfer).WithOne(x => x.ReservationItem).HasForeignKey<ReservationItemTransfer>(x => x.ReservationItemId);
            builder.Property(e => e.CustomerPrice).HasColumnType("decimal(18,2)");
            builder.Property(e => e.SalePrice).HasColumnType("decimal(18,2)");
        }
    }
    public class ReservationItemCancellationConfiguration : IEntityTypeConfiguration<ReservationItemCancellation>
    {
        public void Configure(EntityTypeBuilder<ReservationItemCancellation> builder)
        {
            builder.ToTable("ReservationItemCancellations");
            builder.HasKey(x => x.ReservationItemId);
            builder.HasOne(x => x.ReservationItem).WithOne(x => x.Cancellation);
        }
    }
    public class ReservationItemCostConfiguration : IEntityTypeConfiguration<ReservationItemCost>
    {
        public void Configure(EntityTypeBuilder<ReservationItemCost> builder)
        {
            builder.ToTable("ReservationItemsCosts");
            builder.HasKey(x => x.ReservationItemId);
            builder.Property(e => e.CostPrice).HasColumnType("money");
        }
    }
    public class ReservationItemSupplierConfiguration : IEntityTypeConfiguration<ReservationItemSupplier>
    {
        public void Configure(EntityTypeBuilder<ReservationItemSupplier> builder)
        {
            builder.ToTable("ReservationItemSuppliers");
            builder.HasKey(x => x.ReservationItemId);
        }
    }
    public class ReservationItemTourConfiguration : IEntityTypeConfiguration<ReservationItemTour>
    {
        public void Configure(EntityTypeBuilder<ReservationItemTour> builder)
        {
            builder.ToTable("ReservationItemTours");
            builder.HasKey(x => x.ReservationItemId);
            builder.Property(e => e.TourDate).HasColumnType("smalldatetime");
            builder.Property(e => e.PickupTime).HasColumnType("smalldatetime");
            builder.HasOne(x => x.ReservationItem).WithOne(x => x.Tour);
        }
    }
    public class ReservationPassengerConfiguration : IEntityTypeConfiguration<ReservationPassenger>
    {
        public void Configure(EntityTypeBuilder<ReservationPassenger> builder)
        {
            builder.ToTable("ReservationPassengers").HasKey(k => k.ReservationPassengerId);
            builder.HasOne(x => x.Reservation).WithMany(x => x.Passengers).HasForeignKey(k => k.ReservationId);
        }
    }
    public class TransferPriceListConfiguration : IEntityTypeConfiguration<TransferPriceList>
    {
        public void Configure(EntityTypeBuilder<TransferPriceList> builder)
        {
            builder.ToTable("TransferPriceList").HasKey(k => k.TransferPriceListId);
            builder.HasMany(e => e.TransferPriceListTranslations)
                 .WithOne(e => e.TransferPriceList)
                 .OnDelete(DeleteBehavior.SetNull);
            builder.HasMany(k => k.TransferPrices).WithOne().HasForeignKey(k => k.TransferPriceListId);
            builder.HasOne(e => e.Agency).WithMany().HasForeignKey(e => e.AgencyId).OnDelete(DeleteBehavior.SetNull);
        }
    }
    public class TransferPriceListTranslationConfiguration : IEntityTypeConfiguration<TransferPriceListTranslation>
    {
        public void Configure(EntityTypeBuilder<TransferPriceListTranslation> builder)
        {
            builder.ToTable("TransferPriceListTranslations").HasKey(k => k.TransferPriceListTranslationId);
            builder.HasOne(x => x.Language).WithMany().HasForeignKey("LanguageId");
        }
    }
    public class ReservationItemTransferConfiguration : IEntityTypeConfiguration<ReservationItemTransfer>
    {
        public void Configure(EntityTypeBuilder<ReservationItemTransfer> builder)
        {
            builder.ToTable("ReservationItemTransfers");
            builder.HasKey(x => x.ReservationItemId);
            builder.HasOne(x => x.ReservationItem).WithOne(x => x.Transfer);
            builder.Property(e => e.MeetingDate).HasColumnType("smalldatetime");
            builder.Property(e => e.FlightDate).HasColumnType("smalldatetime");
            builder.HasOne(x => x.FromPlace).WithMany().HasForeignKey("FromPlaceId");
            builder.HasOne(x => x.ToPlace).WithMany().HasForeignKey("ToPlaceId");
        }
    }
    public class TransferRouteConfiguration : IEntityTypeConfiguration<TransferRoute>
    {
        public void Configure(EntityTypeBuilder<TransferRoute> builder)
        {
            builder.ToTable("TransferRoutes").HasKey(k => k.TransferRouteId);
            builder.HasOne(x => x.FromPlace).WithMany().HasForeignKey("FromPlaceId");
            builder.HasOne(x => x.ToPlace).WithMany().HasForeignKey("ToPlaceId");
            builder.Property(e => e.DistanceInKm).HasColumnType("decimal(9,1)");
        }
    }

    public class TransferPriceConfiguration : IEntityTypeConfiguration<TransferPrice>
    {
        public void Configure(EntityTypeBuilder<TransferPrice> builder)
        {
            builder.ToTable("TransferPrices").HasKey(k => k.TransferPriceId);
            builder.Property(e => e.Price).HasColumnType("decimal(18,2)");
        }
    }


}
