namespace ClickHealthFrontend.Models
{
    public class MedicalContentList
    {
        public string MedicalName { get; set; }
        public string ContentLanguage { get; set; }
        public string Description { get; set; }
        public string PdfUrl { get; set; }
        public string VideoUrl { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
    }
}
