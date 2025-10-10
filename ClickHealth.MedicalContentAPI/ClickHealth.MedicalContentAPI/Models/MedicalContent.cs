using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ClickHealth.MedicalContentAPI.Models
{
    public class MedicalContent
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string Title { get; set; }
        public string Therapy { get; set; }
        public string Language { get; set; }
        public string ContentType { get; set; }

        public string Description { get; set; }
        public string UploadedBy { get; set; }
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string Status { get; set; } = "Pending";
        public string? Remarks { get; set; }
        public string FilePath { get; set; }
        public DateTime ExpiryDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
