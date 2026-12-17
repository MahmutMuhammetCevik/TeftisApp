using App.DTOs.Attachments;
using FluentValidation;

namespace App.Validators
{
    public class AttachmentUpdateDtoValidator : AbstractValidator<AttachmentUpdateDto>
    {
        public AttachmentUpdateDtoValidator()
        {
            RuleFor(x=> x.FileName)
                .NotEmpty().WithMessage("Dosya adı boş olamaz.")
                .MaximumLength(255).WithMessage("Dosya adı 255 karakterden uzun olamaz.");
        }
    }
}
