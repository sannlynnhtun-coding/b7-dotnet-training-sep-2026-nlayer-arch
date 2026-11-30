using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Sept2026.NLayerArch.DataAccess.AppDbContextModels;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Grade> Grades { get; set; }

    public virtual DbSet<Project1Answer> Project1Answers { get; set; }

    public virtual DbSet<Project1Number> Project1Numbers { get; set; }

    public virtual DbSet<Project1Question> Project1Questions { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.Property(e => e.CustomerId)
                .ValueGeneratedNever()
                .HasColumnName("CustomerID");
            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.ContactName).HasMaxLength(100);
            entity.Property(e => e.Country).HasMaxLength(100);
            entity.Property(e => e.CustomerName).HasMaxLength(100);
            entity.Property(e => e.PostalCode).HasMaxLength(20);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.Property(e => e.EmployeeId)
                .ValueGeneratedNever()
                .HasColumnName("EmployeeID");
            entity.Property(e => e.BirthDate).HasColumnType("datetime");
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Notes)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Photo).IsUnicode(false);
        });

        modelBuilder.Entity<Grade>(entity =>
        {
            entity.HasKey(e => e.GradeId).HasName("PK__Grades__54F87A5763E61742");

            entity.Property(e => e.Subject).HasMaxLength(100);

            entity.HasOne(d => d.Student).WithMany(p => p.Grades)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK_Grades_Students");
        });

        modelBuilder.Entity<Project1Answer>(entity =>
        {
            entity.HasKey(e => e.AnswerId);

            entity.ToTable("Project1Answer");

            entity.HasOne(d => d.Question).WithMany(p => p.Project1Answers)
                .HasForeignKey(d => d.QuestionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Project1Answer_Project1QuestionId");
        });

        modelBuilder.Entity<Project1Number>(entity =>
        {
            entity.HasKey(e => e.NumberId);

            entity.ToTable("Project1Number");
        });

        modelBuilder.Entity<Project1Question>(entity =>
        {
            entity.HasKey(e => e.QuestionId).HasName("PK__Project1__0DC06FAC9B1CF376");

            entity.ToTable("Project1Question");

            entity.Property(e => e.QuestionId).ValueGeneratedNever();
            entity.Property(e => e.QuestionName).HasMaxLength(500);
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Students__3214EC071D2F8D20");

            entity.Property(e => e.ClassNo).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.No).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
