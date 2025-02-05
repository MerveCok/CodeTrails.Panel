using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using CodeTrails.Controllers;
using CodeTrails.Services.LanguageService;
using CodeTrails.Models.Identity;
using CodeTrails.Entities.Models;
using CodeTrails.Business.Abstract;
using CodeTrails.Entities;

namespace Bidy.Admin.Areas.Cms.Controllers
{
    [Authorize(Roles = "Administrator")]
    [Area("Cms")]
    public class ImageController : AdminsController
    {
        private IWebHostEnvironment _environment;

        private readonly IImageService _imageService;


        public ImageController(IImageService imageService, UserManager<ApplicationUser> userManager,
            ILanguageService languageService, IWebHostEnvironment environment) : base(
            userManager, languageService)
        {

            _imageService = imageService;
            _environment = environment;
        }

        public ActionResult IndexAll()
        {
            var images = _imageService.GetAll().Data;
            return View(images);
        }

        public ActionResult Index(int imageKindId, int moduleContentId, string imageKindName)
        {
            var result = _imageService.GetTranslationArray(SelectedLanguageId, imageKindId, moduleContentId).Data;
            var imageKind = _imageService.GetKind(imageKindId, imageKindName).Data;
            ViewBag.ImageKind = imageKind;
            ViewBag.ModuleContentId = moduleContentId;
            return View(result);
        }

        public ActionResult Translator(int? id, int? moduleContentId, int imageKindId, int languageId = 2)
        {
            var model = new ImageResource();
            if (id.HasValue)
            {
                model = _imageService.GetForTranslator(id.GetValueOrDefault(0), languageId).Data;
            }
            else
            {
                model.ImageKindId = imageKindId;
                model.ModuleContentId = moduleContentId;
            }

            FillLanguageIdViewBag();
            return View(model);
        }

        [HttpPost]
        public ActionResult Translator(ImageResource image, IFormFile uploadingImage)
        {
            try
            {
                if (uploadingImage != null)
                {
                    _imageService.WriteImageFile(image, uploadingImage, _environment.WebRootPath);
                }
                else
                {
                    if (image.ImageId == 0)
                    {
                        ModelState.AddModelError("", "Please select your image");
                    }
                }

                _imageService.InsertOrUpdate(image);
                return RedirectToAction("Index", "Image",
                    new { imageKindId = image.ImageKindId, moduleContentId = image.ModuleContentId });
            }
            catch (Exception)
            {
            }

            FillLanguageIdViewBag();
            return View(image);
        }

        [HttpGet]
        public ActionResult Delete(int id, int imageKindId, int moduleContentId)
        {
            _imageService.Delete(id);
            return RedirectToAction("Index", new { imageKindId =imageKindId, moduleContentId=moduleContentId});

        }
    }
}