using Core.DTOs.InformationRequests;
using FluentValidation;

namespace Core.Validators.InformationRequestValidators
{
    public class InformationRequestUpdateDtoValidator : AbstractValidator<InformationRequestUpdateDto>
    {
        public InformationRequestUpdateDtoValidator()
        {
            RuleFor(x => x.Subject).NotEmpty().WithMessage("Bilgi talebi başlığı gereklidir.")
                .MaximumLength(200).WithMessage("Bilgi talebi başlığı maksimum 200 karakter olabilir.");

            RuleFor(x => x.Description).NotEmpty().WithMessage("Açıklama gereklidir.")
                .MaximumLength(2000).WithMessage("Açıklama maksimum 2000 karakter olabilir.");

            RuleFor(x => x.RequestDate).NotEmpty().WithMessage("Talep tarihi gereklidir.");

            RuleFor(x => x.DepartmentId).NotEmpty().WithMessage("Başakanlık ismi gereklidir.");
        }
    }
}
