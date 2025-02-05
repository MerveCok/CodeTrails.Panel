using FluentValidation;
using CodeTrails.Entities;

namespace CodeTrails.Business.ValidationRules.FluentValidation
{
    public class SeoValidator : AbstractValidator<Seo>
    {
        public SeoValidator()
        {
            RuleFor(p => p.SeoTypeId).NotEmpty().WithMessage("nOT eMPTY");
            RuleFor(p => p.LanguageId).NotEmpty();
            RuleFor(p => p.RouteValues.Length).LessThan(500);
            RuleFor(p => p.Title.Length).LessThan(250);
            RuleFor(p => p.Keywords.Length).LessThan(250);
            RuleFor(p => p.Path.Length).LessThan(300);
            RuleFor(p => p.PathToRedirect.Length).LessThan(500);
        }
    }
}
