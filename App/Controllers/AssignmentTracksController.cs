using Core.DTOs.AssignmentTracks;
using Core.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Persistence.UnitOfWorks;

namespace App.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AssignmentTracksController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<AssignmentTrackCreateDto> _createValidator;
        private readonly IValidator<AssignmentTrackUpdateDto> _updateValidator;
        private readonly IValidator<AssignmentTrackStatusUpdateDto> _statusUpdateValidator;

        public AssignmentTracksController(IUnitOfWork unitOfWork, IValidator<AssignmentTrackCreateDto> createValidator, IValidator<AssignmentTrackUpdateDto> updateValidator, IValidator<AssignmentTrackStatusUpdateDto> statusUpdateValidator)
        {
            _unitOfWork = unitOfWork;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
            _statusUpdateValidator = statusUpdateValidator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var assignmentTracks = await _unitOfWork.AssignmentTracks.GetAllAsync();

            var result = assignmentTracks.Select(x => new AssignmentTrackDto
            {
                Id = x.Id,
                AssignmentId = x.AssignmentId,
                Description = x.Description,
                CreatedDate = x.CreatedDate,
                UpdatedDate = x.UpdatedDate
            }).ToList();
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var assignmentTrack = await _unitOfWork.AssignmentTracks.GetByIdAsync(id);

            if (assignmentTrack == null)
            {
                return NotFound("Atama takibi bulunamadı.");
            }
            var result = new AssignmentTrackDto
            {
                Id = assignmentTrack.Id,
                AssignmentId = assignmentTrack.AssignmentId,
                Description = assignmentTrack.Description,
                CreatedDate = assignmentTrack.CreatedDate,
                UpdatedDate = assignmentTrack.UpdatedDate
            };
            return Ok(result);
        }

        [HttpGet("assignment/{assignmentId:guid}")]
        public async Task<IActionResult> GetByAssignmentId(Guid assignmentId)
        {
            var assignmentTracks = await _unitOfWork.AssignmentTracks.GetAllAsync();

            var result = assignmentTracks
                .Where(x => x.AssignmentId == assignmentId)
                .Select(x => new AssignmentTrackDto
            {
                Id = x.Id,
                AssignmentId = x.AssignmentId,
                Description = x.Description,
                CreatedDate = x.CreatedDate,
                UpdatedDate = x.UpdatedDate
            }).ToList();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AssignmentTrackCreateDto createDto)
        {
            var validationResult = await _createValidator.ValidateAsync(createDto);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var assignment = await _unitOfWork.Assignments.GetByIdAsync(createDto.AssignmentId);

            if (assignment == null)
            {
                return NotFound("Atama bulunamadı.");
            }

            var assignmentTrack = new AssignmentTrack
            {
                Id = Guid.NewGuid(),
                AssignmentId = createDto.AssignmentId,
                Description = createDto.Description,
                CreatedDate = DateTime.UtcNow,
            };

            await _unitOfWork.AssignmentTracks.AddAsync(assignmentTrack);
            await _unitOfWork.SaveChangesAsync();

            var result = new AssignmentTrackDto
            {
                Id = assignmentTrack.Id,
                AssignmentId = assignmentTrack.AssignmentId,
                Description = assignmentTrack.Description,
                CreatedDate = assignmentTrack.CreatedDate,
            };

            return CreatedAtAction(nameof(GetById), new { id = assignmentTrack.Id }, result);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] AssignmentTrackUpdateDto updateDto)
        {
           var assignmentTrack = await _unitOfWork.AssignmentTracks.GetByIdAsync(id);

            if (assignmentTrack == null)
            {
                return NotFound("Atama takibi bulunamadı.");
            }

            var validationResult = await _updateValidator.ValidateAsync(updateDto);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            assignmentTrack.Description = updateDto.Description;
            assignmentTrack.UpdatedDate = DateTime.UtcNow;

            await _unitOfWork.AssignmentTracks.UpdateAsync(assignmentTrack);
            await _unitOfWork.SaveChangesAsync();

            var result = new AssignmentTrackDto
            {
                Id = assignmentTrack.Id,
                AssignmentId = assignmentTrack.AssignmentId,
                Description = assignmentTrack.Description,
                CreatedDate = assignmentTrack.CreatedDate,
                UpdatedDate = assignmentTrack.UpdatedDate
            };

            return Ok(result);
        }

        [HttpPatch("{id:guid}")]
        public async Task<IActionResult> Patch(Guid id, [FromBody] AssignmentTrackStatusUpdateDto statusUpdateDto)
        {
            var validation = await _statusUpdateValidator.ValidateAsync(statusUpdateDto);

            if (!validation.IsValid)
            {
                return BadRequest(validation.Errors);
            }

            var track = await _unitOfWork.AssignmentTracks.GetByIdAsync(id);

            if (track == null)
            {
                return NotFound("Atama takibi bulunamadı.");
            }

            track.WorkStatus = statusUpdateDto.WorkStatus;
            track.UpdatedDate = DateTime.UtcNow;

            await _unitOfWork.AssignmentTracks.UpdateAsync(track);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }
    }
}
