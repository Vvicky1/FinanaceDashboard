using FinanaceDashboard.Models;
using Microsoft.EntityFrameworkCore;
namespace FinanaceDashboard.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Transaction>()
                .Property(t => t.Amount)
                .HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Transaction>()
                .HasQueryFilter(t => !t.IsDeleted);

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Name = "Admin User",
                    Email = "admin@finance.com",
                    Role = "Admin",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 1, 1)
                },
                new User
                {
                    Id = 2,
                    Name = "Analyst User",
                    Email = "analyst@finance.com",
                    Role = "Analyst",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 1, 1)
                },
                new User
                {
                    Id = 3,
                    Name = "Viewer User",
                    Email = "viewer@finance.com",
                    Role = "Viewer",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 1, 1)
                }
            );
        }
    }
}
