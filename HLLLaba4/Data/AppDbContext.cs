using HLLLaba4.Models;
using Microsoft.EntityFrameworkCore;

namespace HLLLaba4.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<Assignment> Assignments => Set<Assignment>();
    public DbSet<Grade> Grades => Set<Grade>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>(entity =>
        {
            entity.Property(item => item.Name).HasMaxLength(100).IsRequired();
            entity.Property(item => item.Email).HasMaxLength(150).IsRequired();
        });

        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.Property(item => item.Name).HasMaxLength(100).IsRequired();
            entity.Property(item => item.Department).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.Property(item => item.Title).HasMaxLength(120).IsRequired();
            entity.Property(item => item.Description).HasMaxLength(500);

            entity.HasOne<Teacher>()
                .WithMany()
                .HasForeignKey(item => item.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Enrollment>(entity =>
        {
            entity.HasOne<Student>()
                .WithMany()
                .HasForeignKey(item => item.StudentId);

            entity.HasOne<Course>()
                .WithMany()
                .HasForeignKey(item => item.CourseId);
        });

        modelBuilder.Entity<Assignment>(entity =>
        {
            entity.Property(item => item.Title).HasMaxLength(120).IsRequired();

            entity.HasOne<Course>()
                .WithMany()
                .HasForeignKey(item => item.CourseId);
        });

        modelBuilder.Entity<Grade>(entity =>
        {
            entity.Property(item => item.Value)
                .HasColumnName("Grade")
                .HasColumnType("decimal(5,2)");

            entity.HasOne<Enrollment>()
                .WithMany()
                .HasForeignKey(item => item.EnrollmentId);

            entity.HasOne<Assignment>()
                .WithMany()
                .HasForeignKey(item => item.AssignmentId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
