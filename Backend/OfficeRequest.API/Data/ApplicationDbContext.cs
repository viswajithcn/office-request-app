using Microsoft.EntityFrameworkCore;
using OfficeRequest.API.Models;

namespace OfficeRequest.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Request> Requests { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User entity configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.Role);

                entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

                // One User can have many Requests
                entity.HasMany(e => e.Requests)
                    .WithOne(e => e.User)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                // One User (as Reviewer) can review many Requests
                entity.HasMany(e => e.ReviewedRequests)
                    .WithOne(e => e.Reviewer)
                    .HasForeignKey(e => e.ReviewedBy)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Request entity configuration
            modelBuilder.Entity<Request>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.RequestedAt).IsDescending();

                entity.Property(e => e.RequestedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.Status).HasDefaultValue(RequestStatus.Pending);
                entity.Property(e => e.Quantity).HasDefaultValue(1);
            });

            // AuditLog entity configuration
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.CreatedAt).IsDescending();
                entity.HasIndex(e => new { e.EntityType, e.EntityId });

                entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Seed initial data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Admin User
            // Password: Admin@123
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Email = "admin@officerequest.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    FullName = "System Administrator",
                    Role = UserRole.Admin,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            );

            // Seed Regular User
            // Password: User@123
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 2,
                    Username = "john.doe",
                    Email = "john.doe@officerequest.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("User@123"),
                    FullName = "John Doe",
                    Role = UserRole.User,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            );

            // Seed sample requests
            modelBuilder.Entity<Request>().HasData(
                new Request
                {
                    Id = 1,
                    UserId = 2,
                    Title = "New Monitor",
                    Description = "Need a 27-inch monitor for better productivity",
                    Category = RequestCategory.Electronics,
                    Quantity = 1,
                    Status = RequestStatus.Pending,
                    RequestedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Request
                {
                    Id = 2,
                    UserId = 2,
                    Title = "Office Chair",
                    Description = "Ergonomic office chair for back support",
                    Category = RequestCategory.Furniture,
                    Quantity = 1,
                    Status = RequestStatus.Approved,
                    RequestedAt = DateTime.UtcNow.AddDays(-2),
                    ReviewedAt = DateTime.UtcNow.AddDays(-1),
                    ReviewedBy = 1,
                    ReviewComments = "Approved for delivery next week",
                    UpdatedAt = DateTime.UtcNow.AddDays(-1)
                }
            );
        }
    }
}
