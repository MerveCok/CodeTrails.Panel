using CodeTrails.Entities.Models;
using CodeTrails.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CodeTrails.Core.Utilities.Results;
using Microsoft.AspNetCore.Http;

namespace CodeTrails.Business.Abstract
{
    public interface IImageService
    {
        IDataResult<IEnumerable<ImageTranslationMatrix>> GetTranslationArray(int languageId, int imageKindId, int moduleContentId);
        IDataResult<ImageKind> GetByIdImageKind(int imageKindId);
        byte[] ConvertToWebP(byte[] imageBytes);
        IResult Update(ImageResource imageResource);
        IResult Add(ImageResource imageResource);
        IResult Delete(int Id);
        IResult InsertOrUpdate(ImageResource imageResource);
        IDataResult<ImageResource> GetForTranslator(int id, int languageId);
        IDataResult<ImageResource> GetItem(int id, int languageId);
        IDataResult<IEnumerable<ImageTranslationMatrix>> GetTranslationArray(int languageId);
        IDataResult<IEnumerable<Image>> GetAll();
        IResult WriteImageFile(ImageResource image, IFormFile uploadingImage, string path);
        IDataResult<string> WriteImageFile(IFormFile uploadingImage, string PathFolder, string path);
        IDataResult<ImageKind> GetKind(int imageKindId, string imageKindName);
        IResult AddKind(ImageKind kind);
        IResult DeleteKind(int Id);
        IResult UpdateKind(ImageKind kind);
        IDataResult<IEnumerable<ImageKind>> GetAllKind();
        byte[] ConvertToWebP(byte[] imageBytes, ImageKind imageKind, int w = 0, int h = 0);
        IResult ConvertExtensionAndResize(ImageKind imageKind, Image image, string path);
        IResult ThumbPrefixFunction(ImageKind imageKind, Image image, string originalPath, string thumbPah, string thumbName);
        IResult BigPrefixFunction(ImageKind imageKind, Image image, string originalPath, string newPath);
        IResult CreateImageInFolder(ImageKind imageKind, Image image, string originalPath, string newPath, int w = 0, int h = 0);
        IDataResult<List<Image>> ImageListGetByImageKindId(ImageKind imageKind);
    }
}
