using Microsoft.EntityFrameworkCore;
using FitnessClubNewCRM.Models;

namespace FitnessClubNewCRM.Data
{
    public class FitnessClubContext : DbContext
    {
        public FitnessClubContext(DbContextOptions<FitnessClubContext> options) : base(options) { }

        public DbSet<Member> Members { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<GroupClass> GroupClasses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<TaskItem> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Настройка связей (как в Практике 2)
            modelBuilder.Entity<GroupClass>()
                .HasOne(g => g.Trainer).WithMany().HasForeignKey(g => g.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Member).WithMany().HasForeignKey(e => e.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.GroupClass).WithMany().HasForeignKey(e => e.ClassId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}