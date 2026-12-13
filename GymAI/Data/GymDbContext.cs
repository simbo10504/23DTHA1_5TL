using GymAI.Models;
using Microsoft.EntityFrameworkCore;

namespace GymAI.Data
{
    public class GymDbContext : DbContext
    {
        public GymDbContext(DbContextOptions<GymDbContext> options)
            : base(options)
        {
        }

        public DbSet<Member> Members { get; set; }

        public DbSet<User> Users { get; set; }

        public DbSet<CheckIn> CheckIns { get; set; }

        public DbSet<ManualCheckIn> ManualCheckIns { get; set; }

        public DbSet<Trainer> Trainers { get; set; }

        public DbSet<Workout> Workouts { get; set; }

        public DbSet<Package> Packages { get; set; }

        public DbSet<BodyProgress> BodyProgresses { get; set; }

        public DbSet<Certificate> Certificates { get; set; }    
        // Thanh toán
        public DbSet<Payment> Payments { get; set; }

        // Hóa đơn
        public DbSet<Invoice> Invoices { get; set; }

        public DbSet<Assessment> Assessments { get; set; }
        public DbSet<Equipment> Equipments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Member -> Package
            modelBuilder.Entity<Member>()
                .HasOne(x => x.Package)
                .WithMany()
                .HasForeignKey(x => x.PackageId);

            // Member -> Trainer
            modelBuilder.Entity<Member>()
                .HasOne(x => x.Trainer)
                .WithMany(x => x.Members)
                .HasForeignKey(x => x.TrainerId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<User>()
                .HasOne(x => x.Trainer)
                .WithMany()
                .HasForeignKey(x => x.TrainerId)
                .OnDelete(DeleteBehavior.SetNull);

            base.OnModelCreating(modelBuilder);
        }
    }
}