using App.DTOs.Attachments;
using FluentValidation;

namespace App.Validators
{
    public class AttachmentCreateDtoValidator : AbstractValidator<AttachmentCreateDto>
    {
        public AttachmentCreateDtoValidator()
        {
            RuleFor(x=> x.AssignmentId)
                .NotEmpty().WithMessage("Görev seçimi zorunludur.");

            RuleFor(x=> x.File)
                .NotNull().WithMessage("Dosya seçimi zorunludur.");

            When(x => x.File != null, () =>
            {
                RuleFor(x => x.File.Length).GreaterThan(0).WithMessage("Dosya boş olamaz.")
                    .LessThanOrEqualTo(10 * 1024 * 1024).WithMessage("Dosya boyutu 10 MB'den büyük olamaz.");

                RuleFor(x=> x.File.FileName).Must(fileName =>
                {
                    var extension = Path.GetExtension(fileName).ToLowerInvariant();

                    return new[] { ".pdf", ".doc", ".docx", ".xls", ".xlsx" }.Contains(extension);
                })
                .WithMessage("Geçersiz dosya türü. Sadece pdf, doc, docx, xls ve xlsx dosyaları kabul edilir.");
            });
        }
    }
}
