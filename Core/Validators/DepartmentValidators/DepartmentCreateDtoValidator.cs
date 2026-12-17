using Core.DTOs.Departments;
using FluentValidation;

namespace Core.Validators.DepartmentValidators
{
    public class DepartmentCreateDtoValidator : AbstractValidator<DepartmentCreateDto>
    {
        public DepartmentCreateDtoValidator()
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
