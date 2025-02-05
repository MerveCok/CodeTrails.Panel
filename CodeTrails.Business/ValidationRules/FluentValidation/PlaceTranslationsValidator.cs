using CodeTrails.Entities.TransferEntities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeTrails.Business.ValidationRules.FluentValidation
{
    public class PlaceTranslationsValidator : AbstractValidator<PlaceTranslation>
    {
        public PlaceTranslationsValidator()
        {
            RuleFor(p => p.LanguageId).NotEmpty().WithMessage("nOT eMPTY");
            RuleFor(p => p.Seo.Path).NotEmpty().WithMessage("nOT eMPTY");
        }

    }
}
