using CodeTrails.Business.Abstract;
using CodeTrails.Core.Utilities.Results;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using System.Collections.Generic;

namespace CodeTrails.Business.Concrete
{
    public class WidgetManager : IWidgetService
    {
        IWidgetDal _widgetDal;
        public WidgetManager(IWidgetDal widgetDal)
        {
            _widgetDal = widgetDal;
        }
        public IResult Add(WidgetTranslation widgetTranslation)
        {
            _widgetDal.Add(widgetTranslation);
            return new SuccessResult();
        }

        public IResult Delete(int Id)
        {
            _widgetDal.Delete(Id);
            return new SuccessResult();
        }

        public IDataResult<string> GetContent(string key)
        {
           var result= _widgetDal.GetContent(key);
            if(string.IsNullOrEmpty(result))
            {
                return new ErrorDataResult<string>("Bulunamadı");
            }
            return new SuccessDataResult<string>(message:"Başarılı", data:result);
        }

        public IDataResult<List<WidgetModel>> GetWidgets(List<Entities.Language> languages)
        {
            return new SuccessDataResult<List<WidgetModel>>(_widgetDal.GetWidgets(languages));
        }

        public IDataResult<WidgetTranslation> GetWidgetTranslation(int langId, int id)
        {
           
            return new SuccessDataResult<WidgetTranslation>(_widgetDal.GetWidgetTranslation(langId, id));
        }

        public IResult Update(WidgetTranslation widgetTranslation)
        {
            _widgetDal.Update(widgetTranslation);
            return new SuccessResult();
        }
    }
}
