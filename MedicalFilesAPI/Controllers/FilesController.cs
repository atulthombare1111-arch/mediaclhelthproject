using Azure.Core;
using MedicalFilesAPI.Data;
using MedicalFilesAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MedicalFilesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FilesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public FilesController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: api/files
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MedicalFile>>> GetFiles()
        {
            return await _context.MedicalFiles.OrderByDescending(f => f.UploadDate).ToListAsync();
        }

        // POST: api/files/upload
        [HttpPost("upload")]
        // The [FromForm] attribute now goes on the Class, not individual items
        public async Task<IActionResult> UploadFile([FromForm] FileUploadModel model)
        {
            // Validate the input
            if (model.File == null || model.File.Length == 0)
                return BadRequest("No file uploaded");

            // 1. Create Uploads Folder if not exists
            string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            // 2. Save File to Server
            // Use model.File, model.FileName, etc.
            string uniqueFileName = Guid.NewGuid().ToString() + "_" + model.File.FileName;
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await model.File.CopyToAsync(fileStream);
            }

            // 3. Save Metadata to Database
            string fileUrl = $"{Request.Scheme}://{Request.Host}/uploads/{uniqueFileName}";

            var medicalFile = new MedicalFile
            {
                FileName = model.FileName, // Get from model
                FileType = model.FileType, // Get from model
                FileUrl = fileUrl,
                UploadDate = DateTime.Now
            };

            _context.MedicalFiles.Add(medicalFile);
            await _context.SaveChangesAsync();

            return Ok(medicalFile);
        }
        // DELETE: api/files/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFile(int id)
        {
            var file = await _context.MedicalFiles.FindAsync(id);
            if (file == null) return NotFound();

            // Optional: Delete physical file
            // var filePath = Path.Combine(_env.WebRootPath, "uploads", Path.GetFileName(file.FileUrl));
            // if (System.IO.File.Exists(filePath)) System.IO.File.Delete(filePath);

            _context.MedicalFiles.Remove(file);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Deleted" });
        }
    }
}
