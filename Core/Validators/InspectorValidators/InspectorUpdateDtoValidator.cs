using Core.DTOs.Inspectors;
using FluentValidation;

namespace Core.Validators.InspectorValidators
{
    public class InspectorUpdateDtoValidator : AbstractValidator<InspectorUpdateDto>
    {
        public InspectorUpdateDtoValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("İsim alanı boş bırakılamaz.")
                .MaximumLength(100).WithMessage("İsim alanı en fazla 100 karakter olabilir.");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Soyisim alanı boş bırakılamaz.")
                .MaximumLength(100).WithMessage("Soyisim alanı en fazla 100 karakter olabilir.");
        }
    }
}
