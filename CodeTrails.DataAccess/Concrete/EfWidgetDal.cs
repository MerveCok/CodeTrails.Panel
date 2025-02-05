using CodeTrails.Core.Languages;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CodeTrails.DataAccess.Concrete
{
    public class EfWidgetDal : IWidgetDal
    {
        private readonly MerAppDbContext _context;
        private readonly IActiveLanguageService _languageService;
        public EfWidgetDal(MerAppDbContext context, IActiveLanguageService languageService)
        {
            _context = context;
            _languageService = languageService;
        }
        public void Add(WidgetTranslation widgetTranslation)
        {
            _context.Add(widgetTranslation);
            _context.SaveChanges();
        }

        public void Delete(int Id)
        {
            var widget = _context.Widgets
                 .Include(k => k.WidgetTranslations)
                 .FirstOrDefault(k => k.WidgetId == Id);
            if (widget != null)
            {
                _context.RemoveRange(widget.WidgetTranslations);
                _context.Remove(widget);
                _context.SaveChanges();
            }
        }

        public string? GetContent(string key)
        {
            var widgetContent = _context.WidgetTranslations
                 .Include(x => x.Widget)
                 .Where(p => p.Widget.WidgetKey == key && p.LanguageId == _languageService.LanguageId)
                 .Select(x => x.WidgetContent)
                 .FirstOrDefault();
            return widgetContent;
        }

        public List<WidgetModel> GetWidgets(List<Entities.Language> languages)
        {
            var widgets = _context.Widgets
                .Include(k=>k.WidgetTranslations)
                .ToList();
            var widgetModels = new List<WidgetModel>();
            foreach (var widget in widgets)
            {
                var a = new Dictionary<int, bool>();
                foreach (var lang in languages)
                {
                    if ((widget.WidgetTranslations.Count(p => p.LanguageId == lang.LanguageId)) > 0)
                    {
                        a.Add(lang.LanguageId, true);
                    }
                    else
                    {
                        a.Add(lang.LanguageId, false);
                    }
                }
                var widgetName = widget.WidgetTranslations
                    .Where(x => x.LanguageId == _languageService.LanguageId)
                    .Select(x => x.Title)
                    .FirstOrDefault();
                
                widgetModels.Add(new WidgetModel()
                {
                    WidgetId = widget.WidgetId,
                    WidgetKey = widget.WidgetKey,
                    Title = string.IsNullOrEmpty(widgetName) ? widget.WidgetId.ToString() : widgetName,
                    TranslationArr = a,
                });
            }
            return widgetModels;
        }

        public WidgetTranslation GetWidgetTranslation(int langId, int id)
        {
            var widgetTranslation = _context.WidgetTranslations
                .Include(x => x.Widget)
                .Where(p => p.Widget.WidgetId == id && p.LanguageId == langId)
                .FirstOrDefault();
            if(widgetTranslation is null)
            {

                    var widget = _context.Widgets.FirstOrDefault(x => x.WidgetId == id);
                    widgetTranslation = new WidgetTranslation()
                    {
                        Widget = widget,
                        LanguageId = langId,
                        WidgetId = id
                    };

            }
            return widgetTranslation;
        }

        public void Update(WidgetTranslation widgetTranslation)
        {
            _context.WidgetTranslations.Update(widgetTranslation);
            _context.SaveChanges();
        }
    }
}
