namespace Core.DTOs.InformationRequests
{
    public class InformationRequestGetDto
    {
        public Guid Id { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public DateTime RequestDate { get; set; }
        public DateTime? ResponseDate { get; set; }
        public bool IsCompleted { get; set; }
        public Guid DepartmentId { get; set; }
    }
}
