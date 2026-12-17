using Core.Enums;

namespace Core.DTOs.Assignments
{
    public class AssignmentCreateDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public WorkStatus WorkStatus { get; set; }
        public Guid InspectorId { get; set; }
        public Guid DepartmentId { get; set; }
    }
}
