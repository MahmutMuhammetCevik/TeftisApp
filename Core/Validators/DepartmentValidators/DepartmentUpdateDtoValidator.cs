using Core.DTOs.Departments;
using FluentValidation;

namespace Core.Validators.DepartmentValidators
{
    public class DepartmentUpdateDtoValidator : AbstractValidator<DepartmentUpdateDto>
    {
        public DepartmentUpdateDtoValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Birim kodu boş bırakılamaz.")
                .MaximumLength(100);

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Birim adı boş bırakılamaz.")
                .MaximumLength(200);
        }
    }
}
