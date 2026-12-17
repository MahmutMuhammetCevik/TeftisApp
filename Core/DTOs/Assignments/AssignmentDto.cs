using Core.Enums;

namespace Core.DTOs.Assignments
{
    public class AssignmentDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public WorkStatus WorkStatus { get; set; }
        public Guid InspectorId { get; set; }
        public Guid DepartmentId { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
