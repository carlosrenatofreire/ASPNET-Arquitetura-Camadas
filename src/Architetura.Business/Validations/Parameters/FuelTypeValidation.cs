using Architetura.Business.Models.Internals.Parameters;
using Arquitetura.Helper.StaticVariables;
using FluentValidation;

namespace Architetura.Business.Validations.Parameters
{
    public class FuelTypeValidation : AbstractValidator<FuelType>
    {
        public FuelTypeValidation()
        {
            RuleFor(f => f.Name)
                .NotEmpty().WithMessage(MessageHelper.Required())
                .MaximumLength(GeneralVariableHelper.NameShortMaxLength).WithMessage(MessageHelper.MaxLength());
        }
    }
}
