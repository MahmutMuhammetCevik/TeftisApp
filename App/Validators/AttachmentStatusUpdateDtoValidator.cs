using App.DTOs.Attachments;
using FluentValidation;

namespace App.Validators
{
    public class AttachmentStatusUpdateDtoValidator : AbstractValidator<AttachmentStatusUpdateDto>
    {
        public AttachmentStatusUpdateDtoValidator()
        {
            RuleFor(x => x.IsActive)
                .NotEmpty().WithMessage("Durum seçimi zorunludur.");
        }
    }
}
