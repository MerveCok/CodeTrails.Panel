using CodeTrails.Core.Utilities.Results;
using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeTrails.Business.Abstract
{
    public interface IFaqService
    {
        IDataResult<List<FaqModel>> GetFaqs(List<Entities.Language> languages);
        IDataResult<FaqTranslation> GetFaqTranslation(int langId, int id);
        IResult Update(FaqTranslation faqTranslation);
        IResult Delete(int id);
        IResult Add(FaqTranslation faqTranslation);

    }
}
