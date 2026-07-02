using Architetura.Business.Models.Internals.Auxiliaries;
using Arquitetura.Helper.StaticVariables;
using FluentValidation;

namespace Architetura.Business.Validations.Auxiliaries
{
    public class AppLogValidation : AbstractValidator<AppLog>
    {
        public AppLogValidation()
        {
            RuleFor(a => a.LogType)
                .IsInEnum().WithMessage(MessageHelper.InvalidValue());

            RuleFor(a => a.Endpoint)
                .NotEmpty().WithMessage(MessageHelper.Required());

            RuleFor(a => a.VerbType)
                .IsInEnum().WithMessage(MessageHelper.InvalidValue());

            RuleFor(a => a.Ip)
                .NotEmpty().WithMessage(MessageHelper.Required());

            RuleFor(a => a.RegisterDate)
                .NotEmpty().WithMessage(MessageHelper.Required());
        }
    }
}
