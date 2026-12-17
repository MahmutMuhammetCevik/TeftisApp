namespace App.DTOs.Attachments
{
    public class AttachmentDto
    {
        public Guid Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public Guid AssignmentId { get; set; }
        public bool IsActive { get; set; } 

        public DateTime CreatedTime { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
