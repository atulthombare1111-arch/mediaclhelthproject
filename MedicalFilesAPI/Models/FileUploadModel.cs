using System.ComponentModel.DataAnnotations;

namespace MedicalFilesAPI.Models
{
    public class FileUploadModel
    {
        [Required]
        public IFormFile File { get; set; }

        [Required]
        public string FileName { get; set; }

        [Required]
        public string FileType { get; set; }
    }
}
