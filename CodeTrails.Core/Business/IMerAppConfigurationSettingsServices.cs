//using Microsoft.Extensions.DependencyInjection;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using CodeTrails.Entities;
//namespace CodeTrails.Entities.Business
//{
//    public interface IMerAppConfigurationSettingsServices
//    {
//        string LOGIN_LOGO_PATH { get; set; }
//        string ADMIN_LOGO_PATH { get; set; }
//        string COMPANY_NAME { get; set; }
//        bool SEND_EVERY_RESERVATION_TO_EMAIL { get; set; }
//        string SEND_EVERY_RESERVATION_TO_EMAIL_ADRESS { get; set; }
//        string ADMIN_MAIL_HOST { get; set; }
//        int ADMIN_MAIL_PORT { get; set; }
//        string ADMIN_MAIL_USERNAME { get; set; }
//        string ADMIN_MAIL_PASSWORD { get; set; }
//        bool ADMIN_MAIL_USE_DEFAULT_CREDENTIALS { get; set; }
//        bool ADMIN_MAIL_ENABLE_SSL { get; set; }
//        string APPLICATION_URL { get; set; }
//        string EMERGENCY_PHONE_NUMBERS { get; set; }
//        string APPLICATION_URL_UI { get; set; }
//        string UPLOADS_CONTENT_PATH { get; set; }
//        string WEBSITE_CONTENT_PATH { get; set; }
//        string SEND_ALL_EMAILS_TO { get; set; }


//        string CONTENT_URL { get; set; }
//        string CONTENT_PATH { get; set; }

//        bool MODULE_TRANSFER_IS_IN_USE { get; set; }
//        bool MODULE_TOUR_IS_IN_USE { get; set; }
//        bool MODULE_CMS_IS_IN_USE { get; set; }
//        bool MODULE_COMMERCE_IS_IN_USE { get; set; }
//        bool MODULE_ESTATE_IS_IN_USE { get; set; }

//        bool TRANSFER_UETDS_IN_USE { get; set; }
//        bool TRANSFER_VENDORS_IN_USE { get; set; }
//        bool TRANSFER_AGENCIES_IN_USE { get; set; }

//        bool Display_MENU_Page { get; set; }
//        bool Display_MENU_CustomerReview { get; set; }
//        bool Display_MENU_RecentWork { get; set; }
//        bool Display_MENU_Service { get; set; }
//        bool Display_MENU_MenuCategory { get; set; }
//        bool Display_MENU_MenuItem { get; set; }
//        bool Display_MENU_Faq { get; set; }
//        bool Display_MENU_TeamMember { get; set; }
//        bool Display_MENU_FaqCategory { get; set; }
//        bool Display_MENU_Widget { get; set; }
//        bool Display_MENU_Reference { get; set; }
//        bool Display_MENU_Announcement { get; set; }
//        bool Display_MENU_ImageKind { get; set; }
//        bool Display_MENU_BlogArticle { get; set; }
//        bool Display_MENU_Seo { get; set; }
//        bool Display_MENU_CompanyCategory { get; set; }
//        bool Display_MENU_Product { get; set; }
//        bool Display_MENU_ProductCategory { get; set; }
//        bool Display_MENU_TourList { get; set; }
//        bool Display_MENU_TourSearch { get; set; }
//        bool Display_MENU_TransferSearch { get; set; }
//        bool Display_MENU_TransferReservation { get; set; }
//        bool Display_MENU_TransferList { get; set; }
//    }

//    public class MerAppConfigurationSettingsService : IMerAppConfigurationSettingsServices
//    {
//        private readonly IServiceScopeFactory _scopeFactory;

//        public MerAppConfigurationSettingsService(IServiceScopeFactory scopeFactory)
//        {
//            _scopeFactory = scopeFactory;
//            BuildSettings();
//        }

//        private void BuildSettings()
//        {
//            var settings = ReadSettingsToDictionary();
//            LOGIN_LOGO_PATH = settings["GENERAL_LOGIN_LOGO_PATH"];
//            ADMIN_LOGO_PATH = settings["GENERAL_ADMIN_LOGO_PATH"];
//            COMPANY_NAME = settings["GENERAL_COMPANY_NAME"];
//            SEND_EVERY_RESERVATION_TO_EMAIL =
//                Convert.ToBoolean(settings["GENERAL_SEND_EVERY_RESERVATION_TO_EMAIL"].ToString());
//            SEND_EVERY_RESERVATION_TO_EMAIL_ADRESS = settings["GENERAL_SEND_EVERY_RESERVATION_TO_EMAIL_ADRESS"];
//            ADMIN_MAIL_HOST = settings["GENERAL_ADMIN_MAIL_HOST"];
//            ADMIN_MAIL_PORT = Convert.ToInt32(settings["GENERAL_ADMIN_MAIL_PORT"]);
//            ADMIN_MAIL_USERNAME = settings["GENERAL_ADMIN_MAIL_USERNAME"];
//            ADMIN_MAIL_PASSWORD = settings["GENERAL_ADMIN_MAIL_PASSWORD"];
//            ADMIN_MAIL_USE_DEFAULT_CREDENTIALS = Convert.ToBoolean(settings["GENERAL_ADMIN_MAIL_DEFAULT_CREDENTIALS"]);
//            ADMIN_MAIL_ENABLE_SSL = Convert.ToBoolean(settings["GENERAL_ADMIN_MAIL_ENABLE_SSL"]);
//            APPLICATION_URL = settings["GENERAL_APPLICATION_URL"];
//            EMERGENCY_PHONE_NUMBERS = settings["GENERAL_EMERGENCY_PHONE_NUMBERS"];
//            APPLICATION_URL_UI = settings["GENERAL_APPLICATION_URL_UI"];
//            UPLOADS_CONTENT_PATH = settings["GENERAL_UPLOADS_CONTENT_PATH"];
//            WEBSITE_CONTENT_PATH = settings["GENERAL_WEBSITE_CONTENT_PATH"];
//            CONTENT_URL = settings["GENERAL_CONTENT_URL"];
//            CONTENT_PATH = settings["GENERAL_CONTENT_PATH"];
//            SEND_ALL_EMAILS_TO = settings["GENERAL_SEND_ALL_EMAILS_TO"];

//            MODULE_TRANSFER_IS_IN_USE = Convert.ToBoolean(settings["MODULE_TRANSFER_IS_IN_USE"]);
//            MODULE_TOUR_IS_IN_USE = Convert.ToBoolean(settings["MODULE_TOUR_IS_IN_USE"]);
//            MODULE_CMS_IS_IN_USE = Convert.ToBoolean(settings["MODULE_CMS_IS_IN_USE"]);
//            MODULE_COMMERCE_IS_IN_USE = Convert.ToBoolean(settings["MODULE_COMMERCE_IS_IN_USE"]);
//            MODULE_ESTATE_IS_IN_USE = Convert.ToBoolean(settings["MODULE_ESTATE_IS_IN_USE"]);


//            if (MODULE_CMS_IS_IN_USE)
//            {
//                Display_MENU_Page = Convert.ToBoolean(settings["MENU_Display_Page"]);
//                Display_MENU_CustomerReview = Convert.ToBoolean(settings["MENU_Display_CustomerReview"]);
//                Display_MENU_RecentWork = Convert.ToBoolean(settings["MENU_Display_RecentWork"]);
//                Display_MENU_Service = Convert.ToBoolean(settings["MENU_Display_Service"]);
//                Display_MENU_MenuCategory = Convert.ToBoolean(settings["MENU_Display_MenuCategory"]);
//                Display_MENU_MenuItem = Convert.ToBoolean(settings["MENU_Display_MenuItem"]);
//                Display_MENU_Faq = Convert.ToBoolean(settings["MENU_Display_Faq"]);
//                Display_MENU_TeamMember = Convert.ToBoolean(settings["MENU_Display_TeamMember"]);
//                Display_MENU_FaqCategory = Convert.ToBoolean(settings["MENU_Display_FaqCategory"]);
//                Display_MENU_Widget = Convert.ToBoolean(settings["MENU_Display_Widget"]);
//                Display_MENU_CompanyCategory = Convert.ToBoolean(settings["MENU_Display_CompanyCategory"]);
//                Display_MENU_Reference = Convert.ToBoolean(settings["MENU_Display_Reference"]);
//                Display_MENU_ImageKind = Convert.ToBoolean(settings["MENU_Display_ImageKind"]);
//                Display_MENU_BlogArticle = Convert.ToBoolean(settings["MENU_Display_BlogArticle"]);
//                Display_MENU_Seo = Convert.ToBoolean(settings["MENU_Display_Seo"]);
//            }

//            if (MODULE_TRANSFER_IS_IN_USE)
//            {
//                Display_MENU_TransferSearch = Convert.ToBoolean(settings["MENU_Display_TransferSearch"]);
//                Display_MENU_TransferReservation = Convert.ToBoolean(settings["MENU_Display_TransferReservation"]);
//                Display_MENU_TransferList = Convert.ToBoolean(settings["MENU_Display_TransferList"]);
//            }

//            if (MODULE_TOUR_IS_IN_USE)
//            {
//                Display_MENU_TourList = Convert.ToBoolean(settings["MENU_Display_TourList"]);
//                Display_MENU_TourSearch = Convert.ToBoolean(settings["MENU_Display_TourSearch"]);
//            }

//            if (MODULE_COMMERCE_IS_IN_USE)
//            {
//                Display_MENU_Product = Convert.ToBoolean(settings["MENU_Display_Product"]);
//                Display_MENU_ProductCategory = Convert.ToBoolean(settings["MENU_Display_ProductCategory"]);
//            }
//        }

//        private Dictionary<string, string> ReadSettingsToDictionary()
//        {
//            using (var scope = _scopeFactory.CreateScope())
//            {
//                var _bidyDbContext = scope.ServiceProvider.GetRequiredService<MerAppDbContext> ();
//                var settings = _bidyDbContext.Settings.Select(x => new
//                {
//                    Key = x.Section + "_" + x.Key,
//                    x.Value
//                }).ToDictionary(x => x.Key, x => x.Value);
//                return settings;
//            }
//        }

//        public string? CONTENT_URL { get; set; } // Upload path için usetransfer
//        public string? CONTENT_PATH { get; set; }

//        public string? LOGIN_LOGO_PATH { get; set; }
//        public string? ADMIN_LOGO_PATH { get; set; }
//        public string? COMPANY_NAME { get; set; }
//        public bool SEND_EVERY_RESERVATION_TO_EMAIL { get; set; }
//        public string? SEND_EVERY_RESERVATION_TO_EMAIL_ADRESS { get; set; }
//        public string? ADMIN_MAIL_HOST { get; set; }
//        public int ADMIN_MAIL_PORT { get; set; }
//        public string? ADMIN_MAIL_USERNAME { get; set; }
//        public string? ADMIN_MAIL_PASSWORD { get; set; }
//        public bool ADMIN_MAIL_USE_DEFAULT_CREDENTIALS { get; set; }
//        public bool ADMIN_MAIL_ENABLE_SSL { get; set; }
//        public string? APPLICATION_URL { get; set; }
//        public string? EMERGENCY_PHONE_NUMBERS { get; set; }
//        public string? APPLICATION_URL_UI { get; set; }
//        public bool MODULE_TRANSFER_IS_IN_USE { get; set; }
//        public bool MODULE_TOUR_IS_IN_USE { get; set; }
//        public bool MODULE_CMS_IS_IN_USE { get; set; }
//        public bool MODULE_COMMERCE_IS_IN_USE { get; set; }
//        public bool MODULE_ESTATE_IS_IN_USE { get; set; }

//        public bool TRANSFER_UETDS_IN_USE { get; set; }
//        public bool TRANSFER_VENDORS_IN_USE { get; set; }
//        public bool TRANSFER_AGENCIES_IN_USE { get; set; }

//        public string? UPLOADS_CONTENT_PATH { get; set; }
//        public string? WEBSITE_CONTENT_PATH { get; set; }
//        public string? SEND_ALL_EMAILS_TO { get; set; }

//        public bool Display_MENU_Page { get; set; }
//        public bool Display_MENU_CustomerReview { get; set; }
//        public bool Display_MENU_RecentWork { get; set; }
//        public bool Display_MENU_Service { get; set; }
//        public bool Display_MENU_MenuCategory { get; set; }
//        public bool Display_MENU_MenuItem { get; set; }
//        public bool Display_MENU_Faq { get; set; }
//        public bool Display_MENU_TeamMember { get; set; }
//        public bool Display_MENU_FaqCategory { get; set; }
//        public bool Display_MENU_Widget { get; set; }
//        public bool Display_MENU_Reference { get; set; }
//        public bool Display_MENU_Announcement { get; set; }
//        public bool Display_MENU_ImageKind { get; set; }
//        public bool Display_MENU_BlogArticle { get; set; }
//        public bool Display_MENU_Seo { get; set; }
//        public bool Display_MENU_CompanyCategory { get; set; }
//        public bool Display_MENU_Product { get; set; }
//        public bool Display_MENU_ProductCategory { get; set; }
//        public bool Display_MENU_TourList { get; set; }
//        public bool Display_MENU_TourSearch { get; set; }
//        public bool Display_MENU_TransferSearch { get; set; }
//        public bool Display_MENU_TransferReservation { get; set; }
//        public bool Display_MENU_TransferList { get; set; }
//    }
//}