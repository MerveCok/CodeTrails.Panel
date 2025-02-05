using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeTrails.Business.Abstract
{
    public interface IConfigurationSettingsService
    {
        string LOGIN_LOGO_PATH { get; set; }
        string ADMIN_LOGO_PATH { get; set; }
        string COMPANY_NAME { get; set; }
        bool SEND_EVERY_RESERVATION_TO_EMAIL { get; set; }
        string SEND_EVERY_RESERVATION_TO_EMAIL_ADRESS { get; set; }
        string ADMIN_MAIL_HOST { get; set; }
        int ADMIN_MAIL_PORT { get; set; }
        string ADMIN_MAIL_USERNAME { get; set; }
        string ADMIN_MAIL_PASSWORD { get; set; }
        bool ADMIN_MAIL_USE_DEFAULT_CREDENTIALS { get; set; }
        bool ADMIN_MAIL_ENABLE_SSL { get; set; }
        string APPLICATION_URL { get; set; }
        string EMERGENCY_PHONE_NUMBERS { get; set; }
        string APPLICATION_URL_UI { get; set; }
        string UPLOADS_CONTENT_PATH { get; set; }
        string WEBSITE_CONTENT_PATH { get; set; }
        string SEND_ALL_EMAILS_TO { get; set; }


        string CONTENT_URL { get; set; }
        string CONTENT_PATH { get; set; }

        bool MODULE_TRANSFER_IS_IN_USE { get; set; }
        bool MODULE_TOUR_IS_IN_USE { get; set; }
        bool MODULE_CMS_IS_IN_USE { get; set; }
        bool MODULE_COMMERCE_IS_IN_USE { get; set; }
        bool MODULE_ESTATE_IS_IN_USE { get; set; }
        bool TRANSFER_VENDORS_IN_USE { get; set; }
        bool TRANSFER_AGENCIES_IN_USE { get; set; }

        bool Display_MENU_Page { get; set; }
        bool Display_MENU_CustomerReview { get; set; }
        bool Display_MENU_RecentWork { get; set; }
        bool Display_MENU_Service { get; set; }
        bool Display_MENU_MenuCategory { get; set; }
        bool Display_MENU_MenuItem { get; set; }
        bool Display_MENU_Faq { get; set; }
        bool Display_MENU_TeamMember { get; set; }
        bool Display_MENU_FaqCategory { get; set; }
        bool Display_MENU_Widget { get; set; }
        bool Display_MENU_Reference { get; set; }
        bool Display_MENU_Announcement { get; set; }
        bool Display_MENU_ImageKind { get; set; }
        bool Display_MENU_BlogArticle { get; set; }
        bool Display_MENU_Seo { get; set; }
        bool Display_MENU_CompanyCategory { get; set; }
        bool Display_MENU_Product { get; set; }
        bool Display_MENU_ProductCategory { get; set; }
        bool Display_MENU_TourList { get; set; }
        bool Display_MENU_TourSearch { get; set; }
        bool Display_MENU_TransferSearch { get; set; }
        bool Display_MENU_TransferReservation { get; set; }
        bool Display_MENU_TransferList { get; set; }
    }
}
