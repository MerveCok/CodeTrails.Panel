namespace CodeTrails.Core.Languages.Seo
{
    public interface ISeoService
    {
        string SeoPathCheckAmdFix(string path, int id);
        void SeoTableIdsAndLanguageUpdate(int tableMainId, int tableTranslationId, int languageId, int seoId);
    }
}