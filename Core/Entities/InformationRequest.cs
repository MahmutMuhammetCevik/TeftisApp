using Core.Common;

namespace Core.Entities
{
    public class InformationRequest : BaseEntity
    {
        public string Subject { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime RequestDate { get; set; } = DateTime.UtcNow;
        public DateTime? ResponseDate { get; set; }
        public bool IsCompleted { get; set; } = false;
        public Guid DepartmentId { get; set; }
        public Department Department { get; set; } = null!;
    }
}
