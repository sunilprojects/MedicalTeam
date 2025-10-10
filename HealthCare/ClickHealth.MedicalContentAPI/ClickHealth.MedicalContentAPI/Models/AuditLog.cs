using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ClickHealth.MedicalContentAPI.Models
{
    public class AuditLog
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string ContentId { get; set; }
        public string Action { get; set; }   // UPLOAD / APPROVE / REJECT
        public string PerformedBy { get; set; }
        public string? Remarks { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
