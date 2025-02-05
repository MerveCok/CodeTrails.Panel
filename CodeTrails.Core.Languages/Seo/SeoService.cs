using CodeTrails.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace CodeTrails.Core.Languages.Seo
{
    public class SeoService : ISeoService
    {
        private readonly MerAppDbContext _context;

        public SeoService(MerAppDbContext context)
        {
            _context = context;
        }

        public string? SeoPathCheckAmdFix(string path, int id)
        {
            if (_context.Seo.Any(x => x.SeoId != id && x.Path.ToLower().Equals(path.ToLower())))
            {
                var index = 1;
                while (_context.Seo.Any(x => x.SeoId != id && x.Path.ToLower().Equals(path.ToLower())))
                {
                    path += "-" + index;
                    index++;
                }
            }
            return path;
        }

        public void SeoTableIdsAndLanguageUpdate(int tableMainId, int tableTranslationId, int languageId,int seoId)
        {
            var seo = _context.Seo.FirstOrDefault(x => x.SeoId == seoId);
            if (seo != null)
            {
                seo.TableMainId = tableMainId;
                seo.TableTranslationId = tableTranslationId;
                seo.LanguageId = languageId;
                _context.Entry(seo).State = EntityState.Modified;
                _context.SaveChanges();
            }
        }
    }
}