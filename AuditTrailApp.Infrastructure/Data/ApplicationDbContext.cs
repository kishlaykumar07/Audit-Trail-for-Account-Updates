using Microsoft.EntityFrameworkCore;
using AuditTrailApp.Core.Entities;

namespace AuditTrailApp.Infrastructure.Data
{
    /// <summary>
    /// Entity Framework DbContext for the application
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
            : base(options)
        {
        }

        public DbSet<Account> Accounts { get; set; }
        public DbSet<AuditTrail> AuditTrails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Account entity
            modelBuilder.Entity<Account>(entity =>
            {
                entity.HasKey(e => e.AccountId);
                entity.Property(e => e.AccountNumber).IsRequired().HasMaxLength(50);
                entity.Property(e => e.AccountHolderName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Balance).HasColumnType("decimal(18,2)");
                entity.Property(e => e.CreatedDate).IsRequired();
                entity.HasIndex(e => e.AccountNumber).IsUnique();
            });

            // Configure AuditTrail entity
            modelBuilder.Entity<AuditTrail>(entity =>
            {
                entity.HasKey(e => e.AuditId);
                entity.Property(e => e.OldBalance).HasColumnType("decimal(18,2)");
                entity.Property(e => e.NewBalance).HasColumnType("decimal(18,2)");
                entity.Property(e => e.ModifiedBy).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ModifiedDate).IsRequired();
                
                // Setup relationship with Account
                entity.HasOne(e => e.Account)
                    .WithMany()
                    .HasForeignKey(e => e.AccountId)
                    .OnDelete(DeleteBehavior.Restrict);
                
                // Create index for better query performance
                entity.HasIndex(e => e.AccountId);
                entity.HasIndex(e => e.ModifiedDate);
                entity.HasIndex(e => e.ModifiedBy);
            });

            // Seed initial data (optional)
            SeedData(modelBuilder);
        }

        /// <summary>
        /// Seed initial data for testing
        /// </summary>
        private void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Account>().HasData(
                new Account
                {
                    AccountId = 1,
                    AccountNumber = "ACC001",
                    AccountHolderName = "John Doe",
                    Balance = 1000.00m,
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true
                },
                new Account
                {
                    AccountId = 2,
                    AccountNumber = "ACC002",
                    AccountHolderName = "Jane Smith",
                    Balance = 2500.50m,
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true
                }
            );
        }
    }
}
