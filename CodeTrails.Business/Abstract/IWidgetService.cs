using CodeTrails.Core.Utilities.Results;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using System.Collections.Generic;

namespace CodeTrails.Business.Abstract
{
    public interface IWidgetService
    {
        IDataResult<List<WidgetModel>> GetWidgets(List<Entities.Language> languages);
        IDataResult<WidgetTranslation> GetWidgetTranslation(int langId, int id);
        IResult Add(WidgetTranslation widgetTranslation);
        IResult Delete(int Id);
        IResult Update(WidgetTranslation widgetTranslation);
        IDataResult<string> GetContent(string key);

    }
}
