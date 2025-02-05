using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeTrails.DataAccess.Abstract
{
    public interface IFaqDal
    {
        void Add(FaqTranslation faqTranslation);
        void Delete(int id);
        List<FaqModel> GetFaqs(List<Entities.Language> languages);
        FaqTranslation GetFaqTranslation(int langId, int id);
        void Update(FaqTranslation faqTranslation);
    }
}
