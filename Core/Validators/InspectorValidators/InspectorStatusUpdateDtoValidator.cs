using Core.DTOs.Inspectors;
using FluentValidation;

namespace Core.Validators.InspectorValidators
{
    public class InspectorStatusUpdateDtoValidator : AbstractValidator<InspectorStatusUpdateDto>
    {
        public InspectorStatusUpdateDtoValidator()
        {
            RuleFor(x => x.IsActive).IsInEnum().WithMessage("Geçersiz müfettiş durumu.");
        }
    }
}
