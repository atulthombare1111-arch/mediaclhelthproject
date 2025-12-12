using MedicalFilesAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace MedicalFilesAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<MedicalFile> MedicalFiles { get; set; }
    }
}
