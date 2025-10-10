using Microsoft.AspNetCore.Components.Forms;

namespace ClickHealthFrontend.Models
{
    public class MedicalContentUploadDto
    {
        public IBrowserFile File { get; set; } = null!;
        public string Title { get; set; } = string.Empty;
        public string Therapy { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public string UploadedBy { get; set; } = string.Empty;
        public DateTime ExpiryDate { get; set; }
    }
}
