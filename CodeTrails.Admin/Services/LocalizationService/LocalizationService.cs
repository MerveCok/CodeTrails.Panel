using Microsoft.Extensions.Localization;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace CodeTrails.Services
{
    public class LocalizationService<T> : ILocalizationService<T>
    {
        private readonly IStringLocalizer _localizer;

        public LocalizationService(IStringLocalizerFactory factory)
        {
            var type = typeof(T);
            var assemblyName = new AssemblyName(type.GetTypeInfo().Assembly.FullName);
            var baseName = type.FullName.Split(".").Last(); // TestResource gibi string bir T değeri gelmeli. 
            _localizer = factory.Create(baseName, assemblyName.Name);
        }

        public LocalizedString GetString(string key)
        {
            return _localizer[key];
        }

        public Dictionary<string, string> GetAllStrings()
        {
            return _localizer.GetAllStrings().Select(x => new KeyValuePair<string, string>(x.Name, x.Value))
                .ToDictionary(x => x.Key, x => x.Value);
        }
    }
}
