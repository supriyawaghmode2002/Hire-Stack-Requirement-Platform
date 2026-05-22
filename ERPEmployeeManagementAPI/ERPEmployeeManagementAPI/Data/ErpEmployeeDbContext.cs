using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ERPEmployeeManagementAPI.Models;

public partial class ErpEmployeeDbContext : DbContext
{
    public ErpEmployeeDbContext()
    {
    }

    public ErpEmployeeDbContext(DbContextOptions<ErpEmployeeDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<JobApplication> JobApplications { get; set; }

    public virtual DbSet<Technology> Technologies { get; set; }

    public virtual DbSet<User> Users { get; set; }
    public DbSet<EmailSetting> EmailSettings { get; set; }

    //    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
    //        => optionsBuilder.UseSqlServer("Server=localhost;Database=ERP_EmployeeDB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<JobApplication>(entity =>
        {
            entity.HasKey(e => e.JobApplicationId).HasName("PK__JobAppli__BD557F850B03E6B3");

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

            entity.HasOne(d => d.Technology).WithMany(p => p.JobApplications)
                .HasForeignKey(d => d.TechnologyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobApplications_Technology");

            entity.HasOne(d => d.User).WithMany(p => p.JobApplications)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobApplications_Users");
        });

        modelBuilder.Entity<Technology>(entity =>
        {
            entity.HasKey(e => e.TechnologyId).HasName("PK__Technolo__705701583179B102");

            entity.ToTable("Technology");

            entity.Property(e => e.TechnologyName).HasMaxLength(100);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4CAD8E96CD");

            entity.HasIndex(e => e.Email, "UQ__Users__A9D105342F78D656").IsUnique();

            entity.Property(e => e.Address).HasMaxLength(300);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.FullName).HasMaxLength(150);
            entity.Property(e => e.JoinedOn).HasColumnType("datetime");
            entity.Property(e => e.MobileNumber).HasMaxLength(15);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.Role).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);

        modelBuilder.Entity<EmailSetting>().HasNoKey();


    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
