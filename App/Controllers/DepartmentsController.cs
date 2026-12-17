using Core.DTOs.Departments;
using Core.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Persistence.UnitOfWorks;

namespace App.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<DepartmentCreateDto> _createValidator;
        private readonly IValidator<DepartmentUpdateDto> _updateValidator;
        private readonly IValidator<DepartmentStatusUpdateDto> _statusUpdateValidator;

        public DepartmentsController(IUnitOfWork unitOfWork, IValidator<DepartmentCreateDto> createValidator, IValidator<DepartmentUpdateDto> updateValidator, IValidator<DepartmentStatusUpdateDto> statusUpdateValidator)
        {
            _unitOfWork = unitOfWork;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
            _statusUpdateValidator = statusUpdateValidator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var departments = await _unitOfWork.Departments.GetAllAsync();

            var result = departments.Select(d => new DepartmentDto
            {
                Id = d.Id,
                Code = d.Code,
                Name = d.Name,
                IsActive = d.IsActive
            }).ToList();

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var department = await _unitOfWork.Departments.GetByIdAsync(id);

            if (department == null)
            {
                return NotFound("Birim bulunamadı.");
            }

            var result = new DepartmentDto
            {
                Id = department.Id,
                Code = department.Code,
                Name = department.Name,
                IsActive = department.IsActive
            };
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DepartmentCreateDto? departmentDto)
        {
            if (departmentDto != null)
            {
                var validationResult = await _createValidator.ValidateAsync(departmentDto);

                if (!validationResult.IsValid)
                {
                    return BadRequest(validationResult.Errors.Select(x=> new
                    {
                        Field = x.PropertyName,
                        Error = x.ErrorMessage
                    }));
                }
            }

            var department = new Department
            {
                Id = Guid.NewGuid(),
                Code = departmentDto?.Code ?? string.Empty,
                Name = departmentDto?.Name ?? string.Empty,
                IsActive = departmentDto?.IsActive ?? true,
                CreatedDate = DateTime.UtcNow,
            };

            await _unitOfWork.Departments.AddAsync(department);
            await _unitOfWork.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = department.Id }, new DepartmentDto
            {
                Id = department.Id,
                Code = department.Code,
                Name = department.Name,
                IsActive = department.IsActive
            });
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] DepartmentUpdateDto? departmentDto)
        {
            if (departmentDto != null)
            {
                var validationResult = await _updateValidator.ValidateAsync(departmentDto);

                if (!validationResult.IsValid)
                {
                    return BadRequest(validationResult.Errors.Select(x => new
                    {
                        Field = x.PropertyName,
                        Error = x.ErrorMessage
                    }));
                }
            }

            var existingDepartment = await _unitOfWork.Departments.GetByIdAsync(id);

            if (existingDepartment == null)
            {
                return NotFound("Birim bulunamadı.");
            }

            existingDepartment.Code = departmentDto?.Code ?? string.Empty;
            existingDepartment.Name = departmentDto?.Name ?? string.Empty;
            existingDepartment.IsActive = departmentDto?.IsActive ?? true;
            existingDepartment.UpdatedDate = DateTime.UtcNow;

            await _unitOfWork.Departments.UpdateAsync(existingDepartment);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id:guid}/status")]
        public async Task<IActionResult> Delete(Guid id, [FromBody] bool isActive)
        {
            var department = await _unitOfWork.Departments.GetByIdAsync(id);

            if (department == null)
            {
                return NotFound("Birim bulunamadı.");
            }

            if (!department.IsActive)
            {
                return BadRequest("Birim zaten pasif durumda.");
            }

            department.IsActive = false;
            department.UpdatedDate = DateTime.UtcNow;

            await _unitOfWork.Departments.DeleteAsync(department);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }

        [HttpPatch("{id:guid}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] DepartmentStatusUpdateDto statusDto)
        {
            var department = await _unitOfWork.Departments.GetByIdAsync(id);

            if (department == null)
            {
                return NotFound("Birim bulunamadı.");
            }

            department.IsActive = statusDto?.IsActive ?? true;
            department.UpdatedDate = DateTime.UtcNow;

            await _unitOfWork.Departments.UpdateAsync(department);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }
    }
}
