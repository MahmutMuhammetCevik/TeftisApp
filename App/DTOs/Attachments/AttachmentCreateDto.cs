namespace App.DTOs.Attachments
{
    public class AttachmentCreateDto
    {
        public Guid AssignmentId { get; set; }
        public IFormFile File { get; set; } = default;
    }
}
