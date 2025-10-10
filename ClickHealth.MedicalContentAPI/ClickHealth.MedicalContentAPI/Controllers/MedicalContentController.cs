using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using ClickHealth.MedicalContentAPI.Models;
using ClickHealth.MedicalContentAPI.Dtos;

namespace ClickHealth.MedicalContentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicalContentController : ControllerBase
    {
        private readonly IMongoCollection<MedicalContent> _contents;
        private readonly IMongoCollection<AuditLog> _audits;

        public MedicalContentController(IConfiguration config)
        {
            var client = new MongoClient(config["MongoDB:ConnectionString"]);
            var database = client.GetDatabase(config["MongoDB:DatabaseName"]);
            _contents = database.GetCollection<MedicalContent>("medical_contents");
            _audits = database.GetCollection<AuditLog>("audit_logs");
        }

        // 1️⃣ List All Medical Contents
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? status, [FromQuery] string? therapy, [FromQuery] string? language)
        {
            var filter = Builders<MedicalContent>.Filter.Empty;

            if (!string.IsNullOrEmpty(status))
                filter &= Builders<MedicalContent>.Filter.Eq(x => x.Status, status);

            if (!string.IsNullOrEmpty(therapy))
                filter &= Builders<MedicalContent>.Filter.Eq(x => x.Therapy, therapy);

            if (!string.IsNullOrEmpty(language))
                filter &= Builders<MedicalContent>.Filter.Eq(x => x.Language, language);

            var list = await _contents.Find(filter).SortByDescending(x => x.CreatedAt).ToListAsync();
            return Ok(list);
        }

        // 2️⃣ Upload New Content
        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] UploadMedicalContentDto dto)
        {
            if (dto.File == null || dto.File.Length == 0)
                return BadRequest("No file provided.");

            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var filePath = Path.Combine(folderPath, dto.File.FileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await dto.File.CopyToAsync(stream);
            }

            var content = new MedicalContent
            {
                Title = dto.Title,
                Therapy = dto.Therapy,
                Language = dto.Language,
                ContentType = dto.ContentType,
                UploadedBy = dto.UploadedBy,
                FilePath = filePath,
                Description=dto.Description,
                ExpiryDate = dto.ExpiryDate,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _contents.InsertOneAsync(content);

            await _audits.InsertOneAsync(new AuditLog
            {
                ContentId = content.Id!,
                Action = "UPLOAD",
                PerformedBy = dto.UploadedBy,
                Remarks = "New content uploaded for approval"
            });

            return Ok(new { message = "Content uploaded successfully", contentId = content.Id });
        }


        // 3️⃣ Approve Content
        [HttpPut("{id}/approve")]
        public async Task<IActionResult> Approve(string id, [FromBody] ApproveContentDto dto)
        {
            var content = await _contents.Find(x => x.Id == id).FirstOrDefaultAsync();
            if (content == null)
                return NotFound("Content not found.");

            var update = Builders<MedicalContent>.Update
                .Set(x => x.Status, "Approved")
                .Set(x => x.ApprovedBy, dto.ApprovedBy)
                .Set(x => x.ApprovalDate, DateTime.UtcNow)
                .Set(x => x.Remarks, dto.Remarks ?? "")
                .Set(x => x.UpdatedAt, DateTime.UtcNow);

            await _contents.UpdateOneAsync(x => x.Id == id, update);

            await _audits.InsertOneAsync(new AuditLog
            {
                ContentId = id,
                Action = "APPROVE",
                PerformedBy = dto.ApprovedBy,
                Remarks = dto.Remarks ?? ""
            });

            return Ok(new { message = "Content approved successfully." });
        }

        // 4️⃣ Reject Content
        [HttpPut("{id}/reject")]
        public async Task<IActionResult> Reject(string id, [FromBody] RejectContentDto dto)
        {
            var content = await _contents.Find(x => x.Id == id).FirstOrDefaultAsync();
            if (content == null)
                return NotFound("Content not found.");

            var update = Builders<MedicalContent>.Update
                .Set(x => x.Status, "Rejected")
                .Set(x => x.Remarks, dto.Remarks ?? "")
                .Set(x => x.UpdatedAt, DateTime.UtcNow);

            await _contents.UpdateOneAsync(x => x.Id == id, update);

            await _audits.InsertOneAsync(new AuditLog
            {
                ContentId = id,
                Action = "REJECT",
                PerformedBy = dto.RejectedBy,
                Remarks = dto.Remarks ?? ""
            });

            return Ok(new { message = "Content rejected and sent for revision." });
        }

        // 5️⃣ Audit Logs
        [HttpGet("audit")]
        public async Task<IActionResult> GetAuditLogs([FromQuery] string? action, [FromQuery] string? performedBy)
        {
            var filter = Builders<AuditLog>.Filter.Empty;

            if (!string.IsNullOrEmpty(action))
                filter &= Builders<AuditLog>.Filter.Eq(x => x.Action, action);

            if (!string.IsNullOrEmpty(performedBy))
                filter &= Builders<AuditLog>.Filter.Eq(x => x.PerformedBy, performedBy);

            var logs = await _audits.Find(filter)
                .SortByDescending(x => x.Timestamp)
                .ToListAsync();

            return Ok(logs);
        }
    }
}
