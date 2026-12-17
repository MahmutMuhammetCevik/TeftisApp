using Core.DTOs.Assignments;
using Core.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Persistence.UnitOfWorks;

namespace App.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssignmentsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<AssignmentStatusUpdateDto> _statusUpdateValidator;
        private readonly IValidator<AssignmentCreateDto> _createValidator;
        private readonly IValidator<AssignmentUpdateDto> _updateValidator;

        public AssignmentsController(IUnitOfWork unitOfWork, IValidator<AssignmentStatusUpdateDto> statusUpdateValidator, IValidator<AssignmentCreateDto> createValidator, IValidator<AssignmentUpdateDto> updateValidator)
        {
            _unitOfWork = unitOfWork;
            _statusUpdateValidator = statusUpdateValidator;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var assignments = await _unitOfWork.Assignments.GetAllAsync();

            var result = assignments.Select(a => new AssignmentDto
            {
                Id = a.Id,
                Title = a.Title,
                Description = a.Description,
                WorkStatus = a.WorkStatus,
                InspectorId = a.InspectorId,
                DepartmentId = a.DepartmentId,
                CreateDate = a.CreatedDate,
                UpdateDate = a.UpdatedDate
            }).ToList();

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var assignment = await _unitOfWork.Assignments.GetByIdAsync(id);

            if (assignment == null)
            {
                return NotFound("Atama bulunamadı.");
            }

            var result = new AssignmentDto
            {
                Id = assignment.Id,
                Title = assignment.Title,
                Description = assignment.Description,
                WorkStatus = assignment.WorkStatus,
                InspectorId = assignment.InspectorId,
                DepartmentId = assignment.DepartmentId,
                CreateDate = assignment.CreatedDate,
                UpdateDate = assignment.UpdatedDate
            };
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AssignmentCreateDto createDto)
        {
            var validationResult = await _createValidator.ValidateAsync(createDto);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var inspector = await _unitOfWork.Inspectors.GetByIdAsync(createDto.InspectorId);

            if (inspector == null)
            {
                return BadRequest("Müfettiş bulunamadı.");
            }

            var department = await _unitOfWork.Departments.GetByIdAsync(createDto.DepartmentId);

            if (department == null)
            {
                return BadRequest("Başkanlık bulunamadı.");
            }

            var assignment = new Assignment
            {
                Id = Guid.NewGuid(),
                Title = createDto.Title,
                Description = createDto.Description,
                WorkStatus = createDto.WorkStatus,
                InspectorId = createDto.InspectorId,
                DepartmentId = createDto.DepartmentId,
                CreatedDate = DateTime.UtcNow
            };

            await _unitOfWork.Assignments.AddAsync(assignment);
            await _unitOfWork.SaveChangesAsync();

            var result = new AssignmentDto
            {
                Id = assignment.Id,
                Title = assignment.Title,
                Description = assignment.Description,
                WorkStatus = assignment.WorkStatus,
                InspectorId = assignment.InspectorId,
                DepartmentId = assignment.DepartmentId,
                CreateDate = assignment.CreatedDate,
                UpdateDate = assignment.UpdatedDate
            };

            return CreatedAtAction(nameof(GetById), new { id = assignment.Id }, result);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] AssignmentUpdateDto updateDto)
        {
            var assignment = await _unitOfWork.Assignments.GetByIdAsync(id);

            if (assignment == null)
            {
                return NotFound("Görev bulunamadı.");
            }

            var inspector = await _unitOfWork.Inspectors.GetByIdAsync(updateDto.InspectorId);

            if (inspector == null)
            {
                return BadRequest("Müfettiş bulunamadı.");
            }

            var department = await _unitOfWork.Departments.GetByIdAsync(updateDto.DepartmentId);
            if (department == null)
                return BadRequest("Başkanlık bulunamadı.");
            

            var validationResult = await _updateValidator.ValidateAsync(updateDto);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            assignment.Title = updateDto.Title;
            assignment.Description = updateDto.Description;
            assignment.WorkStatus = updateDto.WorkStatus;
            assignment.InspectorId = updateDto.InspectorId;
            assignment.DepartmentId = updateDto.DepartmentId;
            assignment.UpdatedDate = DateTime.UtcNow;

            await _unitOfWork.Assignments.UpdateAsync(assignment);
            await _unitOfWork.SaveChangesAsync();
            
            return NoContent();
        }

        [HttpPatch("{id:guid}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] AssignmentStatusUpdateDto updateDto)
        {
            var validationResult = await _statusUpdateValidator.ValidateAsync(updateDto);

            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors);

            var assignment = await _unitOfWork.Assignments.GetByIdAsync(id);

            if (assignment == null)
            {
                return NotFound("Görev bulunamadı.");
            }

            assignment.WorkStatus = updateDto.WorkStatus;
            assignment.UpdatedDate = DateTime.UtcNow;

            await _unitOfWork.Assignments.UpdateAsync(assignment);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }
    }
}
