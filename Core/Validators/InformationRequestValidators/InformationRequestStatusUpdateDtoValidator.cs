using Core.DTOs.InformationRequests;
using FluentValidation;

namespace Core.Validators.InformationRequestValidators
{
    public class InformationRequestStatusUpdateDtoValidator : AbstractValidator<InformationRequestStatusUpdateDto>
    {
        public InformationRequestStatusUpdateDtoValidator()
        {
            RuleFor(x => x.ResponseDate).NotNull()
                .WithMessage("Cevap tarihi gereklidir.")
                .When(x => !x.IsCompleted)
                .WithMessage("Cevap tarihi, talep tamamlanmadığı sürece gereklidir.");

            RuleFor(x=>x.ResponseDate).Null()
                .WithMessage("Tamamlanmamış taleplerde cevap tarihi olmamalıdır.")
                .When(x => !x.IsCompleted)
                .WithMessage("Tamamlanmamış taleplerde cevap tarihi olmamalıdır.");
        }
    }
}
