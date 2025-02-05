using CodeTrails.Business.Abstract;
using CodeTrails.Core.Utilities.Results;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace CodeTrails.Business.Concrete
{
    public class ImageManager : IImageService
    {
        IImageDal _imageDal;
        public ImageManager(IImageDal imageDal)
        {
            _imageDal = imageDal;
        }
        public IResult Add(ImageResource imageResource)
        {
            _imageDal.Add(imageResource);
            return new SuccessResult();
        }

        public IResult AddKind(ImageKind kind)
        {
            _imageDal.AddKind(kind);
            return new SuccessResult();
        }

        public IResult BigPrefixFunction(ImageKind imageKind, Image image, string originalPath, string newPath)
        {
            _imageDal.BigPrefixFunction(imageKind, image, originalPath, newPath);
            return new SuccessResult();
        }

        public IResult ConvertExtensionAndResize(ImageKind imageKind, Image image, string path)
        {
            _imageDal.ConvertExtensionAndResize(imageKind, image, path);
            return new SuccessResult();
        }

        public byte[] ConvertToWebP(byte[] imageBytes)
        {
            var result = _imageDal.ConvertToWebP(imageBytes);
            return result;

        }

        public byte[] ConvertToWebP(byte[] imageBytes, ImageKind imageKind, int w = 0, int h = 0)
        {
            var result = _imageDal.ConvertToWebP(imageBytes, imageKind, w, h);
            return result;
        }

        public IResult CreateImageInFolder(ImageKind imageKind, Image image, string originalPath, string newPath, int w = 0, int h = 0)
        {
            _imageDal.CreateImageInFolder(imageKind, image, originalPath, newPath, w, h);
            return new SuccessResult();
        }

        public IResult Delete(int Id)
        {
            _imageDal.Delete(Id);
            return new SuccessResult();
        }

        public IResult DeleteKind(int Id)
        {
            _imageDal.DeleteKind(Id);
            return new SuccessResult();
        }

        public IDataResult<IEnumerable<ImageKind>> GetAllKind()
        {
            return new SuccessDataResult<IEnumerable<ImageKind>>(_imageDal.GetAllKind());
        }

        public IDataResult<ImageKind> GetByIdImageKind(int imageKindId)
        {
            return new SuccessDataResult<ImageKind>(_imageDal.GetByIdImageKind(imageKindId));
        }

        public IDataResult<ImageResource> GetForTranslator(int id, int languageId)
        {
            return new SuccessDataResult<ImageResource>(_imageDal.GetForTranslator(id, languageId));
        }

        public IDataResult<ImageResource> GetItem(int id, int languageId)
        {
            return new SuccessDataResult<ImageResource>(_imageDal.GetItem(id, languageId));
        }

        public IDataResult<ImageKind> GetKind(int imageKindId, string imageKindName)
        {
            return new SuccessDataResult<ImageKind>(_imageDal.GetKind(imageKindId, imageKindName));
        }

        public IDataResult<IEnumerable<ImageTranslationMatrix>> GetTranslationArray(int languageId, int imageKindId, int moduleContentId)
        {
            return new SuccessDataResult<IEnumerable<ImageTranslationMatrix>>(_imageDal.GetTranslationArray(languageId, imageKindId, moduleContentId));
        }

        public IDataResult<IEnumerable<ImageTranslationMatrix>> GetTranslationArray(int languageId)
        {
            return new SuccessDataResult<IEnumerable<ImageTranslationMatrix>>(_imageDal.GetTranslationArray(languageId));
        }

        public IDataResult<List<Image>> ImageListGetByImageKindId(ImageKind imageKind)
        {
            return new SuccessDataResult<List<Image>>(_imageDal.ImageListGetByImageKindId(imageKind));
        }

        public IResult InsertOrUpdate(ImageResource imageResource)
        {
            _imageDal.InsertOrUpdate(imageResource);
            return new SuccessResult();
        }

        public IResult ThumbPrefixFunction(ImageKind imageKind, Image image, string originalPath, string thumbPah, string thumbName)
        {
            _imageDal.ThumbPrefixFunction(imageKind, image, originalPath, thumbPah, thumbName);
            return new SuccessResult();
        }

        public IResult Update(ImageResource imageResource)
        {
            _imageDal.Update(imageResource);
            return new SuccessResult();
        }

        public IResult UpdateKind(ImageKind kind)
        {
            _imageDal.UpdateKind(kind);
            return new SuccessResult();
        }

        public IResult WriteImageFile(ImageResource image, IFormFile uploadingImage, string path)
        {
            _imageDal.WriteImageFile(image, uploadingImage, path);
            return new SuccessResult();
        }
        public IDataResult<string> WriteImageFile(IFormFile uploadingImage, string PathFolder, string path)
        {
            return new SuccessDataResult<string>(_imageDal.WriteImageFile(uploadingImage, "PathFolder", path));
        }

        IDataResult<IEnumerable<Image>> IImageService.GetAll()
        {
            return new SuccessDataResult<IEnumerable<Image>>(_imageDal.GetAll());
        }
    }
}
