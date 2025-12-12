using System.ComponentModel.DataAnnotations;

namespace MedicalFilesAPI.Models
{
    public class MedicalFile
    {
        [Key]
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty; // Lab Report, X-Ray, etc.
        public string FileUrl { get; set; } = string.Empty;  // Path to local folder
        public DateTime UploadDate { get; set; } = DateTime.Now;
    }
}
