using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ClickHealth.MedicalContentAPI.Dtos
{
    public class UploadMedicalContentDto
    {
        [Required]
        public IFormFile File { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Therapy { get; set; }

        [Required]
        public string Language { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public string ContentType { get; set; }

        [Required]
        public string UploadedBy { get; set; }

        [Required]
        public DateTime ExpiryDate { get; set; }
    }
}
