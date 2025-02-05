using CodeTrails.Business.Abstract;
using CodeTrails.Core.Utilities.Results;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using System.Collections.Generic;
using System.Web.Mvc;

namespace CodeTrails.Business.Concrete
{
    public class PageManager : IPageService
    {
        IPageDal _pageDal;
        public PageManager(IPageDal pageDal)
        {
            _pageDal = pageDal;
        }
        public IResult Add(PageTranslation pageTranslation)
        {
            _pageDal.Add(pageTranslation);
            return new SuccessResult();
        }

        public IDataResult<List<Page>> AllPage()
        {
            return new SuccessDataResult<List<Page>>(_pageDal.GetAll());
        }

        public IResult Delete(int Id)
        {
            var page=_pageDal.Get(k => k.PageId == Id);
            _pageDal.Delete(page);
            return new SuccessResult();
        }

        public IDataResult<Page> Find(int id)
        {
            return new SuccessDataResult<Page>(_pageDal.Get(k => k.PageId == id));
        }

        public IDataResult<List<PageModel>> GetAll(List<Language> languages)
        {
            return new SuccessDataResult<List<PageModel>>(_pageDal.GetAll(languages));
        }

        public IDataResult<Seo> GetSeoTypeId(int id)
        {
            return new SuccessDataResult<Seo>(_pageDal.GetSeoTypeId(id));
        }

        public IDataResult<PageTranslation> GetTranslation(int id,int languageId)
        {
            return new SuccessDataResult<PageTranslation>(_pageDal.GetTranslation(id, languageId));
        }

        public IDataResult<List<SelectListItem>> SeoTypeList()
        {
            return new SuccessDataResult<List<SelectListItem>>(_pageDal.SeoTypeList());
        }

        public IResult Update(PageTranslation pageTranslation, Seo seo)
        {
            _pageDal.Update(pageTranslation, seo);
            return new SuccessResult();
        }
    }
}
