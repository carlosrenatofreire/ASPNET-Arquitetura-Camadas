using Architetura.Business.Models.Internals.Entities;
using Arquitetura.Helper.StaticVariables;
using FluentValidation;

namespace Architetura.Business.Validations.Entities
{
    public class VehicleValidation : AbstractValidator<Vehicle>
    {
        public VehicleValidation()
        {
            RuleFor(v => v.Brand)
                .NotEmpty().WithMessage(MessageHelper.Required())
                .MaximumLength(GeneralVariableHelper.NameDefaultMaxLength).WithMessage(MessageHelper.MaxLength());

            RuleFor(v => v.Model)
                .NotEmpty().WithMessage(MessageHelper.Required())
                .MaximumLength(GeneralVariableHelper.NameDefaultMaxLength).WithMessage(MessageHelper.MaxLength());

            RuleFor(v => v.Plate)
                .NotEmpty().WithMessage(MessageHelper.Required())
                .MaximumLength(GeneralVariableHelper.PlateMaxLength).WithMessage(MessageHelper.MaxLength());

            RuleFor(v => v.ManufactureYear)
                .GreaterThan(GeneralVariableHelper.VehicleMinManufactureYear)
                    .WithMessage(MessageHelper.VehicleManufactureYearMin())
                .LessThanOrEqualTo(DateTime.Now.Year + 1)
                    .WithMessage(MessageHelper.VehicleManufactureYearMax());

            RuleFor(v => v.FuelTypeId)
                .NotEmpty().WithMessage(MessageHelper.Required());

            RuleFor(v => v.StatusId)
                .NotEmpty().WithMessage(MessageHelper.Required());

            RuleFor(v => v.DailyRate)
                .GreaterThan(0).WithMessage(MessageHelper.MustBePositive());

            RuleFor(v => v.RegisterDate)
                .NotEmpty().WithMessage(MessageHelper.Required());

            RuleFor(v => v.CreatedBy)
                .NotEmpty().WithMessage(MessageHelper.Required())
                .MaximumLength(GeneralVariableHelper.CreatedByMaxLength).WithMessage(MessageHelper.MaxLength());

            RuleFor(v => v.ChangedBy)
                .MaximumLength(GeneralVariableHelper.ChangedByMaxLength).WithMessage(MessageHelper.MaxLength())
                .When(v => v.ChangedBy != null);
        }
    }

}
