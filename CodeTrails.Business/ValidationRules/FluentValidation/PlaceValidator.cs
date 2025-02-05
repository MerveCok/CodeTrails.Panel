using CodeTrails.Entities;
using CodeTrails.Entities.TransferEntities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeTrails.Business.ValidationRules.FluentValidation
{
    public class PlaceValidator : AbstractValidator<Place>
    {
        public PlaceValidator()
        {
            RuleFor(p => p.PlaceTypeId).NotEmpty().WithMessage("nOT eMPTY");
        }

    }
}
