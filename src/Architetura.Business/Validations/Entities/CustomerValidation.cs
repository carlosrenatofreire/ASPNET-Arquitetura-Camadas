using Architetura.Business.Models.Internals.Entities;
using Arquitetura.Helper.StaticVariables;
using FluentValidation;

namespace Architetura.Business.Validations.Entities
{
    public class CustomerValidation : AbstractValidator<Customer>
    {
        public CustomerValidation()
        {
            RuleFor(c => c.FullName)
                .NotEmpty().WithMessage(MessageHelper.Required())
                .Length(GeneralVariableHelper.NameMinLength, GeneralVariableHelper.NameLongMaxLength)
                    .WithMessage(MessageHelper.MinMaxLength());

            RuleFor(c => c.Email)
                .NotEmpty().WithMessage(MessageHelper.Required())
                .EmailAddress().WithMessage(MessageHelper.InvalidEmail())
                .MaximumLength(GeneralVariableHelper.EmailMaxLength).WithMessage(MessageHelper.MaxLength());

            RuleFor(c => c.Phone)
                .NotEmpty().WithMessage(MessageHelper.Required())
                .MaximumLength(GeneralVariableHelper.PhoneMaxLength).WithMessage(MessageHelper.MaxLength());

            RuleFor(c => c.LicenseNumber)
                .NotEmpty().WithMessage(MessageHelper.Required())
                .MaximumLength(GeneralVariableHelper.LicenseNumberMaxLength).WithMessage(MessageHelper.MaxLength());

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
