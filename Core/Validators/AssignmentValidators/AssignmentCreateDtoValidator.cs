using Core.DTOs.Assignments;
using FluentValidation;

namespace Core.Validators.AssignmentValidators
{
    public class AssignmentCreateDtoValidator : AbstractValidator<AssignmentCreateDto>
    {
        public AssignmentCreateDtoValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Görev başlığı gereklidir.").MaximumLength(200);
            RuleFor(x => x.Description).NotEmpty().WithMessage("Açıklama gereklidir.").MaximumLength(2000);
            RuleFor(x => x.WorkStatus).IsInEnum().WithMessage("Geçersiz iş durumu.");
            RuleFor(x => x.InspectorId).NotEmpty().WithMessage("Müfettiş seçilmelidir.");
            RuleFor(x => x.DepartmentId).NotEmpty().WithMessage("Başakanlık ismi gereklidir.");
        }
    }
}
