namespace Core.DTOs.AssignmentTracks
{
    public class AssignmentTrackCreateDto
    {
        public Guid AssignmentId { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}
