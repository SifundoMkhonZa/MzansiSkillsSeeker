namespace MzansiSkillsSeeker.Data
{
    using Microsoft.EntityFrameworkCore;
    using MzansiSkillsSeeker.Models;

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<JobSeeker> JobSeekers { get; set; }
        public DbSet<Hire> Hires { get; set; }

        public DbSet<TaskItem> Tasks { get; set; }
        public DbSet<TaskApplication> TaskApplications { get; set; }
        public DbSet<Rating> Ratings { get; set; }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<UserSkill> UserSkills { get; set; }
        //public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Key for User (safe)
            modelBuilder.Entity<User>()
                .HasKey(u => u.UserId);

            // Inheritance (TPH)
            modelBuilder.Entity<User>()
                .HasDiscriminator<string>("Role")
                .HasValue<JobSeeker>("JobSeeker")
                .HasValue<Hire>("Hire");

            // UserSkill composite key + relationships
            modelBuilder.Entity<UserSkill>()
                .HasKey(us => new { us.UserId, us.SkillId });

            modelBuilder.Entity<UserSkill>()
                .HasOne(us => us.User)
                .WithMany(js => js.Skills)
                .HasForeignKey(us => us.UserId);

            modelBuilder.Entity<UserSkill>()
                .HasOne(us => us.Skill)
                .WithMany(s => s.UserSkills)
                .HasForeignKey(us => us.SkillId);

            // TaskApplication relationships
            modelBuilder.Entity<TaskApplication>()
                .HasOne(a => a.Task)
                .WithMany(t => t.Applications)
                .HasForeignKey(a => a.TaskId);

            modelBuilder.Entity<TaskApplication>()
                .HasOne(a => a.JobSeeker)
                .WithMany(js => js.Applications)
                .HasForeignKey(a => a.JobSeekerId)
                .OnDelete(DeleteBehavior.Restrict); // ✅ FIX: prevents multiple cascade paths

            // TaskItem relationships
            modelBuilder.Entity<TaskItem>()
                .HasOne(t => t.Hire)
                .WithMany(h => h.TaskPosted)
                .HasForeignKey(t => t.HireId)
                .OnDelete(DeleteBehavior.Restrict); // ✅ prevents cascade path issue

            modelBuilder.Entity<TaskItem>()
                .HasOne(t => t.Department)
                .WithMany(d => d.TaskPosted)
                .HasForeignKey(t => t.DepartmentId);

            // Rating relationships
            modelBuilder.Entity<Rating>()
                .HasOne(r => r.Task)
                .WithMany(t => t.Ratings)
                .HasForeignKey(r => r.TaskId);

            // ✅ IMPORTANT: prevent multiple cascade paths on Ratings -> Users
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
