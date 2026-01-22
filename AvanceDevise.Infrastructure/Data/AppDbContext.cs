using Microsoft.EntityFrameworkCore;
using AvanceDevise.Core.Entities;

namespace AvanceDevise.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Deficit> Deficits { get; set; }
        public DbSet<TauxChange> TauxChanges { get; set; }
        public DbSet<ResCalcul> ResCalculs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure precisions if needed specifically for SQL Server/Oracle
            modelBuilder.Entity<Employee>()
                .Property(e => e.Fonction)
                .HasConversion<string>(); // Save Enum as String for readability
        }
    }
}
