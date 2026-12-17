using Core.DTOs.Departments;
using FluentValidation;

namespace Core.Validators.DepartmentValidators
{
    public class DepartmentStatusUpdateDtoValidator : AbstractValidator<DepartmentStatusUpdateDto>
    {
        public DepartmentStatusUpdateDtoValidator()
        {
            RuleFor(x => x.IsActive).IsInEnum().WithMessage("Geçersiz departman durumu.");
        }
    }
}
