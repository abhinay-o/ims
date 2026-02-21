using Microsoft.EntityFrameworkCore;
using ManualAuthProject.Models;

namespace ManualAuthProject.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Asset> Assets { get; set; }
        public DbSet<AssetAllotment> AssetAllotments { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; } // [cite: 15]
        public DbSet<ExceptionLog> ExceptionLogs { get; set; } // 

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AssetAllotment>()
                .HasOne(a => a.Department)
                .WithMany()
                .HasForeignKey(a => a.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}