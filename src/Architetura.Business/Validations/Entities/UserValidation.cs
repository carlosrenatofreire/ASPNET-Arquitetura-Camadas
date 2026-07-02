using Architetura.Business.Models.Internals.Entities;
using Arquitetura.Helper.StaticVariables;
using FluentValidation;

namespace Architetura.Business.Validations.Entities
{
    public class UserValidation : AbstractValidator<User>
    {
        public UserValidation()
        {
            RuleFor(u => u.Name)
                .NotEmpty().WithMessage(MessageHelper.Required())
                .Length(GeneralVariableHelper.NameMinLength, GeneralVariableHelper.NameLongMaxLength)
                    .WithMessage(MessageHelper.MinMaxLength());

            RuleFor(u => u.UserName)
                .NotEmpty().WithMessage(MessageHelper.Required())
                .Length(GeneralVariableHelper.UserNameMinLength, GeneralVariableHelper.UserNameMaxLength)
                    .WithMessage(MessageHelper.MinMaxLength());

            RuleFor(u => u.Email)
                .NotEmpty().WithMessage(MessageHelper.Required())
                .EmailAddress().WithMessage(MessageHelper.InvalidEmail())
                .MaximumLength(GeneralVariableHelper.EmailMaxLength).WithMessage(MessageHelper.MaxLength());

            RuleFor(u => u.Password)
                .NotEmpty().WithMessage(MessageHelper.Required())
                .MinimumLength(GeneralVariableHelper.PasswordMinLength).WithMessage(MessageHelper.MinLength());
        }
    }

}
