using Core.DTOs.InformationRequests;
using Core.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Persistence.UnitOfWorks;

namespace App.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InformationRequestsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<InformationRequestCreateDto> _createValidator;
        private readonly IValidator<InformationRequestUpdateDto> _updateValidator;
        private readonly IValidator<InformationRequestStatusUpdateDto> _statusUpdateValidator;

        public InformationRequestsController(IUnitOfWork unitOfWork, IValidator<InformationRequestCreateDto> createValidator, IValidator<InformationRequestUpdateDto> updateValidator, IValidator<InformationRequestStatusUpdateDto> statusUpdateValidator)
        {
            _unitOfWork = unitOfWork;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
            _statusUpdateValidator = statusUpdateValidator;
        }

        [HttpGet("test-error")]
        public IActionResult TestError()
        {
            try
            {
                throw new Exception("Test error occurred.");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Success = false,
                    StatusCode = 500,
                    Message = ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var informationRequests = await _unitOfWork.InformationRequests.GetAllAsync();

            var result = informationRequests.Select(x => new InformationRequestGetDto()
            {
                Id = x.Id,
                Subject = x.Subject,
                Description = x.Description,
                RequestDate = x.RequestDate,
                ResponseDate = x.ResponseDate,
                IsCompleted = x.IsCompleted,
                DepartmentId = x.DepartmentId
            }).ToList();
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var informationRequest = await _unitOfWork.InformationRequests.GetByIdAsync(id);

            if (informationRequest == null)
            {
                return NotFound("Bilgi talebi bulunamadı.");
            }
            
            var result = new InformationRequestGetDto()
            {
                Id = informationRequest.Id,
                Subject = informationRequest.Subject,
                Description = informationRequest.Description,
                RequestDate = informationRequest.RequestDate,
                ResponseDate = informationRequest.ResponseDate,
                IsCompleted = informationRequest.IsCompleted,
                DepartmentId = informationRequest.DepartmentId
            };

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] InformationRequestCreateDto dto)
        {
            var validationResult = await _createValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
            }

            var department = await _unitOfWork.Departments.GetByIdAsync(dto.DepartmentId);
            
            if (department == null)
            {
                return BadRequest("Geçersiz departman bulunamadı.");
            }

            var informationRequest = new InformationRequest()
            {
                Id = Guid.NewGuid(),
                Subject = dto.Subject,
                Description = dto.Description,
                RequestDate = DateTime.UtcNow,
                ResponseDate = null,
                IsCompleted = false,
                DepartmentId = dto.DepartmentId
            };

            await _unitOfWork.InformationRequests.AddAsync(informationRequest);
            await _unitOfWork.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = informationRequest.Id }, new InformationRequestGetDto()
            {
                Id = informationRequest.Id,
                Subject = informationRequest.Subject,
                Description = informationRequest.Description,
                RequestDate = informationRequest.RequestDate,
                ResponseDate = informationRequest.ResponseDate,
                IsCompleted = informationRequest.IsCompleted,
                DepartmentId = informationRequest.DepartmentId
            });
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] InformationRequestUpdateDto dto)
        {
            var informationRequest = await _unitOfWork.InformationRequests.GetByIdAsync(id);

            if (informationRequest == null)
            {
                return NotFound("Bilgi talebi bulunamadı.");
            }

            var validationResult = await _updateValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
            }

            var department = await _unitOfWork.Departments.GetByIdAsync(dto.DepartmentId);

            if (department == null)
            {
                return BadRequest("Belirtilen departman bulunamadı.");
            }

            informationRequest.Subject = dto.Subject;
            informationRequest.Description = dto.Description;
            informationRequest.RequestDate = dto.RequestDate;
            informationRequest.DepartmentId = dto.DepartmentId;

            await _unitOfWork.InformationRequests.UpdateAsync(informationRequest);
            await _unitOfWork.SaveChangesAsync();

            return Ok(new InformationRequestGetDto()
            {
                Id = informationRequest.Id,
                Subject = informationRequest.Subject,
                Description = informationRequest.Description,
                RequestDate = informationRequest.RequestDate,
                ResponseDate = informationRequest.ResponseDate,
                IsCompleted = informationRequest.IsCompleted,
                DepartmentId = informationRequest.DepartmentId
            } + " Bilgi talebi başarıyla güncellendi.");
        }

        [HttpPatch("{id:guid}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] InformationRequestStatusUpdateDto dto)
        {
            var validationResult = await _statusUpdateValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
            }

            var informationRequest = await _unitOfWork.InformationRequests.GetByIdAsync(id);

            if (informationRequest == null)
            {
                return NotFound("Bilgi isteme talebi bulunamadı.");
            }

            informationRequest.IsCompleted = dto.IsCompleted;
            informationRequest.ResponseDate = dto.ResponseDate;

            await _unitOfWork.InformationRequests.UpdateAsync(informationRequest);
            await _unitOfWork.SaveChangesAsync();

            return Ok(new InformationRequestGetDto()
            {
                Id = informationRequest.Id,
                Subject = informationRequest.Subject,
                Description = informationRequest.Description,
                RequestDate = informationRequest.RequestDate,
                ResponseDate = informationRequest.ResponseDate,
                IsCompleted = informationRequest.IsCompleted,
                DepartmentId = informationRequest.DepartmentId
            } + " Bilgi talebi durumu başarıyla güncellendi.");
        }
    }
}
