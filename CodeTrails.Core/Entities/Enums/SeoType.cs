namespace CodeTrails.Core.Entities.Enums
{
    public enum SeoType
    {
        HomeIndex = 0,
        HomeAbout = 1,
        HomeContact = 2,
        HomeError = 3,
        Sitemap = 4,
        Gallery = 5,
        Franchise = 6,
        GetQuote = 7,
        Reservation = 8,
        HomeSearch =9 ,

        /* CMS */
        PageTranslation = 100,
        BlogCategoryTranslation = 110,
        BlogArticleTranslation = 111,
        BlogArchiveTranslation = 115,
        BlogHome = 112,
        RecentWorkTranslation = 113,
        RecentWorkIndex = 114,
        CommentIndex=115,
        CustomerReviewIndex = 116,
        CustomerReviewItem = 117,
        FaqIndex = 118,
        FaqItem = 119,
        MenuCategoryTranslation = 120,
        MenuItemTranslation = 121,
        MenuCategoryIndex = 122,
        //MenuItemIndex = 123,
        ReferencesIndex = 124,
        ReferenceCategoryTranslation = 125,
        ReferenceDetail = 126,
        TeamMembersIndex = 127,
        TeamMembersDetails = 128,
        CompanyCategoryTranslation = 129,
        CompanyTranslation=130,
        Companies=131,

        /* Travel */
        TransferSearch = 201,
        VehicleTranslation = 202,
        TransferCreateReservation = 203,
        TransferReservationCompleted = 204,
        PlaceTranslation = 205,

        /* Tour */
        RegionIndex = 400,
        RegionTranslation = 401,
        TourIndex = 402,
        TourTranslation = 403,
        //TourCategoryIndex = 404,
        TourCategoryTranslation = 405,
        //TourServicesIndex = 406,
        TourServiceTranslation = 407,
        //TourLanguageIndex = 408,
        TourLanguageTranslation = 409,
        TourSearch = 410,
        TourCreateReservation = 411,
        TourReservationCompleted = 412,
        TourPrivateSearch = 413,
        TourRegularSearch = 414,

        /* Commerce */
        ProductTranslation = 300,
        CategoryTranslation = 301,

        ServicesPage = 101,
        ServiceDetailPage = 102,

        /* Estate */
        PropertyTranslation = 500,
        FeatureTranslation = 501,
        PropertyIndex=502,
        PropertyDetail=503,
        LandigPage = 504
    }
}