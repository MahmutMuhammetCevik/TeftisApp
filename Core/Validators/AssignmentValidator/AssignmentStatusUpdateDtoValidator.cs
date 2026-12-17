using Core.DTOs.Assignments;
using FluentValidation;

namespace Core.Validators.AssignmentValidator
{
    public class AssignmentStatusUpdateDtoValidator : AbstractValidator<AssignmentStatusUpdateDto>
    {
        public AssignmentStatusUpdateDtoValidator()
        {
            RuleFor(x => x.WorkStatus).IsInEnum().WithMessage("Geçersiz görev durumu.");
        }
    }
}
