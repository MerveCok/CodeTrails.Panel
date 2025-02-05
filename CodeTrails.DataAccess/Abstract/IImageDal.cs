using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeTrails.DataAccess.Abstract
{
    public interface IImageDal
    {
        IEnumerable<ImageTranslationMatrix> GetTranslationArray(int languageId, int imageKindId, int moduleContentId);
        ImageKind GetByIdImageKind(int imageKindId);
        byte[] ConvertToWebP(byte[] imageBytes);
        void Update(ImageResource imageResource);
        void Add(ImageResource imageResource);
        void Delete(int Id);
        void InsertOrUpdate(ImageResource imageResource);
        ImageResource GetForTranslator(int id, int languageId);
        ImageResource GetItem(int id, int languageId);
        IEnumerable<ImageTranslationMatrix> GetTranslationArray(int languageId);
        IEnumerable<Image> GetAll();
        void WriteImageFile(ImageResource image, IFormFile uploadingImage, string path);
        string WriteImageFile(IFormFile uploadingImage, string PathFolder, string path);
        ImageKind GetKind(int imageKindId, string imageKindName);
        void AddKind(ImageKind kind);
        void DeleteKind(int Id);
        void UpdateKind(ImageKind kind);
        IEnumerable<ImageKind> GetAllKind();
        byte[] ConvertToWebP(byte[] imageBytes, ImageKind imageKind, int w = 0, int h = 0);
        void ConvertExtensionAndResize(ImageKind imageKind, Image image, string path);
        void ThumbPrefixFunction(ImageKind imageKind, Image image, string originalPath, string thumbPah, string thumbName);
        void BigPrefixFunction(ImageKind imageKind, Image image, string originalPath, string newPath);
        void CreateImageInFolder(ImageKind imageKind, Image image, string originalPath, string newPath, int w = 0, int h = 0);
        List<Image> ImageListGetByImageKindId(ImageKind imageKind);
    }
}
