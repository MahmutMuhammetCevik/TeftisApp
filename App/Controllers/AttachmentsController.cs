using App.DTOs.Attachments;
using Core.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Persistence.UnitOfWorks;

namespace App.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttachmentsController : ControllerBase
    {
       private readonly IUnitOfWork _unitOfWork;
       private readonly IValidator<AttachmentCreateDto> _createValidator;

       public AttachmentsController(IUnitOfWork unitOfWork, IValidator<AttachmentCreateDto> createValidator)
       {
           _unitOfWork = unitOfWork;
           _createValidator = createValidator;
       }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var attachments = await _unitOfWork.Attachments.GetAllAsync();

            var result = attachments.Select(a => new AttachmentDto
            {
                Id = a.Id,
                FileName = a.FileName,
                FilePath = a.FilePath,
                ContentType = a.ContentType,
                FileSize = a.FileSize,
                AssignmentId = a.AssignmentId,
                CreatedTime = a.CreatedDate,
            }).ToList();

            var activeAttachments = attachments.Where(a => a.IsActive).ToList();
            return Ok(activeAttachments);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var attachment = await _unitOfWork.Attachments.GetByIdAsync(id);

            if (attachment == null)
            {
                return NotFound("Dosya bulunamadı.");
            }

            var result = new AttachmentDto
            {
                Id = attachment.Id,
                FileName = attachment.FileName,
                FilePath = attachment.FilePath,
                ContentType = attachment.ContentType,
                FileSize = attachment.FileSize,
                AssignmentId = attachment.AssignmentId,
                CreatedTime = attachment.CreatedDate,
                UpdatedDate = attachment.UpdatedDate,
                IsActive = attachment.IsActive
            };
            return Ok(result);
        }

        [HttpGet("assignments/{assignmentId:guid}")]
        public async Task<IActionResult> GetByAssignmentId(Guid assignmentId)
        {
            var attachments = await _unitOfWork.Attachments.GetAllAsync();

            var result = attachments.Where(a => a.AssignmentId == assignmentId)
                .Select(a => new AttachmentDto
            {
                Id = a.Id,
                FileName = a.FileName,
                FilePath = a.FilePath,
                ContentType = a.ContentType,
                FileSize = a.FileSize,
                AssignmentId = a.AssignmentId,
                CreatedTime = a.CreatedDate,
            }).ToList();
            
            return Ok(result);
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        [RequestFormLimits(MultipartBodyLengthLimit = 10 * 1024 * 1024 + 65536)]
        public async Task<IActionResult> Upload([FromForm] AttachmentCreateDto createDto)
        {
            var validation = await _createValidator.ValidateAsync(createDto);
            
            if (!validation.IsValid)
            {
                return BadRequest(validation.Errors);
            }

            var assignment = await _unitOfWork.Assignments.GetByIdAsync(createDto.AssignmentId);
            
            if (assignment == null)
            {
                return NotFound("Görev bulunamadı.");
            }

            var file = createDto.File;

            var extension = Path.GetExtension(file.FileName);

            var signatures = new Dictionary<string, byte[]>
            {
                [".pdf"] = new byte[] { 0x25, 0x50, 0x44, 0x46 },
                [".doc"] = new byte[] { 0xD0, 0xCF, 0x11, 0xE0 },
                [".docx"] = new byte[] { 0x50, 0x4B, 0x03, 0x04 },
                [".xls"] = new byte[] { 0xD0, 0xCF, 0x11, 0xE0 },
                [".xlsx"] = new byte[] { 0x50, 0x4B, 0x03, 0x04 }
            };

            if (!signatures.TryGetValue(extension.ToLowerInvariant(), out var signature))
            {
                return BadRequest("Geçersiz dosya türü.");
            }

            await using (var stream = file.OpenReadStream())
            {
                var header = new byte[signature.Length];

                var bytesRead = await stream.ReadAsync(header, 0, signature.Length);

                if (bytesRead != signature.Length || !header.SequenceEqual(signature))
                {
                    return BadRequest("Dosya içeriği geçersiz.");
                }
            }

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");

            Directory.CreateDirectory(uploadsFolder);

            var storedFileName = $"{Guid.NewGuid():N}{extension}";
            var fullPath = Path.Combine(uploadsFolder, storedFileName);

            try
            {
                await using (var fileStream = new FileStream(fullPath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

                var attachment = new Attachment
                {
                    Id = Guid.NewGuid(),
                    FileName = file.FileName,
                    FilePath = fullPath,
                    ContentType = extension switch
                    {
                        ".pdf" => "application/pdf",
                        ".doc" => "application/msword",
                        ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                        ".xls" => "application/vnd.ms-excel",
                        ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        _ => "application/octet-stream"
                    },
                    FileSize = file.Length,
                    AssignmentId = createDto.AssignmentId,
                    CreatedDate = DateTime.UtcNow,
                    UpdatedDate = DateTime.UtcNow
                };

                await _unitOfWork.Attachments.AddAsync(attachment);
                await _unitOfWork.SaveChangesAsync();

                return CreatedAtAction(nameof(GetById), new { id = attachment.Id }, new AttachmentDto
                {
                    Id = attachment.Id,
                    FileName = attachment.FileName,
                    FilePath = attachment.FilePath,
                    ContentType = attachment.ContentType,
                    FileSize = attachment.FileSize,
                    AssignmentId = attachment.AssignmentId,
                    CreatedTime = attachment.CreatedDate,
                    
                });
            }
            catch (Exception e)
            {
                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }

                return StatusCode(500, $"Dosya yüklenirken bir hata oluştu: {e.Message}");
            }

        }

        [HttpGet("{id:guid}/download")]
        public async Task<IActionResult> Download(Guid id)
        {
            var attachment = await _unitOfWork.Attachments.GetByIdAsync(id);

            if (attachment == null)
            {
                return NotFound("Dosya kaydı bulunamadı.");
            }

            if (!attachment.IsActive)
            {
                return NotFound("Dosya bulunamadı veya etkin değil.");
            }

            if (string.IsNullOrWhiteSpace(attachment.FilePath))
            {
                return NotFound("Dosya yolu bulunamadı.");
            }

            var fileName = Path.GetFileName(attachment.FilePath);

            var fullPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Uploads",
                fileName
            );

            if (!System.IO.File.Exists(fullPath))
            {
                return NotFound("Fiziksel dosya bulunamadı.");
            }

            var contentType = string.IsNullOrWhiteSpace(attachment.ContentType)
                ? "application/octet-stream"
                : attachment.ContentType;

            return PhysicalFile(
                fullPath,
                contentType,
                Path.GetFileName(attachment.FileName)
            );
        }

        [HttpPatch("{id:guid}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] AttachmentStatusUpdateDto updateDto)
        {
            var attachment = await _unitOfWork.Attachments.GetByIdAsync(id);

            if (attachment == null)
            {
                return NotFound("Dosya kaydı bulunamadı.");
            }

            attachment.IsActive = updateDto.IsActive;
            attachment.UpdatedDate = DateTime.UtcNow;

            await _unitOfWork.Attachments.UpdateAsync(attachment);
            await _unitOfWork.SaveChangesAsync();

            return Ok(new AttachmentDto
            {
                Id = attachment.Id,
                FileName = attachment.FileName,
                FilePath = attachment.FilePath,
                ContentType = attachment.ContentType,
                FileSize = attachment.FileSize,
                AssignmentId = attachment.AssignmentId,
                CreatedTime = attachment.CreatedDate,
                UpdatedDate = attachment.UpdatedDate,
                IsActive = attachment.IsActive
            }+ " Dosya durumu güncellendi.");
        }
    }
}
