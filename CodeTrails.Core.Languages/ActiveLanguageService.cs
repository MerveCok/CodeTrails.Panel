using System;
using CodeTrails.Core.Languages;
using Microsoft.AspNetCore.Http;

namespace CodeTrails.Languages
{
    public class ActiveLanguageService : IActiveLanguageService
    {
        private static string langId;
        public ActiveLanguageService(IHttpContextAccessor httpContextAccessor)
        {
            var language = httpContextAccessor.HttpContext?.Items["LanguageId"]?.ToString();
            if (!string.IsNullOrEmpty(language)) { langId = language; }
            if (string.IsNullOrEmpty(language))
            {
                language = httpContextAccessor.HttpContext?.Request?.Query["languageId"].ToString();
                if (!string.IsNullOrEmpty(language)) { langId = language; }
                if (string.IsNullOrEmpty(language))
                {
                    if (!string.IsNullOrEmpty(langId))
                    {
                        LanguageId = Convert.ToInt32(langId);
                    }
                    else
                    {
                        language = "2";
                    }

                }
            }
            if (!(LanguageId > 0))
            {
                LanguageId = Convert.ToInt32(language);
            }
        }

        public int LanguageId { get; private set; }
    }
}

