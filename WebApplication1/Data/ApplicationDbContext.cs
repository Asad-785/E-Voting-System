using Microsoft.EntityFrameworkCore;
using EVotingSystem.Models;
using System;

namespace EVotingSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<Vote> Votes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.HasIndex(u => u.CNIC).IsUnique();
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.CNIC).IsRequired().HasMaxLength(15);
                entity.Property(u => u.FullName).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Email).IsRequired();
                entity.Property(u => u.PhoneNumber).IsRequired().HasMaxLength(15);
                entity.Property(u => u.PasswordHash).IsRequired();
                entity.Property(u => u.HasVoted).HasDefaultValue(false);
                entity.Property(u => u.IsActive).HasDefaultValue(true);
                entity.Property(u => u.RegistrationDate).HasDefaultValueSql("GETDATE()");
            });

            
            modelBuilder.Entity<Admin>(entity =>
            {
                entity.HasKey(a => a.Id);
                entity.HasIndex(a => a.Username).IsUnique();
                entity.Property(a => a.Username).IsRequired().HasMaxLength(50);
                entity.Property(a => a.Email).IsRequired();
                entity.Property(a => a.PasswordHash).IsRequired();
                entity.Property(a => a.IsActive).HasDefaultValue(true);
                entity.Property(a => a.CreatedDate).HasDefaultValueSql("GETDATE()");
            });

           
            modelBuilder.Entity<Candidate>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
                entity.Property(c => c.Party).IsRequired().HasMaxLength(50);
                entity.Property(c => c.Description).HasMaxLength(500);
                entity.Property(c => c.VoteCount).HasDefaultValue(0);
                entity.Property(c => c.IsActive).HasDefaultValue(true);
            });

           
            modelBuilder.Entity<Vote>(entity =>
            {
                entity.HasKey(v => v.Id);
                entity.Property(v => v.VotedAt).HasDefaultValueSql("GETDATE()");

                entity.HasOne(v => v.User)
                    .WithMany()
                    .HasForeignKey(v => v.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(v => v.Candidate)
                    .WithMany()
                    .HasForeignKey(v => v.CandidateId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            
            modelBuilder.Entity<Admin>().HasData(
                new Admin
                {
                    Id = 1,
                    Username = "admin",
                    Email = "admin@evoting.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                }
            );
        }
    }
}