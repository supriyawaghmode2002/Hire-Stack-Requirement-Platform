using ERPEmployeeManagementmvc.Models;
using ERPEmployeeManagementMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace ERPEmployeeManagementMVC.Models
{
    public partial class ErpEmployeeDbContext : DbContext
    {
     
        public ErpEmployeeDbContext(DbContextOptions<ErpEmployeeDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<JobApplication> JobApplications { get; set; } = null!;
        public virtual DbSet<Technology> Technologies { get; set; } = null!;
        public virtual DbSet<User> Users { get; set; } = null!;
        public virtual DbSet<LeaveRequest> LeaveRequests { get; set; } = null!;
        public virtual DbSet<EmailSetting> EmailSettings { get; set; } = null!;
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<Exam> Exams { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<JobApplication>(entity =>
            {
                entity.HasKey(e => e.JobApplicationId);

                entity.Property(e => e.AppliedOn)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");

                entity.Property(e => e.ExamCompletedOn).HasColumnType("datetime");
                entity.Property(e => e.ExamLink).HasMaxLength(500);
                entity.Property(e => e.ExamResult).HasMaxLength(50);
                entity.Property(e => e.ExamSetOn).HasColumnType("datetime");
                entity.Property(e => e.HrRemarks).HasMaxLength(500);
                entity.Property(e => e.ResumePath).HasMaxLength(500);
                entity.Property(e => e.ReviewedOn).HasColumnType("datetime");
                entity.Property(e => e.SelectionDate).HasColumnType("datetime");

                entity.Property(e => e.Status)
                    .HasMaxLength(50)
                    .HasDefaultValue("Applied");

              

                entity.HasOne(d => d.User)
                    .WithMany(p => p.JobApplications)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull);
            });

            modelBuilder.Entity<Technology>(entity =>
            {
                entity.HasKey(e => e.TechnologyId);
                entity.ToTable("Technology");
                entity.Property(e => e.TechnologyName).HasMaxLength(100);
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserId);

                entity.HasIndex(e => e.Email)
                      .IsUnique();

                entity.Property(e => e.Address).HasMaxLength(300);
                entity.Property(e => e.Email).HasMaxLength(150);
                entity.Property(e => e.FullName).HasMaxLength(150);
                entity.Property(e => e.JoinedOn).HasColumnType("datetime");
                entity.Property(e => e.MobileNumber).HasMaxLength(15);
                entity.Property(e => e.PasswordHash).HasMaxLength(255);
                entity.Property(e => e.Role).HasMaxLength(50);
            });

            modelBuilder.Entity<EmailSetting>().HasNoKey();

            modelBuilder.Entity<LeaveRequest>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.HasOne(d => d.User)
                      .WithMany(p => p.LeaveRequests)
                      .HasForeignKey(d => d.EmployeeId)
                      .OnDelete(DeleteBehavior.ClientSetNull);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        public List<JobApplication> GetApplications()
        {
            return JobApplications.ToList();
        }
        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
        public DbSet<ERPEmployeeManagementMVC.Models.Application> Application { get; set; } = default!;
    }
}