
using CodeTrails.Business.Abstract;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities;
using CodeTrails.Controllers;
using CodeTrails.Models.Identity;
using CodeTrails.Services.LanguageService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;


namespace Bidy.Admin.Areas.Cms.Controllers
{
    [Authorize(Roles = "Administrator")]
    [Area("Cms")]
    public class ImageKindController : AdminsController
    {
        private readonly IWebHostEnvironment _hostingEnvironment;
        IImageService _imageService;

        public ImageKindController(IImageService imageServie, UserManager<ApplicationUser> userManager, ILanguageService languageService, IWebHostEnvironment hostingEnvironment) : base(userManager, languageService)
        {
            _hostingEnvironment = hostingEnvironment;
            _imageService = imageServie;
        }

        // GET: ImageKinds
        public ActionResult Index()
        {
            var result = _imageService.GetAllKind();
            if (result.Success)
            {
                return View(result.Data);
            }
            return BadRequest(result);
        }

        // GET: ImageKinds/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }
            ImageKind imageKind = _imageService.GetKind((int)id, null).Data;
            if (imageKind == null)
            {
                return NotFound();
            }
            return View(imageKind);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ImageKind imageKind)
        {
            try
            {
                var result = _imageService.AddKind(imageKind);
                if (result.Success)
                    return RedirectToAction("Index");
            }
            catch (Exception)
            {
                return View(imageKind);
            }
            return View(imageKind);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }
            ImageKind imageKind = _imageService.GetKind((int)id, null).Data;
            if (imageKind == null)
            {
                return NotFound();
            }
            return View(imageKind);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ImageKind imageKind)
        {
            try
            {
                var result = _imageService.UpdateKind(imageKind);
                if (result.Success)
                    return RedirectToAction("Index");
            }
            catch (Exception)
            {
                return View(imageKind);
            }
            return View(imageKind);
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            var imageKind = _imageService.DeleteKind(id);
            if (imageKind.Success)
            {
                return RedirectToAction("Index");
            }
            return BadRequest();
        }

        public ActionResult ResizeImage(int imageKindId = 0)
        {

            var imageKind = _imageService.GetByIdImageKind(imageKindId).Data;
            var images = _imageService.ImageListGetByImageKindId(imageKind).Data;
            foreach (var image in images)
            {
                if (!image.ImageFileName.Contains(".webp"))
                {
                    _imageService.ConvertExtensionAndResize(imageKind, image, _hostingEnvironment.WebRootPath);

                }
                else
                {
                    _imageService.ConvertExtensionAndResize(imageKind, image, _hostingEnvironment.WebRootPath);

                }
            }
            return RedirectToAction("Index", "Image",
                   new { imageKindId = imageKind.ImageKindId, moduleContentId = imageKind.ModuleId });
        }
    }
}
