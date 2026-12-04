using Microsoft.EntityFrameworkCore;
using StudentApi.Models;

namespace StudentApi.Data;

public class SchoolDbContext(DbContextOptions<SchoolDbContext> options) : DbContext(options)
{
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<SchoolClass> Classes => Set<SchoolClass>();
    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        modelBuilder.Entity<Teacher>(e =>
        {
            e.ToTable("teacher");
            e.Property(t => t.Id).HasColumnName("id");
            e.Property(t => t.Name).HasColumnName("name");
        });

        modelBuilder.Entity<SchoolClass>(e =>
        {
            e.ToTable("class");
            e.Property(c => c.Id).HasColumnName("id");
            e.Property(c => c.Name).HasColumnName("name");
            e.Property(c => c.TeacherId).HasColumnName("teacher_id");

            e.HasOne(c => c.Teacher)
             .WithOne(t => t.Class)
             .HasForeignKey<SchoolClass>(c => c.TeacherId);
        });

        modelBuilder.Entity<Student>(e =>
        {
            e.ToTable("students", t =>
                t.HasCheckConstraint("grade_check", "grade BETWEEN 2 AND 10"));

            e.Property(s => s.Id).HasColumnName("id");
            e.Property(s => s.Name).HasColumnName("name").HasMaxLength(10);
            e.Property(s => s.Year).HasColumnName("year");
            e.Property(s => s.Grade).HasColumnName("grade");
            e.Property(s => s.ClassId).HasColumnName("class_id");

            e.HasOne(s => s.Class)
             .WithMany(c => c.Students)
             .HasForeignKey(s => s.ClassId);

            e.HasMany(s => s.Friends)
             .WithMany()
             .UsingEntity<Dictionary<string, object>>(
                 "friends_inter",
                 right => right.HasOne<Student>().WithMany().HasForeignKey("student_friends_id"),
                 left => left.HasOne<Student>().WithMany().HasForeignKey("student_id"),
                 join => join.HasKey("student_id", "student_friends_id"));
        });
    }
}
