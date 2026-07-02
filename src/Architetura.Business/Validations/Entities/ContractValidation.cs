using Architetura.Business.Models.Internals.Entities;
using Arquitetura.Helper.StaticVariables;
using FluentValidation;

namespace Architetura.Business.Validations.Entities
{
    public class ContractValidation : AbstractValidator<Contract>
    {
        public ContractValidation()
        {
            RuleFor(c => c.CustomerId)
                .NotEmpty().WithMessage(MessageHelper.Required());

            RuleFor(c => c.VehicleId)
                .NotEmpty().WithMessage(MessageHelper.Required());

            RuleFor(c => c.StartDate)
                .NotEmpty().WithMessage(MessageHelper.Required());

            RuleFor(c => c.EndDate)
                .NotEmpty().WithMessage(MessageHelper.Required())
                .GreaterThan(c => c.StartDate).WithMessage(MessageHelper.EndDateMustBeAfterStartDate());

            RuleFor(c => c.StartMileage)
                .GreaterThanOrEqualTo(0).WithMessage(MessageHelper.MustNotBeNegative());

            RuleFor(c => c.EndMileage)
                .GreaterThanOrEqualTo(c => c.StartMileage)
                    .WithMessage(MessageHelper.ContractEndMileageMustBeGreaterOrEqual())
                .When(c => c.EndMileage.HasValue);

            RuleFor(c => c.TotalAmount)
                .GreaterThanOrEqualTo(0).WithMessage(MessageHelper.MustNotBeNegative())
                .When(c => c.TotalAmount.HasValue);

            RuleFor(c => c.Status)
                .NotEmpty().WithMessage(MessageHelper.Required())
                .MaximumLength(GeneralVariableHelper.StatusMaxLength).WithMessage(MessageHelper.MaxLength())
                .Must(s => s is GeneralVariableHelper.ContractStatusActive
                           or GeneralVariableHelper.ContractStatusClosed
                           or GeneralVariableHelper.ContractStatusCanceled)
                .WithMessage(MessageHelper.ContractStatusInvalid());

            RuleFor(c => c.RegisterDate)
                .NotEmpty().WithMessage(MessageHelper.Required());

            RuleFor(c => c.CreatedBy)
                .NotEmpty().WithMessage(MessageHelper.Required())
                .MaximumLength(GeneralVariableHelper.CreatedByMaxLength).WithMessage(MessageHelper.MaxLength());

            RuleFor(c => c.ChangedBy)
                .MaximumLength(GeneralVariableHelper.ChangedByMaxLength).WithMessage(MessageHelper.MaxLength())
                .When(c => c.ChangedBy != null);
        }
    }
}
