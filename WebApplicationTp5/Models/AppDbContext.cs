using MesClasses;
using Microsoft.EntityFrameworkCore;

namespace WebApplicationTp5.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ✅ CORRECTION : WithMany() SANS paramètre
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Department)
                .WithMany()  // ⚠️ SANS "d => d.Employees"
                .HasForeignKey(e => e.DepartmentId)
                .IsRequired(false);
        }
    }
}