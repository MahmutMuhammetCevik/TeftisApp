using Core.Common;

namespace Core.Entities
{
    public class Department : BaseEntity
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
        public ICollection<InformationRequest> InformationRequests { get; set; } = new List<InformationRequest>();
    }
}
