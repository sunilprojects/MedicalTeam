namespace ClickHealthFrontend.Models
{
    public class MedicalContentModel
    {
        public string? Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Therapy { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
        public string UploadedBy { get; set; } = string.Empty;
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string Status { get; set; } = "Pending";
        public string? Remarks { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public DateTime ExpiryDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
