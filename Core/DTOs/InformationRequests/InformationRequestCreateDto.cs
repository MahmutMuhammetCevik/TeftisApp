namespace Core.DTOs.InformationRequests
{
    public class InformationRequestCreateDto
    {
        public string Subject { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime RequestDate { get; set; }
        public Guid DepartmentId { get; set; }
    }
}
