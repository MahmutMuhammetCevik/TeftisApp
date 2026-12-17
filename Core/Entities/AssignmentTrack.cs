using Core.Common;
using Core.Enums;

namespace Core.Entities
{
    public class AssignmentTrack : BaseEntity
    {
        public Guid AssignmentId { get; set; }
        public Assignment Assignment { get; set; } = null!;
        public string Description { get; set; } = string.Empty;
        public WorkStatus WorkStatus { get; set; }
    }
}
