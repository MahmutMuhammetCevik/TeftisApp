using Core.Common;

namespace Core.Entities
{
    public class Inspector : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
    }
}
