using System.Net;
using System.Net.Mail;
using Merapp.Entities.Models;
using MerApp.Business.Abstract;
using MerApp.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace TravelAsst.Controllers
{
    public class PageController : Controller
    {
        private readonly MerAppDbContext _context;
        private readonly IConfigurationSettingsService _merappConfig;

        public PageController(MerAppDbContext context, IConfigurationSettingsService merappConfig)
        {
            _context = context;
            _merappConfig = merappConfig;
        }

        public IActionResult Index(int pageTranslationId)
        {
            var page = _context.PageTranslations
                .Include(x => x.Page)
                .Include(x => x.Seo)
                .FirstOrDefault(x => x.PageTranslationId == pageTranslationId);
            ViewData["BreadCrumbs"] = GetBreadCrumbs(page.Seo.Path, page.Seo.Title);
            return View(page);
        }

        //public IActionResult GetQuote(int pageTranslationId, string status = null)
        //{
        //    var result = new GetQuoteModel();
        //    result.PageTranslation = _bidyDbContext.PageTranslations
        //        .Include(x => x.Page)
        //        .Include(x => x.Seo)
        //        .FirstOrDefault(x => x.PageTranslationId == pageTranslationId);
        //    if (!string.IsNullOrEmpty(status))
        //    {
        //        ViewBag.Status = true;
        //    }
        //    return View(result);
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public IActionResult GetQuote([FromForm] GetQuoteModel request)
        //{
        //    HttpContext.Items.TryGetValue("SeoRecord", out var seoObject);
        //    var seo = (Seo)seoObject;
        //    if (ModelState.IsValid)
        //    {
        //        SendGetQuoteMail(request);
        //        return Redirect(seo.Path + "?status=basarili");
        //    }
        //    request.PageTranslation = _bidyDbContext.PageTranslations
        //        .Include(x => x.Page)
        //        .Include(x => x.Seo)
        //        .FirstOrDefault(x => x.PageTranslationId == seo.TableTranslationId);
        //    ViewBag.Status = false;
        //    return View(request);
        //}

        //private void SendGetQuoteMail(GetQuoteModel request)
        //{
        //    var _host = bidyConfig.ADMIN_MAIL_HOST;
        //    var _port = bidyConfig.ADMIN_MAIL_PORT;
        //    var _defaultCredentials = bidyConfig.ADMIN_MAIL_USE_DEFAULT_CREDENTIALS;
        //    var _enableSsl = bidyConfig.ADMIN_MAIL_ENABLE_SSL;
        //    var _emailfrom = bidyConfig.ADMIN_MAIL_USERNAME;
        //    var _password = bidyConfig.ADMIN_MAIL_PASSWORD;
        //    var sendEmail = bidyConfig.SEND_ALL_EMAILS_TO;
        //    using (var smtpClient = new SmtpClient(_host, _port))
        //    {
        //        smtpClient.EnableSsl = _enableSsl;
        //        smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
        //        smtpClient.UseDefaultCredentials = _defaultCredentials;
        //        if (_defaultCredentials == false)
        //        {
        //            smtpClient.Credentials = new NetworkCredential(_emailfrom, _password);
        //        }
        //        var message = $@"
        //                        Ad Soyad: {request.NameSurname}
        //                        EMail: {request.EMail}
        //                        Telefon: {request.Telephone}
        //                        Konu: {request.Subject}
        //                        Mesaj: {request.Message}
        //                        UTC: {DateTime.UtcNow}
        //                        Tarih: {DateTime.Now}
        //                                            ";
        //        smtpClient.Send(_emailfrom, sendEmail, $@"Transfer Teklifi Form Bildirimi ({request.NameSurname})", message);
        //    }
        //}

        private static List<BreadCrumbItem> GetBreadCrumbs(string path, string name)
        {
            var breadCrumb = new List<BreadCrumbItem>();
            breadCrumb.Add(new BreadCrumbItem()
            {
                Slug = path,
                Name = name
            });
            return breadCrumb;
        }
    }
}