using Microsoft.EntityFrameworkCore;

namespace Buoi5
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
    @"Server=(localdb)\MSSQLLocalDB;Database=QuanLySinhVienEF;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }
    }
}