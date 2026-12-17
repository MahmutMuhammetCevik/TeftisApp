using Core.DTOs.Inspectors;
using Core.Entities;
using Microsoft.AspNetCore.Mvc;
using Persistence.UnitOfWorks;

namespace App.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InspectorsController : ControllerBase
    {
       private readonly IUnitOfWork _unitOfWork;

       public InspectorsController(IUnitOfWork unitOfWork)
       {
           _unitOfWork = unitOfWork;
       }

       [HttpGet]
       public async Task<IActionResult> GetAll()
       {
           var inspectors = await _unitOfWork.Inspectors.GetAllAsync();

           var result = inspectors.Select(x=> new InspectorDto
           {
               Id = x.Id,
               FirstName = x.FirstName,
               LastName = x.LastName
           }).ToList();
           return Ok(result);
       }

       [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var inspector = await _unitOfWork.Inspectors.GetByIdAsync(id);

            if (inspector == null)
            {
                return NotFound("Müfettiş bulunamadı.");
            }

            var result = new InspectorDto
            {
                Id = inspector.Id,
                FirstName = inspector.FirstName,
                LastName = inspector.LastName,
                IsActive = inspector.IsActive
            };

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] InspectorCreateDto inspectorDto)
        {
            var inspector = new Inspector
            {
                Id = Guid.NewGuid(),
                FirstName = inspectorDto?.FirstName ?? string.Empty,
                LastName = inspectorDto?.LastName ?? string.Empty,
                IsActive = inspectorDto?.IsActive ?? true,
                CreatedDate = DateTime.UtcNow
            };

            await _unitOfWork.Inspectors.AddAsync(inspector);
            await _unitOfWork.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = inspector.Id }, new InspectorDto
            {
                Id = inspector.Id,
                FirstName = inspector.FirstName,
                LastName = inspector.LastName,
                IsActive = inspector.IsActive
            });
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] InspectorUpdateDto inspectorDto)
        {
            var inspector = await _unitOfWork.Inspectors.GetByIdAsync(id);

            if (inspector == null)
            {
                return NotFound("Müfettiş bulunamadı.");
            }

            inspector.FirstName = inspectorDto?.FirstName ?? string.Empty;
            inspector.LastName = inspectorDto?.LastName ?? string.Empty;
            inspector.IsActive = inspectorDto?.IsActive ?? true;
            inspector.UpdatedDate = DateTime.UtcNow;

            await _unitOfWork.Inspectors.UpdateAsync(inspector);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id:guid}/status")]
        public async Task<IActionResult> Delete(Guid id, [FromBody] bool isActive)
        {
            var inspector = await _unitOfWork.Inspectors.GetByIdAsync(id);

            if (inspector == null)
            {
                return NotFound("Müfettiş bulunamadı.");
            }

            if (!inspector.IsActive)
            {
                return BadRequest("Müfettiş zaten pasif durumda.");
            }

            inspector.IsActive = false;
            inspector.UpdatedDate = DateTime.UtcNow;

            await _unitOfWork.Inspectors.UpdateAsync(inspector);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }

        [HttpPatch("{id:guid}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] InspectorStatusUpdateDto statusDto)
        {
            var inspector = await _unitOfWork.Inspectors.GetByIdAsync(id);

            if (inspector == null)
            {
                return NotFound("Müfettiş bulunamadı.");
            }

            inspector.IsActive = statusDto?.IsActive ?? true;
            inspector.UpdatedDate = DateTime.UtcNow;

            await _unitOfWork.Inspectors.UpdateAsync(inspector);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }
    }
}
