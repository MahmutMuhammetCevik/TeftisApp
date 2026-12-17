using Core.DTOs.AssignmentTracks;
using FluentValidation;

namespace Core.Validators.AssignmentTrackValidators
{
    public class AssignmentTrackCreateDtoValidator : AbstractValidator<AssignmentTrackCreateDto>
    {
        public AssignmentTrackCreateDtoValidator()
        {
            RuleFor(x => x.AssignmentId).NotEmpty().WithMessage("Görev seçilemedi.");

            RuleFor(x => x.Description).NotEmpty()
                .WithMessage("Açıklama boş bırakılamaz.")
                .MaximumLength(2000)
                .WithMessage("Açıklama en fazla 2000 karakter olmalıdır.");
        }
    }
}
