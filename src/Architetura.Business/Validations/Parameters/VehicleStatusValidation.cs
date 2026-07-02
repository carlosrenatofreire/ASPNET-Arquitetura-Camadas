using Architetura.Business.Models.Internals.Parameters;
using Arquitetura.Helper.StaticVariables;
using FluentValidation;

namespace Architetura.Business.Validations.Parameters
{
    public class VehicleStatusValidation : AbstractValidator<VehicleStatus>
    {
        public VehicleStatusValidation()
        {
            RuleFor(v => v.Name)
                .NotEmpty().WithMessage(MessageHelper.Required())
                .MaximumLength(GeneralVariableHelper.NameShortMaxLength).WithMessage(MessageHelper.MaxLength());

            RuleFor(v => v.Description)
                .MaximumLength(GeneralVariableHelper.DescriptionMaxLength).WithMessage(MessageHelper.MaxLength())
                .When(v => v.Description != null);
        }
    }
}
