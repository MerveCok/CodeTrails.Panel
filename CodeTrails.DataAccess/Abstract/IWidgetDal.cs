using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using System.Collections.Generic;

namespace CodeTrails.DataAccess.Abstract
{
    public interface IWidgetDal 
    {
        List<WidgetModel> GetWidgets(List<Entities.Language> languages);
        WidgetTranslation GetWidgetTranslation(int langId, int id);
        void Add(WidgetTranslation widgetTranslation);
        void Delete(int Id);
        void Update(WidgetTranslation widgetTranslation);
        string GetContent(string key);
    }
}
