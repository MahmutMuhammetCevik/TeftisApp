using Core.DTOs.AssignmentTracks;
using FluentValidation;

namespace Core.Validators.AssignmentTrackValidators
{
    public class AssignmentTrackStatusUpdateDtoValidator : AbstractValidator<AssignmentTrackStatusUpdateDto>
    {
        public AssignmentTrackStatusUpdateDtoValidator()
        {
            RuleFor(x => x.WorkStatus).NotEmpty().WithMessage("Durum seçilemedi.");
        }
    }
}
