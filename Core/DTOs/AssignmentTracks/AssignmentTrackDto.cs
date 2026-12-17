namespace Core.DTOs.AssignmentTracks
{
    public class AssignmentTrackDto
    {
        public Guid Id { get; set; }
        public Guid AssignmentId { get; set; }
        public string Description { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
