using Microsoft.EntityFrameworkCore;
using MzansiSkillsSeeker.Models;

namespace MzansiSkillsSeeker.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<JobSeeker> JobSeekers { get; set; } = null!;
        public DbSet<Hire> Hires { get; set; } = null!;
        public DbSet<Admin> Admins { get; set; } = null!; // optional but handy

        public DbSet<TaskItem> Tasks { get; set; } = null!;
        public DbSet<TaskApplication> TaskApplications { get; set; } = null!;
        public DbSet<Rating> Ratings { get; set; } = null!;

        public DbSet<Department> Departments { get; set; } = null!;
        public DbSet<Skill> Skills { get; set; } = null!;
        public DbSet<UserSkill> UserSkills { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // -------------------- Users (TPH Inheritance) --------------------
            modelBuilder.Entity<User>()
                .HasKey(u => u.UserId);

            // Keep role values consistent with [Authorize(Roles="hire")] etc.
            modelBuilder.Entity<User>()
                .HasDiscriminator<string>("Role")
                .HasValue<JobSeeker>("jobseeker")
                .HasValue<Hire>("hire")
                .HasValue<Admin>("admin");

            // -------------------- UserSkills (many-to-many + Level) --------------------
            modelBuilder.Entity<UserSkill>()
                .HasKey(us => new { us.UserId, us.SkillId });

            modelBuilder.Entity<UserSkill>()
                .HasOne(us => us.User)
                .WithMany(js => js.Skills)
                .HasForeignKey(us => us.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserSkill>()
                .HasOne(us => us.Skill)
                .WithMany(s => s.UserSkills)
                .HasForeignKey(us => us.SkillId)
                .OnDelete(DeleteBehavior.Restrict);

            // -------------------- TaskApplications --------------------
            modelBuilder.Entity<TaskApplication>()
                .HasOne(a => a.Task)
                .WithMany(t => t.Applications)
                .HasForeignKey(a => a.TaskId);

            modelBuilder.Entity<TaskApplication>()
                .HasOne(a => a.JobSeeker)
                .WithMany(js => js.Applications)
                .HasForeignKey(a => a.JobSeekerId)
                .OnDelete(DeleteBehavior.Restrict);

            // -------------------- TaskItems --------------------
            modelBuilder.Entity<TaskItem>()
                .HasOne(t => t.Hire)
                .WithMany(h => h.TaskPosted)
                .HasForeignKey(t => t.HireId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TaskItem>()
                .HasOne(t => t.Department)
                .WithMany(d => d.TaskPosted)
                .HasForeignKey(t => t.DepartmentId);

            // -------------------- Ratings --------------------
            modelBuilder.Entity<Rating>()
                .HasOne(r => r.Task)
                .WithMany(t => t.Ratings)
                .HasForeignKey(r => r.TaskId);

            modelBuilder.Entity<Rating>()
                .HasOne(r => r.Hire)
                .WithMany()
                .HasForeignKey(r => r.HireId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Rating>()
                .HasOne(r => r.JobSeeker)
                .WithMany()
                .HasForeignKey(r => r.JobSeekerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

