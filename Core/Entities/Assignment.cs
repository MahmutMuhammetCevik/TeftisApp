using Core.Common;
using Core.Enums;

namespace Core.Entities
{
    public class Assignment : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public WorkStatus WorkStatus { get; set; } = WorkStatus.NotStarted;
        public Guid InspectorId { get; set; }
        public Inspector Inspector { get; set; } = null!;
        public Guid DepartmentId { get; set; }
        public Department Department { get; set; } = null!;

        public ICollection<AssignmentTrack> AssignmentTracks { get; set; } = new List<AssignmentTrack>();
        public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
    }
}
