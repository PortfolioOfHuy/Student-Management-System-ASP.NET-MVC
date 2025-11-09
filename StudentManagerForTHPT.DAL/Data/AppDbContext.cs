using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using StudentManagerForTHPT.DAL.Entities;

namespace StudentManagerForTHPT.DAL.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Class> Classes { get; set; }

    public virtual DbSet<Conduct> Conducts { get; set; }

    public virtual DbSet<Score> Scores { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<Subject> Subjects { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Class>(entity =>
        {
            entity.HasKey(e => e.ClassID).HasName("PK__Classes__CB1927A0D4065093");

            entity.Property(e => e.ClassName).HasMaxLength(50);
            entity.Property(e => e.GradeLevel).HasMaxLength(10);
            entity.Property(e => e.HomeroomTeacher).HasMaxLength(100);
        });

        modelBuilder.Entity<Conduct>(entity =>
        {
            entity.HasKey(e => e.ConductID).HasName("PK__Conducts__29EE850319A8EFEE");

            entity.HasIndex(e => new { e.StudentID, e.Semester, e.SchoolYear }, "UX_Conducts_Unique").IsUnique();

            entity.Property(e => e.ConductGrade).HasMaxLength(20);
            entity.Property(e => e.SchoolYear).HasMaxLength(20);
            entity.Property(e => e.Semester).HasMaxLength(10);

            entity.HasOne(d => d.Student).WithMany(p => p.Conducts)
                .HasForeignKey(d => d.StudentID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Conducts__Studen__46E78A0C");
        });

        modelBuilder.Entity<Score>(entity =>
        {
            entity.HasKey(e => e.ScoreID).HasName("PK__Scores__7DD229F1A0EDA041");

            entity.HasIndex(e => new { e.StudentID, e.SubjectID, e.Semester, e.SchoolYear }, "UX_Scores_Unique").IsUnique();

            entity.Property(e => e.SchoolYear).HasMaxLength(20);
            entity.Property(e => e.Semester).HasMaxLength(10);

            entity.HasOne(d => d.Student).WithMany(p => p.Scores)
                .HasForeignKey(d => d.StudentID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Scores__StudentI__4316F928");

            entity.HasOne(d => d.Subject).WithMany(p => p.Scores)
                .HasForeignKey(d => d.SubjectID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Scores__SubjectI__440B1D61");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StudentID).HasName("PK__Students__32C52A79B5699890");

            entity.HasIndex(e => e.StudentCode, "UQ__Students__1FC88604EC79CA32").IsUnique();

            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.Ethnicity).HasMaxLength(50);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Gender).HasMaxLength(10);
            entity.Property(e => e.Phone).HasMaxLength(15);
            entity.Property(e => e.StudentCode).HasMaxLength(20);

            entity.HasOne(d => d.Class).WithMany(p => p.Students)
                .HasForeignKey(d => d.ClassID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Students__ClassI__3A81B327");
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(e => e.SubjectID).HasName("PK__Subjects__AC1BA388AE219DCB");

            entity.Property(e => e.Coefficient).HasDefaultValue(1);
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.SubjectName).HasMaxLength(100);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserID).HasName("PK__Users__1788CCACC5050CBB");

            entity.HasIndex(e => e.Username, "UQ__Users__536C85E4703A6354").IsUnique();

            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.PasswordHash).HasMaxLength(200);
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .HasDefaultValue("Teacher");
            entity.Property(e => e.Username).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
