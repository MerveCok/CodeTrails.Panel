using AutoMapper;
using ImageMagick;
using CodeTrails.Core.Languages;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeTrails.DataAccess.Concrete
{
    public class EfImageDal : IImageDal
    {
        private readonly MerAppDbContext _context;
        private readonly IMapper _mapper;

        public EfImageDal(MerAppDbContext context, IActiveLanguageService languageService)
        {
            _context = context;
        }
        public IEnumerable<ImageTranslationMatrix> GetTranslationArray(int languageId)
        {
            var result = _context.Images.Select(x => new ImageTranslationMatrix()
            {
                UploadedDate = x.UploadedDate,
                IsActive = x.IsActive,
                IsExternal = x.IsExternal,
                ImageId = x.ImageId,
                OrderId = x.OrderId,
                ImageFileName = x.ImageFileName,
                LanguageIds = x.ImageTranslations.Select(y => y.LanguageId).ToList()
            });
            return result;
        }
        public ImageKind GetByIdImageKind(int imageKindId)
        {
            var imageKind = _context.ImageKinds
                .FirstOrDefault(x => x.ImageKindId == imageKindId);
            if (imageKind == null)
            {
                throw new Exception("Data is not found");
            }
            return imageKind;
        }
        public ImageResource GetItem(int id, int languageId)
        {
            var result = _context.ImageTranslations
                .Include(x => x.Image)
                .ThenInclude(x => x.ImageKind)
                .FirstOrDefault(x => x.ImageId == id && x.LanguageId == languageId);

            return _mapper.Map<ImageResource>(result);
        }
        public ImageResource GetForTranslator(int id, int languageId)
        {
            var imageTranslation = _context.ImageTranslations
                .Include(x => x.Image)
                .ThenInclude(x => x.ImageKind)
                .FirstOrDefault(x => x.ImageId == id && x.LanguageId == languageId);

            if (imageTranslation != null)
            {
                var result = new ImageResource
                {
                    Title = imageTranslation.Title,
                    Description1 = imageTranslation.Description1,
                    Description2 = imageTranslation.Description2,
                    Description3 = imageTranslation.Description3,
                    LanguageId = imageTranslation.LanguageId,
                    Link = imageTranslation.Link,
                    ImageId = imageTranslation.ImageId,
                    ImageFileName = imageTranslation.Image.ImageFileName,
                    ImageKind = imageTranslation.Image.ImageKind,
                    ImageKindId = imageTranslation.Image.ImageKindId,
                    ImageKindIdDelete = imageTranslation.Image.ImageKindIdDelete,
                    ImageTranslationId = imageTranslation.ImageTranslationId,
                    IsActive = imageTranslation.Image.IsActive,
                    IsExternal = imageTranslation.Image.IsExternal,
                    ModuleContentId = imageTranslation.Image.ModuleContentId,
                    OrderId = imageTranslation.Image.OrderId,
                    UploadedDate = imageTranslation.Image.UploadedDate
                };
                return result;
            }

            var image = _context.Images
                .Include(x => x.ImageKind)
                .FirstOrDefault(x => x.ImageId == id);
            var result1 = new ImageResource
            {
                LanguageId = languageId,
                ImageId = image.ImageId,
                ImageKind = image.ImageKind,
                ImageKindId = image.ImageKindId,
                ImageKindIdDelete = image.ImageKindIdDelete,
                IsActive = image.IsActive,
                IsExternal = image.IsExternal,
                ModuleContentId = image.ModuleContentId,
                OrderId = image.OrderId,
                UploadedDate = image.UploadedDate
            };
            result1.LanguageId = languageId;
            return result1;
        }
        public void InsertOrUpdate(ImageResource imageResource)
        {
            if (imageResource.ImageId > 0 && imageResource.ImageTranslationId > 0 && imageResource.LanguageId > 0)
            {
                Update(imageResource);
            }
            else
            {
                Add(imageResource);
            }
        }
        public void Add(ImageResource imageResource)
        {
            //var item = _mapper.Map<ImageTranslation>(imageResource);
            var image = new Image
            {
                Title = imageResource.Title,
                Description1 = imageResource.Description1,
                Description2 = imageResource.Description2,
                ImageFileName = imageResource.ImageFileName,
                ImageKind = imageResource.ImageKind,
                ImageKindId = imageResource.ImageKindId,
                ImageKindIdDelete = imageResource.ImageKindIdDelete,
                ImageTranslations = null,
                IsActive = imageResource.IsActive,
                IsExternal = imageResource.IsExternal,
                ModuleContentId = imageResource.ModuleContentId,
                OrderId = imageResource.OrderId,
                UploadedDate = DateTime.Now,
                ImageId = imageResource.ImageId
            };
            _context.Images.Add(image);
            var item = new ImageTranslation
            {
                Title = imageResource.Title,
                Description1 = imageResource.Description1,
                Description2 = imageResource.Description2,
                Description3 = imageResource.Description3,
                LanguageId = imageResource.LanguageId,
                Link = imageResource.Link,
                ImageId = image.ImageId,
                Image = image
            };

            _context.ImageTranslations.Add(item);
            if (item.Image.ImageId > 0)
            {
                _context.Entry(item.Image).State = EntityState.Modified;
            }
            _context.SaveChanges();
        }
        public void Update(ImageResource imageResource)
        {
            var image = new Image
            {
                Title = imageResource.Title,
                Description1 = imageResource.Description1,
                Description2 = imageResource.Description2,
                ImageFileName = imageResource.ImageFileName,
                ImageKind = imageResource.ImageKind,
                ImageKindId = imageResource.ImageKindId,
                ImageKindIdDelete = imageResource.ImageKindIdDelete,
                IsActive = imageResource.IsActive,
                IsExternal = imageResource.IsExternal,
                ModuleContentId = imageResource.ModuleContentId,
                OrderId = imageResource.OrderId,
                UploadedDate = DateTime.Now,
                ImageId = imageResource.ImageId
            };
            _context.Images.Update(image);
            var item = new ImageTranslation
            {
                Title = imageResource.Title,
                Description1 = imageResource.Description1,
                Description2 = imageResource.Description2,
                Description3 = imageResource.Description3,
                LanguageId = imageResource.LanguageId,
                Link = imageResource.Link,
                ImageId = image.ImageId,
                Image = image,
                ImageTranslationId=imageResource.ImageTranslationId,
            };

            _context.ImageTranslations.Update(item);
            if (item.Image.ImageId > 0)
            {
                _context.Entry(item.Image).State = EntityState.Modified;
            }
            _context.SaveChanges();
        }
        public IEnumerable<ImageTranslationMatrix> GetTranslationArray(int languageId, int imageKindId, int moduleContentId)
        {
            var result = _context.Images
                    .Where(x => x.ImageKindId == imageKindId && (moduleContentId != 0 ? x.ModuleContentId == moduleContentId : true))
                    .Select(x => new ImageTranslationMatrix()
                    {
                        UploadedDate = x.UploadedDate,
                        IsActive = x.IsActive,
                        IsExternal = x.IsExternal,
                        ImageId = x.ImageId,
                        OrderId = x.OrderId,
                        ImageFileName = x.ImageFileName,
                        LanguageIds = x.ImageTranslations.Select(y => y.LanguageId).ToList()
                    });
            return result;
        }
        public byte[] ConvertToWebP(byte[] imageBytes)
        {
            using (var image = new MagickImage(imageBytes))
            {
                image.Format = MagickFormat.WebP;
                return image.ToByteArray();
            }
        }
        public IEnumerable<Image> GetAll()
        {
            return _context.Images
                 .Include(k => k.ImageTranslations)
                 .ToList();
        }
        public void WriteImageFile(ImageResource image, IFormFile uploadingImage, string path)
        {
            image.ImageFileName = Guid.NewGuid().ToString("N") + ".webp";
            var imageKind = _context.ImageKinds.Where(x => x.ImageKindId == image.ImageKindId)
                .Select(x => new { x.PathFolder }).FirstOrDefault();
            Directory.CreateDirectory(Path.Combine(path, "Uploads", imageKind.PathFolder));
            var fileLocation = Path.Combine(path, "Uploads", imageKind.PathFolder,
     image.ImageFileName);
            using (var memoryStream = new MemoryStream())
            {

                uploadingImage.CopyTo(memoryStream);
                var imageBytes = memoryStream.ToArray();
                var webpBytes = ConvertToWebP(imageBytes);
                string convertedImageBase64 = Convert.ToBase64String(webpBytes);
                var asd = Convert.FromBase64String(convertedImageBase64);
                using (var imageFile = new FileStream(fileLocation, FileMode.Create))
                {
                    imageFile.Write(asd, 0, asd.Length);
                    imageFile.Flush();
                }
            }
            image.UploadedDate = DateTime.UtcNow;
        }
        public string? WriteImageFile(IFormFile uploadingImage,string PathFolder, string path)
        {
            var ImageFileName = Guid.NewGuid().ToString("N") + ".webp";
            Directory.CreateDirectory(Path.Combine(path, "Uploads", PathFolder));
            var fileLocation = Path.Combine(path, "Uploads", "PathFolder",
     ImageFileName);
            using (var memoryStream = new MemoryStream())
            {

                uploadingImage.CopyTo(memoryStream);
                var imageBytes = memoryStream.ToArray();
                var webpBytes = ConvertToWebP(imageBytes);
                string convertedImageBase64 = Convert.ToBase64String(webpBytes);
                var asd = Convert.FromBase64String(convertedImageBase64);
                using (var imageFile = new FileStream(fileLocation, FileMode.Create))
                {
                    imageFile.Write(asd, 0, asd.Length);
                    imageFile.Flush();
                }
            }
            return ImageFileName;
        }
        public void Delete(int Id)
        {
            var images = _context.Images
                 .Where(x => x.ImageId == Id)
                 .Include(x => x.ImageTranslations)
                 .FirstOrDefault();
            if (images != null)
            {
                _context.ImageTranslations.RemoveRange(images.ImageTranslations);
                _context.Images.Remove(images);
                _context.SaveChanges();
            }
        }
        public ImageKind GetKind(int imageKindId, string imageKindName)
        {
            var imageKind = _context.ImageKinds.FirstOrDefault(x => x.ImageKindId == imageKindId);
            if (imageKind == null && !string.IsNullOrEmpty(imageKindName))
            {
                imageKind = _context.ImageKinds.FirstOrDefault(x => x.ImageKindName == imageKindName);
            }
            return imageKind;
        }

        public void AddKind(ImageKind kind)
        {
            _context.ImageKinds.Add(kind);
            _context.SaveChanges();
        }
        public void DeleteKind(int Id)
        {
            var imageKind = _context.ImageKinds
                .Where(x => x.ImageKindId == Id)
                .Include(x => x.Images)
                .FirstOrDefault();
            if (imageKind != null && !imageKind.Images.Any())
            {

                _context.ImageKinds.Remove(imageKind);
                _context.SaveChanges();
            }
        }
        public void UpdateKind(ImageKind kind)
        {
            _context.Entry(kind).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public IEnumerable<ImageKind> GetAllKind()
        {
            return _context.ImageKinds.ToList();
        }
        public byte[] ConvertToWebP(byte[] imageBytes, ImageKind imageKind, int w = 0, int h = 0)
        {
            if (w > 0 && h > 0)
            {
                using (var image = new MagickImage(imageBytes))
                {
                    image.Format = MagickFormat.WebP;
                    image.Resize((uint)w, (uint)h);
                    return image.ToByteArray();
                }
            }
            else
            {
                using (var image = new MagickImage(imageBytes))
                {
                    image.Format = MagickFormat.WebP;
                    image.Resize((uint)imageKind.ImageWidth, (uint)imageKind.ImageHeight);
                    return image.ToByteArray();
                }
            }
        }

        public void ConvertExtensionAndResize(ImageKind imageKind, Image image, string path)
        {
            var originalPath = Path.Combine(path, "Uploads", imageKind.PathFolder, image.ImageFileName);
            string thumbName = image.ImageFileName;
            if (image.ImageFileName.Contains("-big") || image.ImageFileName.Contains("-thumb"))
            {
                image.ImageFileName = image.ImageFileName.Replace("-big", "").Replace("-thumb", "");
            }
            image.ImageFileName = image.ImageFileName.Replace(".jpg", "").Replace(".png", "").Replace(".webp", "") + "-big" + ".webp";
            Directory.CreateDirectory(Path.Combine(path, "Uploads", imageKind.PathFolder));
            var newPath = Path.Combine(path, "Uploads", imageKind.PathFolder, image.ImageFileName);
            BigPrefixFunction(imageKind, image, originalPath, newPath);
            if (thumbName.Contains("-thumb") || thumbName.Contains("-big"))
            {
                thumbName = thumbName.Replace("-thumb", "").Replace("-big", "");
            }
            thumbName = image.ImageFileName.Replace(".jpg", "").Replace(".png", "").Replace(".webp", "").Replace("-big", "") + "-thumb" + ".webp";
            var thumbPah = Path.Combine(path, "Uploads", imageKind.PathFolder, thumbName);
            ThumbPrefixFunction(imageKind, image, originalPath, thumbPah, thumbName);
        }

        public void ThumbPrefixFunction(ImageKind imageKind, Image image, string originalPath, string thumbPah, string thumbName)
        {
            image.ImageFileName = thumbName;
            if (!File.Exists(thumbPah))
            {
                CreateImageInFolder(imageKind, image, originalPath, thumbPah, imageKind.ThumbWidth, imageKind.ThumbHeight);
            }
            else
            {
                if (thumbPah.Contains("-thumb"))
                {
                    using (MagickImage ss = new MagickImage(thumbPah))
                    {
                        // Yeni boyutları ayarlayın
                        ss.Resize((uint)imageKind.ThumbWidth, (uint)imageKind.ThumbHeight);

                        // Yeni resmi kaydedin (mevcut resmin üzerine yazmak için)
                        ss.Write(thumbPah);
                    }
                }
            }
        }

        public void BigPrefixFunction(ImageKind imageKind, Image image, string originalPath, string newPath)
        {
            if (!File.Exists(newPath))
            {

                CreateImageInFolder(imageKind, image, originalPath, newPath, 0, 0);
            }
            else
            {
                if (originalPath.Contains("-big"))
                {
                    using (MagickImage ss = new MagickImage(originalPath))
                    {
                        // Yeni boyutları ayarlayın
                        ss.Resize((uint)imageKind.ImageWidth, (uint)imageKind.ImageHeight);

                        // Yeni resmi kaydedin (mevcut resmin üzerine yazmak için)
                        ss.Write(originalPath);
                    }
                }
            }
        }

        public void CreateImageInFolder(ImageKind imageKind, Image image, string originalPath, string newPath, int w = 0, int h = 0)
        {
            var fileStream = new FileStream(originalPath, FileMode.Open);
            using (var memoryStream = new MemoryStream())
            {

                fileStream.CopyTo(memoryStream);
                fileStream.Dispose();
                memoryStream.Seek(0, SeekOrigin.Begin);
                var imageBytes = memoryStream.ToArray();
                var webpBytes = ConvertToWebP(imageBytes, imageKind, w, h);
                string convertedImageBase64 = Convert.ToBase64String(webpBytes);
                var asd = Convert.FromBase64String(convertedImageBase64);
                using (var imageFile = new FileStream(newPath, FileMode.Create))
                {
                    imageFile.Write(asd, 0, asd.Length);
                    imageFile.Flush();
                }

            }
            image.UploadedDate = DateTime.UtcNow;
            image.ImageId = 0;
            image.IsActive = true;
            _context.Images.Add(image);
            _context.SaveChanges();
        }

        public List<Image> ImageListGetByImageKindId(ImageKind imageKind)
        {
            return _context.Images
                            .Where(x => x.ImageKindId == imageKind.ImageKindId)
                            .ToList();
        }
    }
}
